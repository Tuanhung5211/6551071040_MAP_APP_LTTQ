using System.ComponentModel;
using ClosedXML.Excel;
using HotelManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelManagement.PhieuThue
{
    public partial class FormDanhSachDichVuPhongDaDung : Form
    {
        private readonly Image _iconXoa = Properties.Resources.delete;

        private sealed class DongDichVu
        {
            public string MaDV { get; set; } = "";
            public string TenDV { get; set; } = "";
            public decimal DonGia { get; set; }
            public int SL { get; set; }
            public decimal ThanhTien { get; set; }
        }

        private List<DongDichVu> _danhSach = new List<DongDichVu>();
        private List<DongDichVu> _dangHienThi = new List<DongDichVu>();

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string? MaChiTietDatPhong { get; set; }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string? MaPhong { get; set; }

        public FormDanhSachDichVuPhongDaDung()
        {
            InitializeComponent();

            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            AcceptButton = btnThoat;
            CancelButton = btnThoat;

            Load += FormDanhSachDichVuPhongDaDung_Load;
        }

        private void FormDanhSachDichVuPhongDaDung_Load(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(MaChiTietDatPhong) || string.IsNullOrEmpty(MaPhong))
            {
                MessageBox.Show("Chưa xác định được chi tiết phiếu thuê cần xem.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnThemDV.Enabled = false;
                return;
            }

            lbSoCTPhieu.Text = "Mã chi tiết phiếu: " + MaChiTietDatPhong;
            lbSoPhong.Text = "Số phòng: " + MaPhong;

            CauHinhLuoi();
            LoadDanhSachDichVu();
        }

        private void CauHinhLuoi()
        {
            if (dtgDanhSachDichVu.Columns.Count > 0)
                return;

            dtgDanhSachDichVu.AutoGenerateColumns = false;
            dtgDanhSachDichVu.ReadOnly = true;
            dtgDanhSachDichVu.AllowUserToAddRows = false;
            dtgDanhSachDichVu.AllowUserToDeleteRows = false;
            dtgDanhSachDichVu.AllowUserToResizeRows = false;
            dtgDanhSachDichVu.MultiSelect = false;
            dtgDanhSachDichVu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgDanhSachDichVu.RowHeadersVisible = false;
            dtgDanhSachDichVu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtgDanhSachDichVu.RowTemplate.Height = 32;

            dtgDanhSachDichVu.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "MaDV",
                DataPropertyName = "MaDV",
                HeaderText = "Mã dịch vụ"
            });

            dtgDanhSachDichVu.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TenDV",
                DataPropertyName = "TenDV",
                HeaderText = "Tên dịch vụ"
            });

            var cotDonGia = new DataGridViewTextBoxColumn
            {
                Name = "DonGia",
                DataPropertyName = "DonGia",
                HeaderText = "Đơn giá"
            };
            cotDonGia.DefaultCellStyle.Format = "N0";
            cotDonGia.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dtgDanhSachDichVu.Columns.Add(cotDonGia);

            var cotSoLuong = new DataGridViewTextBoxColumn
            {
                Name = "SL",
                DataPropertyName = "SL",
                HeaderText = "Số lượng"
            };
            cotSoLuong.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dtgDanhSachDichVu.Columns.Add(cotSoLuong);

            var cotThanhTien = new DataGridViewTextBoxColumn
            {
                Name = "ThanhTien",
                DataPropertyName = "ThanhTien",
                HeaderText = "Thành tiền"
            };
            cotThanhTien.DefaultCellStyle.Format = "N0";
            cotThanhTien.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dtgDanhSachDichVu.Columns.Add(cotThanhTien);

            var cotXoa = new DataGridViewImageColumn
            {
                Name = "Xoa",
                HeaderText = "Xóa",
                Image = _iconXoa,
                ToolTipText = "Xóa dịch vụ đã dùng này",
                ImageLayout = DataGridViewImageCellLayout.Zoom,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = 60,
                Resizable = DataGridViewTriState.False,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            dtgDanhSachDichVu.Columns.Add(cotXoa);
        }

        private void LoadDanhSachDichVu()
        {
            string? maCTDP = MaChiTietDatPhong;

            try
            {
                using var db = new HotelManagementContext();

                _danhSach = db.Ctdvs
                    .AsNoTracking()
                    .Where(v => v.MaCtdp == maCTDP && v.DaXoa != true)
                    .OrderBy(v => v.MaDv)
                    .Select(v => new DongDichVu
                    {
                        MaDV = v.MaDv,
                        TenDV = v.MaDvNavigation.TenDv,
                        DonGia = v.MaDvNavigation.DonGia,
                        SL = v.Sl,
                        ThanhTien = v.ThanhTien
                    })
                    .ToList();

                HienThiDanhSach();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách dịch vụ đã dùng: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HienThiDanhSach()
        {
            string tuKhoa = txtTimKiem.Text.Trim();

            _dangHienThi = string.IsNullOrEmpty(tuKhoa)
                ? _danhSach.ToList()
                : _danhSach.Where(d =>
                        d.MaDV.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase)
                        || d.TenDV.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase))
                    .ToList();

            dtgDanhSachDichVu.DataSource = null;
            dtgDanhSachDichVu.DataSource = _dangHienThi;
            dtgDanhSachDichVu.ClearSelection();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            HienThiDanhSach();
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (_dangHienThi.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var hopLuu = new SaveFileDialog
            {
                Title = "Xuất danh sách dịch vụ đã dùng",
                Filter = "Excel Workbook (*.xlsx)|*.xlsx",
                FileName = "DanhSachDichVuDaDung_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx"
            };

            if (hopLuu.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                using var workbook = new XLWorkbook();
                var worksheet = workbook.Worksheets.Add("Dịch vụ đã dùng");

                string[] tieuDe = { "Mã dịch vụ", "Tên dịch vụ", "Đơn giá", "Số lượng", "Thành tiền" };
                for (int i = 0; i < tieuDe.Length; i++)
                {
                    var o = worksheet.Cell(1, i + 1);
                    o.Value = tieuDe[i];
                    o.Style.Font.Bold = true;
                    o.Style.Fill.BackgroundColor = XLColor.LightGray;
                }

                int dong = 2;
                foreach (var d in _dangHienThi)
                {
                    worksheet.Cell(dong, 1).Value = d.MaDV;
                    worksheet.Cell(dong, 2).Value = d.TenDV;
                    worksheet.Cell(dong, 3).Value = d.DonGia;
                    worksheet.Cell(dong, 3).Style.NumberFormat.Format = "#,##0";
                    worksheet.Cell(dong, 4).Value = d.SL;
                    worksheet.Cell(dong, 5).Value = d.ThanhTien;
                    worksheet.Cell(dong, 5).Style.NumberFormat.Format = "#,##0";
                    dong++;
                }

                worksheet.Columns().AdjustToContents();
                workbook.SaveAs(hopLuu.FileName);

                MessageBox.Show("Xuất dữ liệu thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (IOException ex)
            {
                MessageBox.Show("Không thể ghi file, hãy kiểm tra file có đang được mở không: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất Excel: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThemDV_Click(object sender, EventArgs e)
        {
            try
            {
                using (var frm = new FormThemDichVuPhongDaDung())
                {
                    frm.MaChiTietDatPhong = MaChiTietDatPhong;
                    frm.MaPhong = MaPhong;
                    frm.ShowDialog();
                }

                LoadDanhSachDichVu();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm dịch vụ: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dtgDanhSachDichVu_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (dtgDanhSachDichVu.Columns[e.ColumnIndex].Name != "Xoa")
                return;

            string? maDV = dtgDanhSachDichVu.Rows[e.RowIndex].Cells["MaDV"].Value?.ToString();
            if (string.IsNullOrEmpty(maDV) || string.IsNullOrEmpty(MaChiTietDatPhong))
                return;

            string tenDV = dtgDanhSachDichVu.Rows[e.RowIndex].Cells["TenDV"].Value?.ToString() ?? maDV;

            if (MessageBox.Show($"Bạn có chắc muốn xóa dịch vụ {tenDV} ({maDV}) khỏi phòng này không?",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using var db = new HotelManagementContext();

                var dichVuDaDung = db.Ctdvs.FirstOrDefault(
                    v => v.MaCtdp == MaChiTietDatPhong && v.MaDv == maDV && v.DaXoa != true);

                if (dichVuDaDung == null)
                {
                    MessageBox.Show("Không tìm thấy dịch vụ cần xóa.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                dichVuDaDung.DaXoa = true;

                // Trả lại số lượng đã dùng vào kho (nếu dịch vụ có giới hạn số lượng).
                var dichVu = db.DichVus.FirstOrDefault(d => d.MaDv == maDV && d.DaXoa != true);
                if (dichVu != null && dichVu.SlconLai >= 0)
                    dichVu.SlconLai += dichVuDaDung.Sl;

                db.SaveChanges();

                MessageBox.Show("Đã xóa dịch vụ thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSachDichVu();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa dịch vụ đã dùng: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
