using System.ComponentModel;
using System.Globalization;
using ClosedXML.Excel;
using HotelManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelManagement.HoaDon
{
    /// <summary>
    /// Form lập / xem / chỉnh sửa hóa đơn thuê phòng.
    /// - Truyền MaCtdp: lập hóa đơn mới cho một chi tiết phiếu thuê.
    /// - Truyền MaHoaDon (hoặc gán thuộc tính MaHoaDon): xem và cập nhật hóa đơn cũ.
    /// </summary>
    public partial class FormHoaDon : Form
    {
        private const string ChuaThanhToan = "Chưa thanh toán";
        private const string DaThanhToan = "Đã thanh toán";
        private const string Huy = "Hủy";

        private readonly CultureInfo _viVN = new("vi-VN");
        private string _maHD = string.Empty;
        private string _maCtdp = string.Empty;
        private string _maGoiY = string.Empty;
        private string _maNvGoiY = string.Empty;
        private decimal _tienPhong;
        private decimal _tienDichVu;
        private decimal _triGia;

        /// <summary>Mã hóa đơn cần xem / cập nhật (để trống khi lập mới).</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string MaHoaDon
        {
            get => _maHD;
            set => _maHD = value ?? string.Empty;
        }

        /// <summary>Mã chi tiết phiếu thuê cần lập hóa đơn.</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string MaCtdp
        {
            get => _maCtdp;
            set => _maCtdp = value ?? string.Empty;
        }

        public FormHoaDon()
        {
            InitializeComponent();
            Load += FormHoaDon_Load;
        }

        public FormHoaDon(string maHD) : this()
        {
            _maHD = maHD ?? string.Empty;
        }

        private void FormHoaDon_Load(object? sender, EventArgs e)
        {
            CauHinhLuoi();

            cboTrangThai.Items.Clear();
            cboTrangThai.Items.AddRange(new object[] { ChuaThanhToan, DaThanhToan, Huy });
            cboTrangThai.SelectedIndex = 0;

            NapDanhSachNhanVien();

            if (!string.IsNullOrWhiteSpace(_maHD))
            {
                NapHoaDon();
            }
            else if (!string.IsNullOrWhiteSpace(_maCtdp))
            {
                NapCtdpDeLap();
            }
            else
            {
                MessageBox.Show("Không xác định được hóa đơn cần xem hoặc chi tiết phiếu thuê cần lập!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void CauHinhLuoi()
        {
            dtgDichVuDaDung.AutoGenerateColumns = false;
            dtgDichVuDaDung.Columns.Clear();

            dtgDichVuDaDung.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TenDV", DataPropertyName = "TenDV", HeaderText = "Tên dịch vụ", FillWeight = 40
            });
            dtgDichVuDaDung.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "DonGia", DataPropertyName = "DonGia", HeaderText = "Đơn giá", FillWeight = 22
            });
            dtgDichVuDaDung.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "SL", DataPropertyName = "SL", HeaderText = "Số lượng", FillWeight = 14
            });
            dtgDichVuDaDung.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ThanhTien", DataPropertyName = "ThanhTien", HeaderText = "Thành tiền", FillWeight = 24
            });

            foreach (string ten in new[] { "DonGia", "ThanhTien" })
            {
                var style = dtgDichVuDaDung.Columns[ten]!.DefaultCellStyle;
                style.Format = "N0";
                style.FormatProvider = _viVN;
                style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            dtgDichVuDaDung.Columns["SL"]!.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            dtgDichVuDaDung.ClearSelection();
        }

        private void NapDanhSachNhanVien()
        {
            try
            {
                using var db = new HotelManagementContext();

                var danhSach = db.NhanViens
                    .AsNoTracking()
                    .Where(n => n.DaXoa != true)
                    .OrderBy(n => n.TenNv)
                    .Select(n => new
                    {
                        n.MaNv,
                        HienThi = n.TenNv + " (" + n.MaNv + ")"
                    })
                    .ToList();

                cboNhanVien.DisplayMember = "HienThi";
                cboNhanVien.ValueMember = "MaNv";
                cboNhanVien.DataSource = danhSach;
                if (danhSach.Count > 0)
                    cboNhanVien.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách nhân viên: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>Nạp thông tin CTDP, dịch vụ đã dùng và tính trị giá hóa đơn.</summary>
        private bool NapThongTinCtdp(string maCtdp)
        {
            try
            {
                using var db = new HotelManagementContext();

                var ct = db.Ctdps
                    .AsNoTracking()
                    .Where(c => c.MaCtdp == maCtdp && c.DaXoa != true)
                    .Select(c => new
                    {
                        c.MaCtdp,
                        c.MaPh,
                        TenLP = c.MaPhNavigation == null ? null
                            : (c.MaPhNavigation.MaLphNavigation == null ? null : c.MaPhNavigation.MaLphNavigation.TenLph),
                        TenKH = c.MaPtNavigation == null ? null
                            : (c.MaPtNavigation.MaKhNavigation == null ? null : c.MaPtNavigation.MaKhNavigation.TenKh),
                        MaNvPT = c.MaPtNavigation == null ? null : c.MaPtNavigation.MaNv,
                        c.CheckIn,
                        c.CheckOut,
                        c.TheoGio,
                        c.ThanhTien
                    })
                    .FirstOrDefault();

                if (ct == null)
                {
                    MessageBox.Show("Không tìm thấy chi tiết phiếu thuê: " + maCtdp, "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                var dichVu = db.Ctdvs
                    .AsNoTracking()
                    .Where(c => c.MaCtdp == maCtdp && c.DaXoa != true)
                    .OrderBy(c => c.MaDv)
                    .Select(c => new
                    {
                        TenDV = c.MaDvNavigation.TenDv,
                        DonGia = c.DonGia != 0 ? c.DonGia : c.MaDvNavigation.DonGia,
                        SL = c.Sl,
                        ThanhTien = c.ThanhTien != 0 ? c.ThanhTien : c.DonGia * c.Sl
                    })
                    .ToList();

                _tienPhong = ct.ThanhTien;
                _tienDichVu = dichVu.Sum(d => d.ThanhTien);
                _triGia = _tienPhong + _tienDichVu;
                _maNvGoiY = ct.MaNvPT ?? string.Empty;

                txtTenKH.Text = ct.TenKH ?? string.Empty;
                txtMaPhong.Text = ct.MaPh ?? string.Empty;
                txtTenLP.Text = ct.TenLP ?? string.Empty;
                txtTienThuePhong.Text = DinhDangTien(_tienPhong);
                lbTongTriGia.Text = "Tổng tiền: " + DinhDangTien(_triGia);

                TimeSpan thoiGianThue = ct.CheckOut - ct.CheckIn;
                if (ct.TheoGio == true || thoiGianThue.Days < 1)
                    txtSoNgayThuePhong.Text =
                        Math.Max(1, (int)Math.Ceiling(thoiGianThue.TotalHours)) + " giờ";
                else
                    txtSoNgayThuePhong.Text = thoiGianThue.Days + " ngày";

                dtgDichVuDaDung.DataSource = dichVu;
                dtgDichVuDaDung.ClearSelection();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải thông tin chi tiết phiếu thuê: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void NapCtdpDeLap()
        {
            if (!NapThongTinCtdp(_maCtdp))
            {
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            try
            {
                using var db = new HotelManagementContext();
                _maGoiY = TaoMaHoaDon(db);
                txtMaHoaDon.Text = _maGoiY;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sinh mã hóa đơn: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            dtpNgayHD.Value = DateTime.Today;
            cboTrangThai.SelectedItem = ChuaThanhToan;

            if (!string.IsNullOrEmpty(_maNvGoiY))
                cboNhanVien.SelectedValue = _maNvGoiY;
            if (cboNhanVien.SelectedIndex < 0 && cboNhanVien.Items.Count > 0)
                cboNhanVien.SelectedIndex = 0;

            btnLuu.Text = "Lưu hóa đơn";
            Text = "Lập hóa đơn";
        }

        private void NapHoaDon()
        {
            try
            {
                using var db = new HotelManagementContext();

                var hd = db.HoaDons
                    .AsNoTracking()
                    .Where(h => h.MaHd == _maHD && h.DaXoa != true)
                    .Select(h => new
                    {
                        h.MaHd,
                        h.NgHd,
                        h.MaNv,
                        h.TrangThai,
                        h.MaCtdp
                    })
                    .FirstOrDefault();

                if (hd == null)
                {
                    MessageBox.Show("Không tìm thấy hóa đơn: " + _maHD, "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    DialogResult = DialogResult.Cancel;
                    Close();
                    return;
                }

                if (!NapThongTinCtdp(hd.MaCtdp ?? string.Empty))
                {
                    DialogResult = DialogResult.Cancel;
                    Close();
                    return;
                }

                _maGoiY = hd.MaHd;
                txtMaHoaDon.Text = hd.MaHd;
                dtpNgayHD.Value = hd.NgHd ?? DateTime.Today;

                if (!string.IsNullOrEmpty(hd.MaNv))
                    cboNhanVien.SelectedValue = hd.MaNv;
                if (cboNhanVien.SelectedIndex < 0 && cboNhanVien.Items.Count > 0)
                    cboNhanVien.SelectedIndex = 0;

                if (!string.IsNullOrEmpty(hd.TrangThai) && cboTrangThai.Items.Contains(hd.TrangThai))
                    cboTrangThai.SelectedItem = hd.TrangThai;

                btnLuu.Text = "Cập nhật";
                Text = "Chi tiết hóa đơn";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi load hóa đơn: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private string DinhDangTien(decimal soTien)
        {
            return soTien.ToString("N0", _viVN) + " VNĐ";
        }

        /// <summary>Sinh mã HD + 3 chữ số, lấy trên cả bản ghi đã xóa để tránh trùng khóa chính.</summary>
        private static string TaoMaHoaDon(HotelManagementContext db)
        {
            var danhSachMa = db.HoaDons.AsNoTracking().Select(h => h.MaHd).ToList();

            int max = 0;
            foreach (string? ma in danhSachMa)
            {
                if (ma != null && ma.StartsWith("HD", StringComparison.OrdinalIgnoreCase)
                    && int.TryParse(ma.Substring(2), out int so) && so > max)
                {
                    max = so;
                }
            }

            if (max >= 999)
                throw new InvalidOperationException("Đã vượt quá số hóa đơn tối đa (HD999).");

            string maMoi = "HD" + (max + 1).ToString("D3");
            while (danhSachMa.Any(m => string.Equals(m, maMoi, StringComparison.OrdinalIgnoreCase)))
            {
                maMoi = "HD" + (++max).ToString("D3");
            }

            return maMoi;
        }

        private void btnLuu_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_maCtdp))
            {
                MessageBox.Show("Không xác định được chi tiết phiếu thuê để lập hóa đơn!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string? maNv = cboNhanVien.SelectedValue?.ToString();
            if (string.IsNullOrWhiteSpace(maNv))
            {
                MessageBox.Show("Vui lòng chọn nhân viên lập hóa đơn!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboNhanVien.Focus();
                return;
            }

            string trangThai = cboTrangThai.SelectedItem?.ToString() ?? ChuaThanhToan;
            DateTime ngHd = dtpNgayHD.Value.Date;

            try
            {
                using var db = new HotelManagementContext();

                if (string.IsNullOrEmpty(_maHD))
                {
                    string maMoi = _maGoiY;
                    if (string.IsNullOrWhiteSpace(maMoi) || db.HoaDons.Any(h => h.MaHd == maMoi))
                        maMoi = TaoMaHoaDon(db);

                    var hoaDon = new Models.HoaDon
                    {
                        MaHd = maMoi,
                        NgHd = ngHd,
                        TriGia = _triGia,
                        MaNv = maNv,
                        TrangThai = trangThai,
                        MaCtdp = _maCtdp,
                        DaXoa = false
                    };

                    db.HoaDons.Add(hoaDon);
                    db.SaveChanges();

                    _maHD = maMoi;
                    _maGoiY = maMoi;
                    txtMaHoaDon.Text = maMoi;
                    MessageBox.Show("Lập hóa đơn " + maMoi + " thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    var hoaDon = db.HoaDons
                        .FirstOrDefault(h => h.MaHd == _maHD && h.DaXoa != true);

                    if (hoaDon == null)
                    {
                        MessageBox.Show("Không tìm thấy hóa đơn để cập nhật!", "Lỗi",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    hoaDon.NgHd = ngHd;
                    hoaDon.TriGia = _triGia;
                    hoaDon.MaNv = maNv;
                    hoaDon.TrangThai = trangThai;

                    db.SaveChanges();
                    MessageBox.Show("Cập nhật hóa đơn thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu hóa đơn: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDong_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnXuatHoaDon_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_maHD))
            {
                MessageBox.Show("Vui lòng lưu hóa đơn trước khi xuất!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!XuatHoaDonRaExcel())
                return;

            // Giống mã mẫu (PDF): sau khi xuất thành công thì chuyển trạng thái sang "Đã thanh toán".
            try
            {
                using var db = new HotelManagementContext();

                db.HoaDons
                    .Where(h => h.MaHd == _maHD && h.DaXoa != true)
                    .ExecuteUpdate(s => s.SetProperty(h => h.TrangThai, DaThanhToan));

                cboTrangThai.SelectedItem = DaThanhToan;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xuất hóa đơn nhưng không cập nhật được trạng thái thanh toán: "
                    + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// Mẫu dùng iTextSharp để xuất PDF; project không có package này nên dùng ClosedXML
        /// để xuất hóa đơn ra file Excel có cùng nội dung.
        /// </summary>
        private bool XuatHoaDonRaExcel()
        {
            using var save = new SaveFileDialog
            {
                Title = "Xuất hóa đơn",
                Filter = "Excel Workbook (*.xlsx)|*.xlsx",
                FileName = "HoaDon_" + _maHD + "_" + DateTime.Now.ToString("yyyyMMdd") + ".xlsx"
            };

            if (save.ShowDialog() != DialogResult.OK)
                return false;

            try
            {
                using var wb = new XLWorkbook();
                var ws = wb.Worksheets.Add("Hóa đơn");

                ws.Cell(1, 1).Value = "HÓA ĐƠN THANH TOÁN";
                ws.Range(1, 1, 1, 4).Merge();
                ws.Cell(1, 1).Style.Font.Bold = true;
                ws.Cell(1, 1).Style.Font.FontSize = 16;
                ws.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                string[,] thongTin =
                {
                    { "Mã hóa đơn:", txtMaHoaDon.Text },
                    { "Ngày lập:", dtpNgayHD.Value.ToString("dd/MM/yyyy") },
                    { "Khách hàng:", txtTenKH.Text },
                    { "Nhân viên lập:", cboNhanVien.Text },
                    { "Phòng:", txtMaPhong.Text },
                    { "Loại phòng:", txtTenLP.Text },
                    { "Thời gian thuê:", txtSoNgayThuePhong.Text },
                    { "Tiền thuê phòng:", txtTienThuePhong.Text }
                };

                for (int i = 0; i < thongTin.GetLength(0); i++)
                {
                    ws.Cell(i + 3, 1).Value = thongTin[i, 0];
                    ws.Cell(i + 3, 1).Style.Font.Bold = true;
                    ws.Cell(i + 3, 2).Value = thongTin[i, 1];
                }

                int dongTieuDe = thongTin.GetLength(0) + 4;
                ws.Cell(dongTieuDe, 1).Value = "DỊCH VỤ ĐÃ SỬ DỤNG";
                ws.Cell(dongTieuDe, 1).Style.Font.Bold = true;
                ws.Cell(dongTieuDe, 1).Style.Font.Italic = true;

                string[] tieuDeCot = { "Tên dịch vụ", "Đơn giá", "Số lượng", "Thành tiền" };
                for (int j = 0; j < tieuDeCot.Length; j++)
                {
                    var o = ws.Cell(dongTieuDe + 1, j + 1);
                    o.Value = tieuDeCot[j];
                    o.Style.Font.Bold = true;
                    o.Style.Fill.BackgroundColor = XLColor.FromArgb(230, 230, 230);
                }

                int soDong = 0;
                foreach (DataGridViewRow row in dtgDichVuDaDung.Rows)
                {
                    if (row.IsNewRow)
                        continue;

                    decimal donGia = Convert.ToDecimal(row.Cells["DonGia"].Value ?? 0m, _viVN);
                    decimal thanhTien = Convert.ToDecimal(row.Cells["ThanhTien"].Value ?? 0m, _viVN);
                    int dong = dongTieuDe + 2 + soDong;

                    ws.Cell(dong, 1).Value = row.Cells["TenDV"].Value?.ToString() ?? string.Empty;
                    ws.Cell(dong, 2).Value = donGia;
                    ws.Cell(dong, 2).Style.NumberFormat.Format = "#,##0";
                    ws.Cell(dong, 3).Value = row.Cells["SL"].Value?.ToString() ?? string.Empty;
                    ws.Cell(dong, 4).Value = thanhTien;
                    ws.Cell(dong, 4).Style.NumberFormat.Format = "#,##0";
                    soDong++;
                }

                if (soDong == 0)
                {
                    var oTrong = ws.Cell(dongTieuDe + 2, 1);
                    oTrong.Value = "Không sử dụng dịch vụ";
                    oTrong.Style.Font.Italic = true;
                }

                int dongTong = dongTieuDe + soDong + 3;
                ws.Cell(dongTong, 1).Value = lbTongTriGia.Text;
                ws.Cell(dongTong, 1).Style.Font.Bold = true;
                ws.Cell(dongTong, 1).Style.Font.FontSize = 14;

                ws.Cell(dongTong + 2, 1).Value = "Cảm ơn quý khách!";
                ws.Cell(dongTong + 2, 1).Style.Font.Italic = true;

                ws.Columns().AdjustToContents();
                wb.SaveAs(save.FileName);
            }
            catch (IOException)
            {
                MessageBox.Show("Không ghi được file. Có thể file đang được mở, hãy đóng lại rồi thử lần nữa.",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất hóa đơn: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            MessageBox.Show("Xuất hóa đơn thành công!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return true;
        }
    }
}
