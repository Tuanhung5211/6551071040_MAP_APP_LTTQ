using System.Globalization;
using ClosedXML.Excel;
using HotelManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelManagement.HoaDon
{
    /// <summary>
    /// Danh sách hóa đơn thuê phòng: tìm kiếm, lọc theo ngày lập, xuất Excel,
    /// lập mới / xem / sửa / xóa mềm hóa đơn.
    /// </summary>
    public partial class FormDanhSachHoaDon : Form
    {
        private readonly CultureInfo _viVN = new("vi-VN");
        private readonly Image _iconChiTiet = Properties.Resources.details;
        private readonly Image _iconSua = Properties.Resources.edit;
        private readonly Image _iconXoa = Properties.Resources.delete;

        public FormDanhSachHoaDon()
        {
            InitializeComponent();
        }

        private void FormDanhSachHoaDon_Load(object? sender, EventArgs e)
        {
            dtpNgayLap.Format = DateTimePickerFormat.Short;
            dtpNgayLap.ShowCheckBox = true;
            dtpNgayLap.Checked = false;

            KhoiTaoBangDuLieu();
            LoadDanhSachHoaDon();
        }

        private void KhoiTaoBangDuLieu()
        {
            if (dtgDanhSachHoaDon.Columns.Count > 0)
                return;

            dtgDanhSachHoaDon.AllowUserToAddRows = false;
            dtgDanhSachHoaDon.AllowUserToDeleteRows = false;
            dtgDanhSachHoaDon.AllowUserToResizeRows = false;
            dtgDanhSachHoaDon.ReadOnly = true;
            dtgDanhSachHoaDon.MultiSelect = false;
            dtgDanhSachHoaDon.RowHeadersVisible = false;
            dtgDanhSachHoaDon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgDanhSachHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtgDanhSachHoaDon.RowTemplate.Height = 40;

            dtgDanhSachHoaDon.Columns.Add("MaHD", "Mã hóa đơn");
            dtgDanhSachHoaDon.Columns.Add("NgHD", "Ngày lập");
            dtgDanhSachHoaDon.Columns.Add("TenNV", "Nhân viên");
            dtgDanhSachHoaDon.Columns.Add("MaCTDP", "Mã chi tiết phiếu");
            dtgDanhSachHoaDon.Columns.Add("TriGia", "Trị giá");
            dtgDanhSachHoaDon.Columns.Add("TrangThai", "Trạng thái");

            dtgDanhSachHoaDon.Columns["MaHD"]!.FillWeight = 14;
            dtgDanhSachHoaDon.Columns["NgHD"]!.FillWeight = 14;
            dtgDanhSachHoaDon.Columns["TenNV"]!.FillWeight = 20;
            dtgDanhSachHoaDon.Columns["MaCTDP"]!.FillWeight = 16;
            dtgDanhSachHoaDon.Columns["TriGia"]!.FillWeight = 16;
            dtgDanhSachHoaDon.Columns["TrangThai"]!.FillWeight = 16;

            dtgDanhSachHoaDon.Columns["NgHD"]!.DefaultCellStyle.Format = "dd/MM/yyyy";
            dtgDanhSachHoaDon.Columns["TriGia"]!.DefaultCellStyle.Format = "N0";
            dtgDanhSachHoaDon.Columns["TriGia"]!.DefaultCellStyle.FormatProvider = _viVN;
            dtgDanhSachHoaDon.Columns["TriGia"]!.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            dtgDanhSachHoaDon.Columns.Add(TaoCotAnh("colXemChiTiet", "Chi tiết",
                "Xem thông tin chi tiết hóa đơn", _iconChiTiet));
            dtgDanhSachHoaDon.Columns.Add(TaoCotAnh("colSua", "Sửa",
                "Cập nhật hóa đơn", _iconSua));
            dtgDanhSachHoaDon.Columns.Add(TaoCotAnh("colXoa", "Xóa",
                "Xóa hóa đơn", _iconXoa));
        }

        private static DataGridViewImageColumn TaoCotAnh(string ten, string tieuDe,
            string goiY, Image anh)
        {
            return new DataGridViewImageColumn
            {
                Name = ten,
                HeaderText = tieuDe,
                ToolTipText = goiY,
                ImageLayout = DataGridViewImageCellLayout.Zoom,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = 70,
                Resizable = DataGridViewTriState.False,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
        }

        public void LoadDanhSachHoaDon()
        {
            try
            {
                if (dtgDanhSachHoaDon.Columns.Count == 0)
                    KhoiTaoBangDuLieu();

                string tuKhoa = txtTimKiem.Text.Trim();

                using var db = new HotelManagementContext();

                IQueryable<Models.HoaDon> query = db.HoaDons
                    .AsNoTracking()
                    .Where(h => h.DaXoa != true);

                if (tuKhoa.Length > 0)
                {
                    query = query.Where(h =>
                        h.MaHd.Contains(tuKhoa) ||
                        h.MaCtdp != null && h.MaCtdp.Contains(tuKhoa) ||
                        h.MaNvNavigation != null && h.MaNvNavigation.TenNv.Contains(tuKhoa) ||
                        h.MaCtdpNavigation != null && h.MaCtdpNavigation.MaPtNavigation != null &&
                        h.MaCtdpNavigation.MaPtNavigation.MaKhNavigation != null &&
                        (h.MaCtdpNavigation.MaPtNavigation.MaKhNavigation.TenKh.Contains(tuKhoa) ||
                         h.MaCtdpNavigation.MaPtNavigation.MaKhNavigation.CccdPassport != null &&
                         h.MaCtdpNavigation.MaPtNavigation.MaKhNavigation.CccdPassport.Contains(tuKhoa)));
                }

                if (dtpNgayLap.Checked)
                {
                    DateTime ngayBatDau = dtpNgayLap.Value.Date;
                    DateTime ngayKetThuc = ngayBatDau.AddDays(1);
                    query = query.Where(h => h.NgHd >= ngayBatDau && h.NgHd < ngayKetThuc);
                }

                var danhSach = query
                    .OrderByDescending(h => h.NgHd)
                    .ThenBy(h => h.MaHd)
                    .Select(h => new
                    {
                        h.MaHd,
                        h.NgHd,
                        TenNV = h.MaNvNavigation != null ? h.MaNvNavigation.TenNv : "",
                        h.MaCtdp,
                        TriGia = (h.MaCtdpNavigation != null ? h.MaCtdpNavigation.ThanhTien : 0)
                            + (h.MaCtdpNavigation != null
                                ? h.MaCtdpNavigation.Ctdvs
                                    .Where(c => c.DaXoa != true)
                                    .Sum(c => c.ThanhTien != 0 ? c.ThanhTien : c.DonGia * c.Sl)
                                : 0),
                        h.TrangThai
                    })
                    .ToList();

                dtgDanhSachHoaDon.Rows.Clear();

                foreach (var hd in danhSach)
                {
                    dtgDanhSachHoaDon.Rows.Add(
                        hd.MaHd,
                        (object?)hd.NgHd ?? DBNull.Value,
                        hd.TenNV ?? string.Empty,
                        hd.MaCtdp ?? string.Empty,
                        hd.TriGia,
                        hd.TrangThai,
                        _iconChiTiet,
                        _iconSua,
                        _iconXoa
                    );
                }

                dtgDanhSachHoaDon.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi load danh sách hóa đơn: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXuatExcel_Click(object? sender, EventArgs e)
        {
            if (dtgDanhSachHoaDon.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var hopLuu = new SaveFileDialog
            {
                Title = "Xuất danh sách hóa đơn",
                Filter = "Excel Workbook (*.xlsx)|*.xlsx",
                FileName = "DanhSachHoaDon_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx"
            };

            if (hopLuu.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                string[] tenCot = { "MaHD", "NgHD", "TenNV", "MaCTDP", "TriGia", "TrangThai" };

                using (var wb = new XLWorkbook())
                {
                    var ws = wb.Worksheets.Add("Danh sách hóa đơn");

                    for (int j = 0; j < tenCot.Length; j++)
                        ws.Cell(1, j + 1).Value = dtgDanhSachHoaDon.Columns[tenCot[j]]!.HeaderText;
                    ws.Range(1, 1, 1, tenCot.Length).Style.Font.Bold = true;

                    for (int i = 0; i < dtgDanhSachHoaDon.Rows.Count; i++)
                    {
                        for (int j = 0; j < tenCot.Length; j++)
                        {
                            var o = ws.Cell(i + 2, j + 1);
                            object? giaTri = dtgDanhSachHoaDon.Rows[i].Cells[tenCot[j]].Value;

                            switch (giaTri)
                            {
                                case DateTime ngay:
                                    o.Value = ngay;
                                    o.Style.NumberFormat.Format = "dd/MM/yyyy";
                                    break;
                                case decimal soTien:
                                    o.Value = soTien;
                                    o.Style.NumberFormat.Format = "#,##0";
                                    break;
                                default:
                                    o.Value = giaTri?.ToString() ?? string.Empty;
                                    break;
                            }
                        }
                    }

                    ws.Columns().AdjustToContents();
                    wb.SaveAs(hopLuu.FileName);
                }

                var traLoi = MessageBox.Show(
                    "Xuất dữ liệu thành công!\nBạn có muốn mở file vừa xuất không?",
                    "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (traLoi == DialogResult.Yes)
                {
                    System.Diagnostics.Process.Start(
                        new System.Diagnostics.ProcessStartInfo(hopLuu.FileName)
                        {
                            UseShellExecute = true
                        });
                }
            }
            catch (IOException)
            {
                MessageBox.Show("Không ghi được file. Có thể file đang được mở trong Excel, hãy đóng lại rồi thử lần nữa.",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất file Excel: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Chọn một chi tiết phiếu thuê chưa có hóa đơn (dựng nhanh dialog bằng code
        /// để không phải thêm file form mới).
        /// </summary>
        private string? ChonCtdp()
        {
            using var db = new HotelManagementContext();

            var danhSach = db.Ctdps
                .AsNoTracking()
                .Where(c => c.DaXoa != true
                    && !db.HoaDons.Any(h => h.MaCtdp == c.MaCtdp && h.DaXoa != true))
                .OrderBy(c => c.MaCtdp)
                .Select(c => new
                {
                    c.MaCtdp,
                    c.MaPh,
                    TenKH = c.MaPtNavigation == null ? null
                        : (c.MaPtNavigation.MaKhNavigation == null ? null : c.MaPtNavigation.MaKhNavigation.TenKh),
                    c.CheckIn
                })
                .ToList();

            if (danhSach.Count == 0)
            {
                MessageBox.Show("Không có chi tiết phiếu thuê nào chưa lập hóa đơn!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }

            var cacMuc = danhSach.Select(c => new
            {
                c.MaCtdp,
                HienThi = c.MaCtdp + " | " + (c.MaPh ?? string.Empty) + " | "
                    + (c.TenKH ?? string.Empty) + " | " + c.CheckIn.ToString("dd/MM/yyyy")
            }).ToList();

            using var frm = new Form
            {
                Text = "Chọn chi tiết phiếu thuê",
                StartPosition = FormStartPosition.CenterScreen,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                ShowInTaskbar = false,
                ClientSize = new Size(520, 145),
                ShowIcon = false
            };

            var lb = new Label
            {
                Text = "Chọn CTDP:",
                AutoSize = true,
                Location = new Point(16, 20)
            };
            var cbo = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(16, 45),
                Size = new Size(488, 32),
                DisplayMember = "HienThi",
                ValueMember = "MaCtdp",
                DataSource = cacMuc
            };
            cbo.SelectedIndex = 0;

            var btnOK = new Button
            {
                Text = "OK",
                DialogResult = DialogResult.OK,
                Location = new Point(328, 96),
                Size = new Size(85, 34)
            };
            var btnHuy = new Button
            {
                Text = "Hủy",
                DialogResult = DialogResult.Cancel,
                Location = new Point(419, 96),
                Size = new Size(85, 34)
            };

            frm.AcceptButton = btnOK;
            frm.CancelButton = btnHuy;
            frm.Controls.Add(lb);
            frm.Controls.Add(cbo);
            frm.Controls.Add(btnOK);
            frm.Controls.Add(btnHuy);

            return frm.ShowDialog() == DialogResult.OK
                ? cbo.SelectedValue?.ToString()
                : null;
        }

        private void btnLapHoaDon_Click(object? sender, EventArgs e)
        {
            try
            {
                string? maCtdp = ChonCtdp();
                if (string.IsNullOrWhiteSpace(maCtdp))
                    return;

                using (var frm = new FormHoaDon { MaCtdp = maCtdp })
                {
                    frm.ShowDialog();
                }

                LoadDanhSachHoaDon();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lập hóa đơn: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TimKiemHoaDon()
        {
            LoadDanhSachHoaDon();
        }

        private void txtTimKiem_TextChanged(object? sender, EventArgs e)
        {
            TimKiemHoaDon();
        }

        private void dtpNgayLap_ValueChanged(object? sender, EventArgs e)
        {
            TimKiemHoaDon();
        }

        private void dtgDanhSachHoaDon_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            DataGridViewRow row = dtgDanhSachHoaDon.Rows[e.RowIndex];
            string? maHD = row.Cells["MaHD"].Value?.ToString();
            if (string.IsNullOrWhiteSpace(maHD))
                return;

            string tenCot = dtgDanhSachHoaDon.Columns[e.ColumnIndex].Name;

            try
            {
                if (tenCot == "colXemChiTiet" || tenCot == "colSua")
                {
                    using (var frm = new FormHoaDon(maHD))
                    {
                        frm.ShowDialog();
                    }

                    LoadDanhSachHoaDon();
                }
                else if (tenCot == "colXoa")
                {
                    string tenNV = row.Cells["TenNV"].Value?.ToString() ?? string.Empty;

                    var traLoi = MessageBox.Show(
                        $"Bạn có chắc muốn xóa hóa đơn {maHD} ({tenNV}) không?", "Xác nhận",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (traLoi == DialogResult.Yes)
                    {
                        XoaHoaDon(maHD);
                        LoadDanhSachHoaDon();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xử lý yêu cầu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void XoaHoaDon(string maHD)
        {
            try
            {
                using var db = new HotelManagementContext();

                var hoaDon = db.HoaDons
                    .FirstOrDefault(h => h.MaHd == maHD && h.DaXoa != true);

                if (hoaDon == null)
                {
                    MessageBox.Show("Không tìm thấy hóa đơn để xóa.", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                hoaDon.DaXoa = true;
                db.SaveChanges();

                MessageBox.Show("Đã xóa hóa đơn thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa hóa đơn: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
