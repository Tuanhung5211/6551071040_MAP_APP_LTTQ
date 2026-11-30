using System.Drawing.Drawing2D;
using HotelManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelManagement.BaoCao;

// Dashboard thống kê theo mẫu lab 3 (dùng WinForms + GDI+ thay FastReport).
public partial class FormBaoCaoThongKe : Form
{
    private readonly List<(string Ten, decimal GiaTri)> _doanhThuTheoLoai = new();
    private readonly List<(string Ten, int SoLuong)> _soPhongTheoLoai = new();
    private readonly List<(string Ten, decimal GiaTri)> _doanhThuTheoDichVu = new();

    public FormBaoCaoThongKe()
    {
        InitializeComponent();
    }

    private void FormBaoCaoThongKe_Load(object? sender, EventArgs e)
    {
        dtpTuNgay.Value = DateTime.Today.AddDays(-30);
        dtpDenNgay.Value = DateTime.Today;
        TaiLaiDuLieu();
    }

    private void btnXemThongKe_Click(object? sender, EventArgs e)
    {
        TaiLaiDuLieu();
    }

    private void TaiLaiDuLieu()
    {
        DateTime tu = dtpTuNgay.Value.Date;
        DateTime den = dtpDenNgay.Value.Date.AddDays(1).AddTicks(-1);

        if (tu > den)
        {
            MessageBox.Show("Từ ngày phải trước hoặc bằng đến ngày.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            using var db = new HotelManagementContext();

            var cacCtdp = db.Ctdps
                .AsNoTracking()
                .Where(c => c.DaXoa != true && c.CheckIn >= tu && c.CheckIn <= den)
                .Include(c => c.MaPhNavigation!).ThenInclude(p => p!.MaLphNavigation)
                .Include(c => c.Ctdvs).ThenInclude(v => v.MaDvNavigation)
                .ToList();

            var cacCtdv = cacCtdp.SelectMany(c => c.Ctdvs)
                .Where(v => v.DaXoa != true)
                .ToList();

            lblDoanhThuPhong.Text = cacCtdp.Sum(c => c.ThanhTien).ToString("#,##0") + " VNĐ";
            lblDoanhThuDichVu.Text = cacCtdv.Sum(v => v.ThanhTien).ToString("#,##0") + " VNĐ";
            lblSoPhongDat.Text = cacCtdp.Count.ToString();

            _doanhThuTheoLoai.Clear();
            _soPhongTheoLoai.Clear();
            _doanhThuTheoDichVu.Clear();

            foreach (var nhom in cacCtdp
                         .GroupBy(c => TenLoaiPhong(c))
                         .Select(g => (Ten: g.Key, Tien: g.Sum(c => c.ThanhTien), SoLuong: g.Count()))
                         .OrderByDescending(x => x.Tien))
            {
                _doanhThuTheoLoai.Add((nhom.Ten, nhom.Tien));
                _soPhongTheoLoai.Add((nhom.Ten, nhom.SoLuong));
            }

            foreach (var nhom in cacCtdv
                         .GroupBy(v => v.MaDvNavigation?.TenDv ?? "Khác")
                         .Select(g => (Ten: g.Key, Tien: g.Sum(v => v.ThanhTien)))
                         .OrderByDescending(x => x.Tien))
            {
                _doanhThuTheoDichVu.Add((nhom.Ten, nhom.Tien));
            }

            lblTopLoaiPhongDoanhThu.Text = _doanhThuTheoLoai.Count > 0
                ? "Loại phòng doanh thu cao nhất: " + _doanhThuTheoLoai[0].Ten +
                  " (" + _doanhThuTheoLoai[0].GiaTri.ToString("#,##0") + " VNĐ)"
                : "Loại phòng doanh thu cao nhất: không có dữ liệu";

            var nhieuNhat = _soPhongTheoLoai.OrderByDescending(x => x.SoLuong).FirstOrDefault();
            lblTopLoaiPhongDat.Text = nhieuNhat.SoLuong > 0
                ? "Loại phòng được đặt nhiều nhất: " + nhieuNhat.Ten + " (" + nhieuNhat.SoLuong + " lượt)"
                : "Loại phòng được đặt nhiều nhất: không có dữ liệu";

            lblTopDichVu.Text = _doanhThuTheoDichVu.Count > 0
                ? "Dịch vụ doanh thu cao nhất: " + _doanhThuTheoDichVu[0].Ten +
                  " (" + _doanhThuTheoDichVu[0].GiaTri.ToString("#,##0") + " VNĐ)"
                : "Dịch vụ doanh thu cao nhất: không có dữ liệu";

            pnlBieuDoTron.Invalidate();
            pnlBarDoanhThu.Invalidate();
            pnlBarSoPhong.Invalidate();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi tải báo cáo: " + ex.Message, "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static string TenLoaiPhong(Ctdp c)
    {
        return c.MaPhNavigation?.MaLphNavigation?.TenLph ?? "Khác";
    }

    // ================== Vẽ biểu đồ bằng GDI+ ==================

    private void pnlBieuDoTron_Paint(object? sender, PaintEventArgs e)
    {
        veBieuDoTron(e.Graphics, pnlBieuDoTron.ClientRectangle);
    }

    private void pnlBarDoanhThu_Paint(object? sender, PaintEventArgs e)
    {
        veBieuDoCot(e.Graphics, pnlBarDoanhThu.ClientRectangle,
            _doanhThuTheoLoai.Select(x => (x.Ten, (decimal)x.GiaTri)).ToList(),
            Color.FromArgb(64, 128, 230), "VNĐ");
    }

    private void pnlBarSoPhong_Paint(object? sender, PaintEventArgs e)
    {
        veBieuDoCot(e.Graphics, pnlBarSoPhong.ClientRectangle,
            _soPhongTheoLoai.Select(x => (x.Ten, (decimal)x.SoLuong)).ToList(),
            Color.FromArgb(64, 128, 230), "lượt");
    }

    private static void veBieuDoCot(Graphics g, Rectangle khung,
        IReadOnlyList<(string Ten, decimal GiaTri)> duLieu, Color mau, string donVi)
    {
        if (khung.Width < 80 || khung.Height < 60)
            return;

        using var font = new Font("Microsoft Sans Serif", 8F);
        using var brush = new SolidBrush(mau);
        using var pen = new Pen(Color.FromArgb(210, 210, 210));

        int trai = 60, phai = 12, tren = 14, duoi = 34;
        Rectangle vung = new(khung.Left + trai, khung.Top + tren,
            khung.Width - trai - phai, khung.Height - tren - duoi);
        if (vung.Width <= 0 || vung.Height <= 0)
            return;

        decimal max = duLieu.Count == 0 ? 1 : Math.Max(1, duLieu.Max(x => x.GiaTri));

        for (int i = 0; i <= 4; i++)
        {
            int y = vung.Bottom - vung.Height * i / 4;
            g.DrawLine(pen, vung.Left, y, vung.Right, y);
            decimal giaTri = max * i / 4;
            g.DrawString(giaTri.ToString("#,##0"), font, Brushes.Gray, 2, y - 7);
        }

        if (duLieu.Count == 0)
        {
            g.DrawString("Không có dữ liệu", font, Brushes.Gray, vung.Left, vung.Top + 20);
            return;
        }

        int doRong = Math.Max(8, Math.Min(60, vung.Width / duLieu.Count * 2 / 3));
        int buoc = vung.Width / duLieu.Count;

        for (int i = 0; i < duLieu.Count; i++)
        {
            decimal tyLe = duLieu[i].GiaTri / max;
            int cao = (int)(vung.Height * tyLe);
            int x = vung.Left + i * buoc + (buoc - doRong) / 2;
            Rectangle cot = new(x, vung.Bottom - cao, doRong, cao);
            g.FillRectangle(brush, cot);

            string ten = duLieu[i].Ten.Length > 10 ? duLieu[i].Ten[..10] : duLieu[i].Ten;
            g.DrawString(ten, font, Brushes.DarkSlateGray, x - 6, vung.Bottom + 6);
            g.DrawString(duLieu[i].GiaTri.ToString("#,##0"), font, Brushes.DarkSlateGray,
                x - 6, vung.Bottom - cao - 14);
        }

        if (duLieu.Count > 0)
            g.DrawString("Đơn vị: " + donVi, font, Brushes.Gray, vung.Left, 2);
    }

    private void veBieuDoTron(Graphics g, Rectangle khung)
    {
        if (khung.Width < 80 || khung.Height < 80)
            return;

        using var font = new Font("Microsoft Sans Serif", 8F);
        if (_doanhThuTheoDichVu.Count == 0)
        {
            g.DrawString("Không có dữ liệu", font, Brushes.Gray, khung.Left + 10, khung.Top + 10);
            return;
        }

        Color[] mau = { Color.FromArgb(64, 128, 230), Color.FromArgb(240, 160, 60),
            Color.FromArgb(210, 80, 80), Color.FromArgb(90, 180, 120), Color.FromArgb(150, 100, 200) };

        int duongKinh = Math.Min(khung.Width / 2 - 110, khung.Height - 30);
        if (duongKinh < 40)
            duongKinh = Math.Min(khung.Width / 2 - 20, khung.Height - 30);

        Rectangle hinh = new(khung.Left + 16, khung.Top + (khung.Height - duongKinh) / 2,
            duongKinh, duongKinh);
        decimal tong = _doanhThuTheoDichVu.Sum(x => x.GiaTri);
        if (tong <= 0)
            return;

        float gocBatDau = 0;
        using (var pen = new Pen(Color.White))
        {
            for (int i = 0; i < _doanhThuTheoDichVu.Count; i++)
            {
                float quet = 360f * (float)(_doanhThuTheoDichVu[i].GiaTri / tong);
                using var brush = new SolidBrush(mau[i % mau.Length]);
                g.FillPie(brush, hinh, gocBatDau, quet);
                g.DrawPie(pen, hinh, gocBatDau, quet);
                gocBatDau += quet;
            }
        }

        int y = khung.Top + 20;
        int xChu = hinh.Right + 16;
        for (int i = 0; i < _doanhThuTheoDichVu.Count; i++)
        {
            using var brush = new SolidBrush(mau[i % mau.Length]);
            g.FillRectangle(brush, xChu, y, 12, 12);
            string ten = _doanhThuTheoDichVu[i].Ten;
            if (ten.Length > 14)
                ten = ten[..14];
            g.DrawString(ten + ": " + _doanhThuTheoDichVu[i].GiaTri.ToString("#,##0"),
                font, Brushes.DarkSlateGray, xChu + 18, y - 2);
            y += 20;
            if (y > khung.Bottom - 20)
                break;
        }
    }
}
