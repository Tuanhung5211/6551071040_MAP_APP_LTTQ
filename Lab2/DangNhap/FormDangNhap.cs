using HotelManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelManagement.DangNhap;

public partial class FormDangNhap : Form
{
    // Thông tin phiên đăng nhập – các form khác đọc trực tiếp, ví dụ FormDangNhap.MaNV_DangNhap
    public static string MaNV_DangNhap = string.Empty;
    public static string TenNV_DangNhap = string.Empty;
    public static int CapDoQuyen_DangNhap; // 1: Nhân viên, 2: Quản lý, 3: Admin

    public FormDangNhap()
    {
        InitializeComponent();
        ActiveControl = txtTenDangNhap;
    }

    private async void btnDangNhap_Click(object sender, EventArgs e)
    {
        string tenDangNhap = txtTenDangNhap.Text.Trim();
        string matKhau = txtMatKhau.Text;

        if (tenDangNhap.Length == 0 || matKhau.Length == 0)
        {
            MessageBox.Show("Vui lòng nhập đầy đủ thông tin.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        btnDangNhap.Enabled = false;
        try
        {
            bool hopLe = await KiemTraDangNhapAsync(tenDangNhap, matKhau);
            if (hopLe)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu.", "Đăng nhập thất bại",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMatKhau.Clear();
                txtMatKhau.Focus();
            }
        }
        catch (Exception ex)
        {
            Exception goc = ex;
            while (goc.InnerException != null)
                goc = goc.InnerException;

            MessageBox.Show(
                "Không thể kết nối CSDL HotelManagement.\n\n"
                + "Kiểm tra lại: server trong Hotelmanagementcontext.custom.cs, "
                + "CSDL đã được tạo, và đã chạy file SQL\\Database.sql chưa.\n\n"
                + "Chi tiết: " + goc.Message,
                "Lỗi kết nối CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnDangNhap.Enabled = true;
        }
    }

    private async Task<bool> KiemTraDangNhapAsync(string tenDangNhap, string matKhau)
    {
        await using var db = new HotelManagementContext();

        // DaXoa là bool? nên dùng "!= true" để chấp nhận cả NULL lẫn false.
        var tk = await db.TaiKhoans
            .AsNoTracking()
            .Where(t => t.TenTk == tenDangNhap && t.DaXoa != true)
            .Select(t => new
            {
                t.Password,
                t.MaNv,
                t.CapDoQuyen,
                TenNv = t.MaNvNavigation!.TenNv,
                NhanVienDaXoa = t.MaNvNavigation!.DaXoa
            })
            .FirstOrDefaultAsync();

        if (tk == null || tk.NhanVienDaXoa == true)
            return false;

        // So sánh phía C# vì collation mặc định của SQL Server không phân biệt hoa/thường.
        if (!string.Equals(tk.Password, matKhau, StringComparison.Ordinal))
            return false;

        MaNV_DangNhap = tk.MaNv ?? string.Empty;
        TenNV_DangNhap = tk.TenNv;
        CapDoQuyen_DangNhap = tk.CapDoQuyen;
        Tag = tk.TenNv;
        return true;
    }

    private void txtMatKhau_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            btnDangNhap.PerformClick();
        }
    }

    private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        MessageBox.Show(
            "Vui lòng liên hệ quản trị viên để đặt lại mật khẩu.\n\n"
            + "Tài khoản dùng để test:\n"
            + "  • admin / 123456  (Quản trị viên)\n"
            + "  • letan / 123456  (Nhân viên)",
            "Quên mật khẩu", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
