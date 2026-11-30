using System.ComponentModel;
using HotelManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelManagement.PhieuThue
{
    public partial class FormSuaChiTietPhieuThue : Form
    {
        private string? _maCtdp;
        private string? _trangThaiHienTai;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string? MaPhieuThue { get; set; }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string? MaPhong { get; set; }

        // Tùy chọn: nếu caller đã biết mã CTDP thì dùng trực tiếp, không cần tìm theo phòng.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string? MaChiTietDatPhong { get; set; }

        public FormSuaChiTietPhieuThue()
        {
            InitializeComponent();

            Text = "Cập nhật chi tiết phiếu thuê";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            AcceptButton = btnCapNhat;
            CancelButton = btnThoat;

            cbTrangThaiCTDP.DropDownStyle = ComboBoxStyle.DropDownList;
            if (cbTrangThaiCTDP.Items.Count > 0)
                cbTrangThaiCTDP.SelectedIndex = 0;

            txtSoNguoi.MaxLength = 3;
            txtDonGia.MaxLength = 12;
            txtSoNguoi.KeyPress += txtSoNguoi_KeyPress;
            txtDonGia.KeyPress += txtDonGia_KeyPress;

            Load += FormSuaChiTietPhieuThue_Load;
        }

        private void FormSuaChiTietPhieuThue_Load(object? sender, EventArgs e)
        {
            string? maCTDP = MaChiTietDatPhong;
            string? maPT = MaPhieuThue;
            string? maPH = MaPhong;

            if (string.IsNullOrEmpty(maCTDP) &&
                (string.IsNullOrEmpty(maPT) || string.IsNullOrEmpty(maPH)))
            {
                MessageBox.Show("Chưa xác định được chi tiết phiếu thuê cần cập nhật.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnCapNhat.Enabled = false;
                return;
            }

            try
            {
                using var db = new HotelManagementContext();

                var query = db.Ctdps.AsNoTracking().Where(c => c.DaXoa != true);

                var chiTiet = string.IsNullOrEmpty(maCTDP)
                    ? query.Where(c => c.MaPt == maPT && c.MaPh == maPH)
                           .OrderByDescending(c => c.MaCtdp)
                           .Select(c => new
                           {
                               c.MaCtdp,
                               c.TrangThai,
                               c.SoNguoi,
                               c.CheckIn,
                               c.CheckOut,
                               c.DonGia
                           })
                           .FirstOrDefault()
                    : query.Where(c => c.MaCtdp == maCTDP)
                           .Select(c => new
                           {
                               c.MaCtdp,
                               c.TrangThai,
                               c.SoNguoi,
                               c.CheckIn,
                               c.CheckOut,
                               c.DonGia
                           })
                           .FirstOrDefault();

                if (chiTiet == null)
                {
                    MessageBox.Show("Không tìm thấy chi tiết phiếu thuê của phòng " + (maPH ?? maCTDP) + ".",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    btnCapNhat.Enabled = false;
                    return;
                }

                _maCtdp = chiTiet.MaCtdp;
                _trangThaiHienTai = chiTiet.TrangThai;

                lbMaCTDP.Text = "Cập nhật chi tiết phiếu thuê " + _maCtdp;

                txtSoNguoi.Text = chiTiet.SoNguoi?.ToString() ?? "1";
                txtDonGia.Text = (chiTiet.DonGia ?? 0).ToString("0");
                GanNgay(dtpCheckIn, chiTiet.CheckIn);
                GanNgay(dtpCheckOut, chiTiet.CheckOut);

                int viTri = cbTrangThaiCTDP.Items.IndexOf(_trangThaiHienTai ?? "");
                cbTrangThaiCTDP.SelectedIndex = viTri >= 0 ? viTri : 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải thông tin chi tiết phiếu thuê: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnCapNhat.Enabled = false;
            }
        }

        private void txtSoNguoi_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void txtDonGia_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void btnCapNhat_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_maCtdp))
            {
                MessageBox.Show("Chưa xác định được chi tiết phiếu thuê cần cập nhật.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string? trangThaiMoi = cbTrangThaiCTDP.SelectedItem?.ToString()?.Trim();

            if (string.IsNullOrEmpty(trangThaiMoi))
            {
                MessageBox.Show("Vui lòng chọn trạng thái!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbTrangThaiCTDP.Focus();
                return;
            }

            if (!int.TryParse(txtSoNguoi.Text.Trim(), out int soNguoiMoi) || soNguoiMoi <= 0)
            {
                MessageBox.Show("Số người không hợp lệ.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoNguoi.Focus();
                return;
            }

            if (!decimal.TryParse(txtDonGia.Text.Trim(), out decimal donGiaMoi) || donGiaMoi <= 0)
            {
                MessageBox.Show("Đơn giá không hợp lệ.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDonGia.Focus();
                return;
            }

            DateTime checkInMoi = LamTron(dtpCheckIn.Value);
            DateTime checkOutMoi = LamTron(dtpCheckOut.Value);

            if (checkOutMoi <= checkInMoi)
            {
                MessageBox.Show("Check-out phải sau check-in.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpCheckOut.Focus();
                return;
            }

            try
            {
                using var db = new HotelManagementContext();

                // Truy vấn có theo dõi để EF Core ghi nhận thay đổi khi SaveChanges().
                var chiTiet = db.Ctdps.FirstOrDefault(c => c.MaCtdp == _maCtdp && c.DaXoa != true);

                if (chiTiet == null)
                {
                    MessageBox.Show("Không tìm thấy chi tiết phiếu thuê cần cập nhật.", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (chiTiet.TrangThai != "Đã đặt" && chiTiet.TrangThai != "Đang thuê")
                {
                    MessageBox.Show("Chỉ có thể cập nhật chi tiết phiếu đang ở trạng thái \"Đã đặt\" hoặc \"Đang thuê\"!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                bool doiTrangThai = !string.Equals(chiTiet.TrangThai ?? "", trangThaiMoi,
                    StringComparison.Ordinal);
                bool doiSoNguoi = chiTiet.SoNguoi != soNguoiMoi;
                bool doiDonGia = chiTiet.DonGia != donGiaMoi;
                bool doiNgay = LamTron(chiTiet.CheckIn) != checkInMoi ||
                               LamTron(chiTiet.CheckOut) != checkOutMoi;

                decimal thanhTienMoi = TinhThanhTien(chiTiet.TheoGio == true, donGiaMoi,
                    checkInMoi, checkOutMoi);
                bool doiThanhTien = chiTiet.ThanhTien != thanhTienMoi;

                if (!doiTrangThai && !doiSoNguoi && !doiDonGia && !doiNgay && !doiThanhTien)
                {
                    MessageBox.Show("Thông tin không thay đổi nên không có gì để cập nhật.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (doiNgay && !string.IsNullOrEmpty(chiTiet.MaPh) &&
                    db.Ctdps.Any(c => c.MaPh == chiTiet.MaPh
                                      && c.MaCtdp != chiTiet.MaCtdp
                                      && c.DaXoa != true
                                      && c.CheckIn < checkOutMoi
                                      && c.CheckOut > checkInMoi))
                {
                    MessageBox.Show("Phòng này đã có phiếu thuê trùng với thời gian bạn chọn.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                chiTiet.SoNguoi = soNguoiMoi;
                chiTiet.DonGia = donGiaMoi;
                chiTiet.CheckIn = checkInMoi;
                chiTiet.CheckOut = checkOutMoi;
                chiTiet.ThanhTien = thanhTienMoi;

                if (doiTrangThai)
                {
                    chiTiet.TrangThai = trangThaiMoi;

                    var phong = db.Phongs.FirstOrDefault(p => p.MaPh == chiTiet.MaPh);

                    if (phong != null)
                    {
                        if (trangThaiMoi == "Đang thuê")
                        {
                            phong.Ttph = "Đang thuê";
                        }
                        else if (trangThaiMoi == "Đã thanh toán")
                        {
                            bool conPhieuKhac = db.Ctdps.Any(c => c.MaPh == chiTiet.MaPh
                                                                  && c.MaCtdp != chiTiet.MaCtdp
                                                                  && c.DaXoa != true
                                                                  && (c.TrangThai == "Đã đặt" ||
                                                                      c.TrangThai == "Đang thuê"));

                            if (!conPhieuKhac &&
                                (phong.Ttph == "Đang thuê" || phong.Ttph == "Đã đặt"))
                                phong.Ttph = "Bình thường";
                        }
                    }
                }

                int rows = db.SaveChanges();
                if (rows == 0)
                {
                    MessageBox.Show("Không có thay đổi để lưu.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                MessageBox.Show("Cập nhật trạng thái thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (DbUpdateException ex)
            {
                MessageBox.Show("Lỗi khi cập nhật: " + (ex.InnerException?.Message ?? ex.Message), "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private static void GanNgay(DateTimePicker picker, DateTime value)
        {
            if (value < picker.MinDate)
                picker.Value = picker.MinDate;
            else if (value > picker.MaxDate)
                picker.Value = picker.MaxDate;
            else
                picker.Value = value;
        }

        private static DateTime LamTron(DateTime value)
        {
            return new DateTime(value.Year, value.Month, value.Day, value.Hour, value.Minute, 0);
        }

        private static decimal TinhThanhTien(bool theoGio, decimal donGia,
            DateTime checkIn, DateTime checkOut)
        {
            if (theoGio)
            {
                int soGio = Math.Max(1, (int)Math.Ceiling((checkOut - checkIn).TotalHours));
                return donGia * soGio;
            }

            int soNgay = Math.Max(1, (checkOut.Date - checkIn.Date).Days);
            return donGia * soNgay;
        }
    }
}
