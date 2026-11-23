using HotelManagement.ChiTietTienNghi;
using HotelManagement.DangNhap;
using HotelManagement.DichVu;
using HotelManagement.KhachHang;
using HotelManagement.LoaiPhong;
using HotelManagement.NhanVien;
using HotelManagement.Phong;
using HotelManagement.SoDoPhong;
using HotelManagement.TienNghi;

namespace HotelManagement;

public partial class FormMain : Form
{
    public FormMain()
    {
        InitializeComponent();
        HienThiThongTinNguoiDung();
        DangKySuKienMenu();
    }

    private void DangKySuKienMenu()
    {
        btnTrangChu.Click += (_, _) => HienThiTrangChu();
        btnSoDoPhong.Click += (_, _) => MoFormCon(new FormSoDoPhong());
        btnQuanLyPhong.Click += (_, _) => MoFormCon(new FormDanhSachPhong());
        button4.Click += (_, _) => MoFormCon(new FormDanhSachLoaiPhong());
        button9.Click += (_, _) => MoFormCon(new FormDatPhong());
        button6.Click += (_, _) => MoFormCon(new FormDanhSachKhachHang());
        button7.Click += (_, _) => MoFormCon(new FormDanhSachNhanVien());
        button11.Click += (_, _) => MoFormCon(new FormDanhSachDichVu());
        button12.Click += (_, _) => MoFormCon(new FormDanhSachTienNghi());
        button13.Click += (_, _) => HienThiDangPhatTrien("Thống kê doanh thu");
        button5.Click += (_, _) => HienThiDangPhatTrien("Danh sách tài khoản");
        button10.Click += (_, _) => HienThiDangPhatTrien("Danh sách hóa đơn");
    }

    private void FormMain_Load(object sender, EventArgs e)
    {
        HienThiTrangChu();
    }

    private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        if (MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Đăng xuất",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        Hide();
        using (var formLogin = new FormDangNhap())
        {
            if (formLogin.ShowDialog() == DialogResult.OK)
            {
                HienThiThongTinNguoiDung();
                HienThiTrangChu();
                Show();
            }
            else
            {
                Close();
            }
        }
    }

    private void HienThiThongTinNguoiDung()
    {
        lblTenNguoiDung.Text = "Xin chào, " + FormDangNhap.TenNV_DangNhap;
        lblTenNguoiDung.Left = (panelTop.Width - lblTenNguoiDung.PreferredWidth) / 2;
    }

    private void XoaNoiDungPanelMain()
    {
        foreach (Control c in panelMain.Controls.Cast<Control>().ToList())
        {
            panelMain.Controls.Remove(c);
            c.Dispose();
        }
    }

    private void MoFormCon(Form formCon)
    {
        try
        {
            XoaNoiDungPanelMain();
            formCon.TopLevel = false;
            formCon.FormBorderStyle = FormBorderStyle.None;
            formCon.Dock = DockStyle.Fill;
            panelMain.Controls.Add(formCon);
            formCon.Show();
            formCon.BringToFront();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Không thể mở chức năng: " + ex.Message, "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void HienThiTrangChu()
    {
        XoaNoiDungPanelMain();
        panelMain.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Text = "CHÀO MỪNG ĐẾN VỚI HỆ THỐNG QUẢN LÝ KHÁCH SẠN"
                   + Environment.NewLine + Environment.NewLine
                   + "Người dùng: " + FormDangNhap.TenNV_DangNhap
                   + Environment.NewLine
                   + "Chức năng: " + (FormDangNhap.CapDoQuyen_DangNhap switch
                   {
                       3 => "Quản trị viên",
                       2 => "Quản lý",
                       _ => "Nhân viên"
                   }),
            Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold),
            ForeColor = Color.DarkCyan,
            TextAlign = ContentAlignment.MiddleCenter
        });
    }

    private void HienThiDangPhatTrien(string tenChucNang)
    {
        XoaNoiDungPanelMain();
        panelMain.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Text = tenChucNang + Environment.NewLine + "(chức năng đang được xây dựng)",
            Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Italic),
            ForeColor = Color.DarkCyan,
            TextAlign = ContentAlignment.MiddleCenter
        });
    }
}
