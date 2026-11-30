using System.Drawing;
using System.Windows.Forms;
using HotelManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelManagement.SoDoPhong
{
    public partial class FormSoDoPhong : Form
    {
        // true trong lúc khởi tạo giá trị mặc định ở Load để các sự kiện không chạy truy vấn nhiều lần
        private bool _dangKhoiTao;

        // Phòng đang được chọn trên sơ đồ / trong lưới
        private string? _maPhongDangChon;

        // Danh sách phòng đang hiển thị, dùng để kiểm tra phòng có thể đặt hay không
        private List<PhongHienThi> _dsPhongHienTai = new();

        public FormSoDoPhong()
        {
            InitializeComponent();
        }

        private void FormSoDoPhong_Load(object sender, EventArgs e)
        {
            _dangKhoiTao = true;

            // Mỗi nhóm lọc mặc định chọn "Tất cả"
            rdbTatCaTrangThaiPhong.Checked = true;
            rdbTatCaLoaiPhong.Checked = true;
            rdbTatCaPhong.Checked = true;

            // Tick mới lọc "phòng còn trống theo ngày", bỏ tick thì xem tất cả
            dtNgayChon.ShowCheckBox = true;
            dtNgayChon.Checked = false;

            toolTip1.SetToolTip(txtSearchMaPhong, "Ví dụ: PH001, P101...");

            // Cấu hình lưới theo quy ước chung
            dataGridViewPhong.ReadOnly = true;
            dataGridViewPhong.AllowUserToAddRows = false;
            dataGridViewPhong.AllowUserToDeleteRows = false;
            dataGridViewPhong.AllowUserToResizeRows = false;
            dataGridViewPhong.MultiSelect = false;
            dataGridViewPhong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewPhong.RowHeadersVisible = false;
            dataGridViewPhong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewPhong.RowTemplate.Height = 40;

            _dangKhoiTao = false;
            TaiLaiDanhSach();
        }

        // ============ 13 radio button: cùng gọi LocTheoRadio ============
        private void rdbTatCaPhong_CheckedChanged(object sender, EventArgs e) => LocTheoRadio(sender);
        private void rdbPhongChuaDon_CheckedChanged(object sender, EventArgs e) => LocTheoRadio(sender);
        private void rdbPhongDaDonDep_CheckedChanged(object sender, EventArgs e) => LocTheoRadio(sender);
        private void rdbTatCaLoaiPhong_CheckedChanged(object sender, EventArgs e) => LocTheoRadio(sender);
        private void rdbPhongVipDoi_CheckedChanged(object sender, EventArgs e) => LocTheoRadio(sender);
        private void rdbPhongVipDon_CheckedChanged(object sender, EventArgs e) => LocTheoRadio(sender);
        private void rdbPhongThuongDoi_CheckedChanged(object sender, EventArgs e) => LocTheoRadio(sender);
        private void rdbPhongThuongDon_CheckedChanged(object sender, EventArgs e) => LocTheoRadio(sender);
        private void rdbTatCaTrangThaiPhong_CheckedChanged(object sender, EventArgs e) => LocTheoRadio(sender);
        private void rdbPhongDangSuaChua_CheckedChanged(object sender, EventArgs e) => LocTheoRadio(sender);
        private void rdbPhongDangThue_CheckedChanged(object sender, EventArgs e) => LocTheoRadio(sender);
        private void rdbPhongDaDat_CheckedChanged(object sender, EventArgs e) => LocTheoRadio(sender);
        private void rdbPhongTrong_CheckedChanged(object sender, EventArgs e) => LocTheoRadio(sender);

        private void txtSearchMaPhong_TextChanged(object sender, EventArgs e)
        {
            if (_dangKhoiTao) return;
            TaiLaiDanhSach();
        }

        private void dtNgayChon_ValueChanged(object sender, EventArgs e)
        {
            // Đổi ngày/giờ hoặc tick/bỏ tick checkbox đều chạy vào đây
            if (_dangKhoiTao) return;
            TaiLaiDanhSach();
        }

        private void dataGridViewPhong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string? maPhong = dataGridViewPhong.Rows[e.RowIndex].Cells["MaPH"].Value?.ToString();
            if (!string.IsNullOrEmpty(maPhong))
                _maPhongDangChon = maPhong;
        }

        private void btnDatPhong_Click(object sender, EventArgs e)
        {
            MoFormDatPhong(MaPhongDangChon());
        }

        private void mnuDatPhong_Click(object sender, EventArgs e)
        {
            MoFormDatPhong(_maPhongDangChon ?? MaPhongDangChon());
        }

        // ================= Các hàm hỗ trợ =================

        // Mỗi lần đổi radio, CheckedChanged chạy 2 lần (bỏ chọn nút cũ + chọn nút mới)
        // nên chỉ xử lý khi nút được chọn.
        private void LocTheoRadio(object sender)
        {
            if (_dangKhoiTao) return;
            if (sender is RadioButton rdb && !rdb.Checked) return;
            TaiLaiDanhSach();
        }

        // Nhóm "Trạng thái phòng" -> cột TTPH (null = tất cả)
        private string? TrangThaiPhongDangChon()
        {
            if (rdbPhongTrong.Checked) return "Bình thường";
            if (rdbPhongDaDat.Checked) return "Đã đặt";
            if (rdbPhongDangThue.Checked) return "Đang thuê";
            if (rdbPhongDangSuaChua.Checked) return "Đang sửa chữa";
            return null;
        }

        // Nhóm "Loại phòng" -> mã loại phòng MaLPH (null = tất cả)
        private string? MaLoaiPhongDangChon()
        {
            if (rdbPhongThuongDon.Checked) return "NOR01";
            if (rdbPhongThuongDoi.Checked) return "NOR02";
            if (rdbPhongVipDon.Checked) return "VIP01";
            if (rdbPhongVipDoi.Checked) return "VIP02";
            return null;
        }

        // Nhóm "Tình trạng dọn dẹp" -> cột TTDD (null = tất cả)
        private string? TinhTrangDonDepDangChon()
        {
            if (rdbPhongDaDonDep.Checked) return "Đã dọn dẹp";
            if (rdbPhongChuaDon.Checked) return "Chưa dọn dẹp";
            return null;
        }

        // Mã phòng của dòng đang chọn trong lưới
        private string? MaPhongDangChon()
        {
            return dataGridViewPhong.CurrentRow?.Cells["MaPH"].Value?.ToString() ?? _maPhongDangChon;
        }

        // Tải lại sơ đồ + lưới theo TẤT CẢ tiêu chí đang chọn
        private void TaiLaiDanhSach()
        {
            try
            {
                string? ttph = TrangThaiPhongDangChon();
                string? maLph = MaLoaiPhongDangChon();
                string? ttdd = TinhTrangDonDepDangChon();
                string maPhong = txtSearchMaPhong.Text.Trim();

                using var db = new HotelManagementContext();

                // DaXoa là bool? nên "!= true" nhận cả NULL lẫn false
                var query = db.Phongs.AsNoTracking().Where(p => p.DaXoa != true);

                if (ttph != null) query = query.Where(p => p.Ttph == ttph);
                if (maLph != null) query = query.Where(p => p.MaLph == maLph);
                if (ttdd != null) query = query.Where(p => p.Ttdd == ttdd);
                if (maPhong.Length > 0) query = query.Where(p => p.MaPh.Contains(maPhong));

                // Tick "chọn ngày" thì chỉ giữ lại phòng còn trống theo ngày đó:
                // phòng phải đang "Bình thường" và không có phiếu đặt nào bao trùm ngày chọn.
                if (dtNgayChon.Checked)
                {
                    DateTime ngayChon = dtNgayChon.Value.Date;
                    query = query.Where(p => p.Ttph == "Bình thường"
                        && !p.Ctdps.Any(c => c.DaXoa != true
                                          && ngayChon >= c.CheckIn.Date
                                          && ngayChon < c.CheckOut.Date));
                }

                var dsPhong = query
                    .OrderBy(p => p.MaPh)
                    .Select(p => new
                    {
                        p.MaPh,
                        TenLph = p.MaLphNavigation != null ? p.MaLphNavigation.TenLph : "",
                        p.Ttph,
                        p.Ttdd,
                        p.GhiChu
                    })
                    .ToList();

                // Thời điểm xem: ngày đang chọn + giờ trên dateTimePicker2 (hoặc hiện tại)
                // dùng để đánh dấu phòng đang có khách lên sơ đồ.
                DateTime thoiDiemXem = dtNgayChon.Checked
                    ? dtNgayChon.Value.Date.Add(dateTimePicker2.Value.TimeOfDay)
                    : DateTime.Now;

                var dangCoKhach = db.Ctdps
                    .AsNoTracking()
                    .Where(c => c.DaXoa != true
                                && c.MaPh != null
                                && c.CheckIn <= thoiDiemXem
                                && c.CheckOut > thoiDiemXem)
                    .Select(c => c.MaPh!)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);

                _dsPhongHienTai = dsPhong.Select(p => new PhongHienThi
                {
                    MaPh = p.MaPh,
                    TenLph = p.TenLph,
                    Ttph = p.Ttph,
                    Ttdd = p.Ttdd,
                    GhiChu = p.GhiChu,
                    CoKhach = dangCoKhach.Contains(p.MaPh)
                }).ToList();

                // Lưới danh sách chi tiết
                dataGridViewPhong.DataSource = _dsPhongHienTai.Select(p => new
                {
                    MaPH = p.MaPh,
                    Tang = p.MaPh.Length > 1 ? p.MaPh.Substring(1, 1) : "",
                    TenLPH = p.TenLph,
                    TTPH = p.Ttph,
                    TTDD = p.Ttdd,
                    GhiChu = p.GhiChu,
                    SuDung = p.CoKhach ? "Đang có khách" : p.Ttph
                }).ToList();

                DatTieuDeCot("MaPH", "Mã phòng");
                DatTieuDeCot("Tang", "Tầng");
                DatTieuDeCot("TenLPH", "Loại phòng");
                DatTieuDeCot("TTPH", "Trạng thái phòng");
                DatTieuDeCot("TTDD", "Tình trạng dọn dẹp");
                DatTieuDeCot("GhiChu", "Ghi chú");
                DatTieuDeCot("SuDung", "Đang sử dụng");

                VeSoDoPhong(_dsPhongHienTai);
                lblSoDoTieuDe.Text = $"SƠ ĐỒ PHÒNG ({_dsPhongHienTai.Count} phòng) - Nhấn vào một phòng để đặt phòng";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách phòng: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DatTieuDeCot(string tenCot, string tieuDe)
        {
            if (dataGridViewPhong.Columns.Contains(tenCot))
                dataGridViewPhong.Columns[tenCot]!.HeaderText = tieuDe;
        }

        // Vẽ các phòng thành button màu theo trạng thái trên panel sơ đồ
        private void VeSoDoPhong(IReadOnlyList<PhongHienThi> dsPhong)
        {
            // Sao chép ra danh sách riêng vì Dispose() sẽ tự gỡ control khỏi Controls
            foreach (Control ct in pnlRooms.Controls.Cast<Control>().ToList())
                ct.Dispose();
            pnlRooms.Controls.Clear();

            foreach (var p in dsPhong)
            {
                Color mau = MauTheoTrangThai(p.Ttph, p.CoKhach);
                string trangThaiHienThi = p.CoKhach ? "Đang có khách" : (p.Ttph ?? "");

                var btn = new Button
                {
                    Text = $"{p.MaPh}{Environment.NewLine}{p.TenLph}{Environment.NewLine}{trangThaiHienThi}",
                    Name = "btnPhong_" + p.MaPh,
                    Tag = p,
                    Size = new Size(180, 82),
                    Margin = new Padding(10),
                    Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold),
                    BackColor = mau,
                    ForeColor = Color.FromArgb(25, 45, 60),
                    FlatStyle = FlatStyle.Flat,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Cursor = Cursors.Hand,
                    UseVisualStyleBackColor = false
                };
                btn.FlatAppearance.BorderColor = MauVien(p.Ttph, p.CoKhach);
                btn.FlatAppearance.BorderSize = 2;
                btn.Click += RoomButton_Click;

                toolTip1.SetToolTip(btn,
                    $"Mã phòng: {p.MaPh}{Environment.NewLine}" +
                    $"Loại phòng: {p.TenLph}{Environment.NewLine}" +
                    $"Trạng thái: {trangThaiHienThi}{Environment.NewLine}" +
                    $"Dọn dẹp: {p.Ttdd}{Environment.NewLine}" +
                    $"Ghi chú: {p.GhiChu ?? ""}");
                pnlRooms.Controls.Add(btn);
            }
        }

        private static Color MauTheoTrangThai(string? ttph, bool coKhach)
        {
            // Màu sáng, thân thiện với GDI+ và dễ phân biệt trên sơ đồ
            if (coKhach || ttph == "Đang thuê") return Color.FromArgb(255, 205, 210); // đỏ nhạt
            return ttph switch
            {
                "Đã đặt" => Color.FromArgb(255, 224, 130),                  // vàng
                "Đang dọn" or "Đang dọn dẹp" => Color.FromArgb(173, 216, 230), // xanh dương nhạt
                "Đang sửa chữa" => Color.FromArgb(211, 211, 211),           // xám
                "Bình thường" => Color.FromArgb(198, 239, 206),             // xanh lá nhạt
                _ => Color.FromArgb(245, 245, 245)
            };
        }

        private static Color MauVien(string? ttph, bool coKhach)
        {
            if (coKhach || ttph == "Đang thuê") return Color.FromArgb(200, 50, 50);
            return ttph switch
            {
                "Đã đặt" => Color.FromArgb(210, 150, 0),
                "Đang dọn" or "Đang dọn dẹp" => Color.FromArgb(60, 140, 180),
                "Đang sửa chữa" => Color.FromArgb(120, 120, 120),
                _ => Color.FromArgb(60, 150, 80)
            };
        }

        private void RoomButton_Click(object? sender, EventArgs e)
        {
            if (sender is not Button btn || btn.Tag is not PhongHienThi p) return;

            _maPhongDangChon = p.MaPh;
            ChonDongTrongLuoi(p.MaPh);

            // Hiện popup menu ngay tại phòng vừa nhấn
            cmsPhong.Show(btn, new Point(btn.Width / 2, btn.Height / 2));
        }

        private void ChonDongTrongLuoi(string maPh)
        {
            foreach (DataGridViewRow row in dataGridViewPhong.Rows)
            {
                if (string.Equals(row.Cells["MaPH"].Value?.ToString(), maPh, StringComparison.OrdinalIgnoreCase))
                {
                    dataGridViewPhong.CurrentCell = row.Cells["MaPH"];
                    row.Selected = true;
                    return;
                }
            }
        }

        // Phòng đặt được khi không có phiếu còn hiệu lực và đang ở trạng thái "Bình thường"
        private bool CoTheDatPhong(string? maPh)
        {
            if (string.IsNullOrEmpty(maPh)) return true;
            var p = _dsPhongHienTai.FirstOrDefault(x =>
                string.Equals(x.MaPh, maPh, StringComparison.OrdinalIgnoreCase));
            if (p == null) return true;
            return !p.CoKhach &&
                   (string.IsNullOrEmpty(p.Ttph) || p.Ttph == "Bình thường");
        }

        private void MoFormDatPhong(string? maPhong)
        {
            // Chỉ cảnh báo, không chặn: phòng có thể trống vào ngày đặt trong tương lai.
            // FormDatPhong sẽ kiểm tra lịch và trạng thái lại theo ngày/giờ thực tế.
            if (!CoTheDatPhong(maPhong) &&
                MessageBox.Show("Phòng này đang có khách hoặc không ở trạng thái trống tại thời điểm hiện tại.\n" +
                                "Bạn có muốn tiếp tục đặt cho ngày khác không?",
                    "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                // Theo comment trong tài liệu lab: thay MessageBox bằng FormDatPhong
                using (var fDatPhong = new HotelManagement.SoDoPhong.FormDatPhong())
                {
                    // Truyền mã phòng đang chọn (nếu form đặt phòng có đọc Tag)
                    fDatPhong.Tag = maPhong;
                    fDatPhong.ShowDialog();
                }
                TaiLaiDanhSach(); // đặt xong thì tải lại trạng thái các phòng
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở form đặt phòng: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Thông tin một phòng dùng để vẽ sơ đồ
        private sealed class PhongHienThi
        {
            public string MaPh { get; set; } = string.Empty;
            public string TenLph { get; set; } = string.Empty;
            public string Ttph { get; set; } = string.Empty;
            public string Ttdd { get; set; } = string.Empty;
            public string? GhiChu { get; set; }
            public bool CoKhach { get; set; }
        }
    }
}
