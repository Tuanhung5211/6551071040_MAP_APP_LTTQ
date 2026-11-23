using System;
using System.Linq;
using System.Windows.Forms;
using HotelManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelManagement.KhachHang
{
    public partial class FormSuaKhachHang : Form
    {
        // Mã khách hàng cần cập nhật – được gán trực tiếp hoặc qua constructor.
        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public string MaKhachHang { get; set; } = string.Empty;

        public FormSuaKhachHang()
        {
            InitializeComponent();
        }

        // Giữ thêm constructor tiện lợi theo tài liệu tham khảo: new FormSuaKhachHang(maKH).
        public FormSuaKhachHang(string maKhachHang) : this()
        {
            MaKhachHang = maKhachHang;
        }

        private void FormSuaKhachHang_Load(object sender, EventArgs e)
        {
            txtHoVaTen.MaxLength = 50;
            txtCCCD.MaxLength = 12;
            txtSoDienThoai.MaxLength = 10;
            txtQuocTich.MaxLength = 30;
            cbGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            txtSoDienThoai.KeyPress += OnlyAllowDigits;

            if (string.IsNullOrEmpty(MaKhachHang))
            {
                MessageBox.Show("Không xác định được khách hàng cần cập nhật!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            try
            {
                using var db = new HotelManagementContext();

                var khachHang = db.KhachHangs
                    .AsNoTracking()
                    .Where(k => k.MaKh == MaKhachHang && k.DaXoa != true)
                    .Select(k => new
                    {
                        k.MaKh,
                        k.TenKh,
                        k.Sdt,
                        k.CccdPassport,
                        k.QuocTich,
                        k.GioiTinh
                    })
                    .FirstOrDefault();

                if (khachHang == null)
                {
                    MessageBox.Show("Không tìm thấy khách hàng cần cập nhật!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    DialogResult = DialogResult.Cancel;
                    Close();
                    return;
                }

                txtMaKH.Text = khachHang.MaKh;
                txtHoVaTen.Text = khachHang.TenKh;
                txtSoDienThoai.Text = khachHang.Sdt ?? "";
                txtCCCD.Text = khachHang.CccdPassport ?? "";
                txtQuocTich.Text = khachHang.QuocTich;

                int viTri = cbGioiTinh.FindStringExact(khachHang.GioiTinh);
                cbGioiTinh.SelectedIndex = viTri >= 0 ? viTri : 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi load khách hàng: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void OnlyAllowDigits(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        // CCCD là dãy số, passport có thể chứa chữ cái; cho phép chữ, số, dấu cách và '-'.
        private static bool CccdHopLe(string cccd)
        {
            if (cccd.Length == 0)
                return false;

            return cccd.All(c => char.IsLetterOrDigit(c) || char.IsWhiteSpace(c) || c == '-');
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            string tenKH = txtHoVaTen.Text.Trim();
            string sdt = txtSoDienThoai.Text.Trim();
            string cccd = txtCCCD.Text.Trim();
            string quocTich = txtQuocTich.Text.Trim();
            string gioiTinh = cbGioiTinh.Text.Trim();

            if (string.IsNullOrEmpty(tenKH))
            {
                MessageBox.Show("Vui lòng nhập họ và tên!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoVaTen.Focus();
                return;
            }

            if (string.IsNullOrEmpty(cccd))
            {
                MessageBox.Show("Vui lòng nhập số CCCD/Passport!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCCCD.Focus();
                return;
            }

            if (!CccdHopLe(cccd))
            {
                MessageBox.Show("Số CCCD/Passport chỉ được chứa chữ cái, chữ số, dấu cách hoặc dấu '-'!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCCCD.Focus();
                return;
            }

            if (sdt.Length > 0 && (sdt.Length > 10 || !sdt.All(char.IsDigit)))
            {
                MessageBox.Show("Số điện thoại chỉ được chứa tối đa 10 chữ số!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoDienThoai.Focus();
                return;
            }

            if (string.IsNullOrEmpty(quocTich))
            {
                MessageBox.Show("Vui lòng nhập quốc tịch!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQuocTich.Focus();
                return;
            }

            if (string.IsNullOrEmpty(gioiTinh))
            {
                MessageBox.Show("Vui lòng chọn giới tính!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbGioiTinh.Focus();
                return;
            }

            try
            {
                using var db = new HotelManagementContext();

                var khachHang = db.KhachHangs
                    .FirstOrDefault(k => k.MaKh == MaKhachHang && k.DaXoa != true);

                if (khachHang == null)
                {
                    MessageBox.Show("Không tìm thấy khách hàng cần cập nhật!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    DialogResult = DialogResult.Cancel;
                    Close();
                    return;
                }

                if (db.KhachHangs.Any(k => k.DaXoa != true &&
                                           k.MaKh != MaKhachHang &&
                                           k.CccdPassport == cccd))
                {
                    MessageBox.Show("Số CCCD/Passport đã tồn tại!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCCCD.Focus();
                    return;
                }

                khachHang.TenKh = tenKH;
                khachHang.Sdt = string.IsNullOrEmpty(sdt) ? null : sdt;
                khachHang.CccdPassport = cccd;
                khachHang.QuocTich = quocTich;
                khachHang.GioiTinh = gioiTinh;

                int kq = db.SaveChanges();

                if (kq > 0)
                {
                    MessageBox.Show("Cập nhật thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show("Không có thay đổi nào để cập nhật!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật khách hàng: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
