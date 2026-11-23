using System.Globalization;
using System.Text.RegularExpressions;
using HotelManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelManagement.NhanVien;

public partial class FormThemNhanVien : Form
{
    private static readonly Regex EmailRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

    public FormThemNhanVien()
    {
        InitializeComponent();
    }

    private void FormThemNhanVien_Load(object sender, EventArgs e)
    {
        txtMaNV.MaxLength = 5;
        txtHoTenNV.MaxLength = 50;
        txtLuong.MaxLength = 15;
        txtSoDT.MaxLength = 10;
        txtSoCCCD.MaxLength = 12;
        txtDiaChi.MaxLength = 100;
        txtEmail.MaxLength = 100;

        cbChucVu.DropDownStyle = ComboBoxStyle.DropDownList;
        cbGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;
        cbChucVu.SelectedIndex = 0;
        cbGioiTinh.SelectedIndex = 0;

        dtNgaySinh.Format = DateTimePickerFormat.Short;
        dtNgaySinh.MaxDate = DateTime.Today.AddYears(-18);
        dtNgaySinh.Value = DateTime.Today.AddYears(-18);

        txtLuong.KeyPress += ChiNhapSo;
        txtSoDT.KeyPress += ChiNhapSo;
        txtSoCCCD.KeyPress += ChiNhapSo;
    }

    private void ChiNhapSo(object? sender, KeyPressEventArgs e)
    {
        if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            e.Handled = true;
    }

    private static bool ToanChuSo(string chuoi)
    {
        if (chuoi.Length == 0)
            return false;

        foreach (char c in chuoi)
        {
            if (!char.IsDigit(c))
                return false;
        }
        return true;
    }

    private void btnThemMoi_Click(object sender, EventArgs e)
    {
        string maNV = txtMaNV.Text.Trim().ToUpper();
        string tenNV = txtHoTenNV.Text.Trim();
        string chucVu = cbChucVu.SelectedItem?.ToString() ?? "";
        string luong = txtLuong.Text.Trim();
        string sdt = txtSoDT.Text.Trim();
        string cccd = txtSoCCCD.Text.Trim();
        DateTime ngaySinh = dtNgaySinh.Value.Date;
        string gioiTinh = cbGioiTinh.SelectedItem?.ToString() ?? "";
        string diaChi = txtDiaChi.Text.Trim();
        string email = txtEmail.Text.Trim();

        if (maNV == "" || tenNV == "" || chucVu == "" || luong == "" || sdt == "" ||
            cccd == "" || gioiTinh == "" || diaChi == "" || email == "")
        {
            MessageBox.Show("Vui lòng điền đầy đủ thông tin bắt buộc.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!decimal.TryParse(luong, NumberStyles.None, CultureInfo.InvariantCulture, out decimal luongSo) || luongSo < 0)
        {
            MessageBox.Show("Lương phải là số không âm.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtLuong.Focus();
            return;
        }

        if (!ToanChuSo(sdt) || sdt.Length > 10)
        {
            MessageBox.Show("Số điện thoại chỉ được chứa chữ số (tối đa 10 chữ số).", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtSoDT.Focus();
            return;
        }

        if (!ToanChuSo(cccd) || cccd.Length > 12)
        {
            MessageBox.Show("Số CCCD chỉ được chứa chữ số (tối đa 12 chữ số).", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtSoCCCD.Focus();
            return;
        }

        if (!EmailRegex.IsMatch(email))
        {
            MessageBox.Show("Email không đúng định dạng.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtEmail.Focus();
            return;
        }

        if (ngaySinh > DateTime.Today.AddYears(-18))
        {
            MessageBox.Show("Nhân viên phải đủ 18 tuổi.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            dtNgaySinh.Focus();
            return;
        }

        try
        {
            using var db = new HotelManagementContext();

            if (db.NhanViens.AsNoTracking().Any(n => n.DaXoa != true && n.MaNv == maNV))
            {
                MessageBox.Show("Mã nhân viên đã tồn tại.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaNV.Focus();
                return;
            }

            if (db.NhanViens.AsNoTracking().Any(n => n.DaXoa != true && n.Sdt == sdt))
            {
                MessageBox.Show("Số điện thoại đã tồn tại.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoDT.Focus();
                return;
            }

            if (db.NhanViens.AsNoTracking().Any(n => n.DaXoa != true && n.Cccd == cccd))
            {
                MessageBox.Show("Số CCCD đã tồn tại.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoCCCD.Focus();
                return;
            }

            if (db.NhanViens.AsNoTracking().Any(n => n.DaXoa != true && n.Email == email))
            {
                MessageBox.Show("Email đã tồn tại.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            var nhanVien = new Models.NhanVien
            {
                MaNv = maNV,
                TenNv = tenNV,
                ChucVu = chucVu,
                Luong = luongSo,
                Sdt = sdt,
                Cccd = cccd,
                NgaySinh = DateOnly.FromDateTime(ngaySinh),
                GioiTinh = gioiTinh,
                DiaChi = diaChi,
                Email = email,
                DaXoa = false
            };

            db.NhanViens.Add(nhanVien);

            if (db.SaveChanges() > 0)
            {
                MessageBox.Show("Thêm nhân viên thành công.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Thêm nhân viên thất bại!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi khi thêm nhân viên: " + ex.Message, "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnThoat_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
