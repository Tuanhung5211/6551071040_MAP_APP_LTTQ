using HotelManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelManagement.Phong
{
    public partial class FormThemPhong : Form
    {
        public FormThemPhong()
        {
            InitializeComponent();

            Text = "Thêm mới phòng";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            AcceptButton = btnThemMoi;
            CancelButton = btnThoat;
        }

        private void FormThemPhong_Load(object sender, EventArgs e)
        {
            txtMaPhong.MaxLength = 5;
            txtGhiChu.MaxLength = 100;

            cbTrangThaiPhong.DropDownStyle = ComboBoxStyle.DropDownList;
            cbTinhTrangDonDep.DropDownStyle = ComboBoxStyle.DropDownList;
            cbLoaiPhong.DropDownStyle = ComboBoxStyle.DropDownList;

            try
            {
                using var db = new HotelManagementContext();

                var dsLoaiPhong = db.LoaiPhongs
                    .AsNoTracking()
                    .OrderBy(l => l.MaLph)
                    .Select(l => new { l.MaLph, l.TenLph })
                    .ToList();

                cbLoaiPhong.Items.Clear();
                cbLoaiPhong.DisplayMember = "TenLph";
                cbLoaiPhong.ValueMember = "MaLph";
                cbLoaiPhong.DataSource = dsLoaiPhong;

                GoiYMaPhongTiepTheo(db);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách loại phòng: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Chọn mặc định theo giá trị trong tài liệu lab, không phụ thuộc thứ tự item
            // trong Designer (Designer hiện có các giá trị cũ "Sạch"/"Bẩn" đứng trước).
            ChonGiaTriMacDinh(cbTrangThaiPhong, "Bình thường");
            ChonGiaTriMacDinh(cbTinhTrangDonDep, "Đã dọn dẹp");

            txtMaPhong.Focus();
            txtMaPhong.SelectAll();
        }

        // Chọn đúng giá trị mặc định theo tên, fallback về item đầu tiên nếu thiếu.
        private static void ChonGiaTriMacDinh(ComboBox combo, string giaTriMacDinh)
        {
            int idx = combo.FindStringExact(giaTriMacDinh);
            combo.SelectedIndex = idx >= 0 ? idx : (combo.Items.Count > 0 ? 0 : -1);
        }

        // Gợi ý mã phòng tiếp theo dạng "PH" + 3 chữ số (PH001, PH002, ...)
        private void GoiYMaPhongTiepTheo(HotelManagementContext db)
        {
            var dsMa = db.Phongs
                .AsNoTracking()
                .Where(p => p.MaPh.StartsWith("PH"))
                .Select(p => p.MaPh)
                .ToList();

            int max = 0;
            foreach (string ma in dsMa)
            {
                if (ma.Length == 5 && int.TryParse(ma.Substring(2), out int so) && so > max)
                    max = so;
            }
            txtMaPhong.Text = $"PH{max + 1:000}";
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            string maPH = txtMaPhong.Text.Trim().ToUpper();
            string trangThai = cbTrangThaiPhong.Text;
            string donDep = cbTinhTrangDonDep.Text;
            string? maLPH = cbLoaiPhong.SelectedValue?.ToString();
            string ghiChu = txtGhiChu.Text.Trim();

            if (maPH.Length == 0)
            {
                MessageBox.Show("Vui lòng nhập mã phòng.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaPhong.Focus();
                return;
            }

            if (string.IsNullOrEmpty(maLPH))
            {
                MessageBox.Show("Vui lòng chọn loại phòng.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbLoaiPhong.Focus();
                return;
            }

            if (trangThai.Length == 0 || donDep.Length == 0)
            {
                MessageBox.Show("Vui lòng chọn trạng thái phòng và tình trạng dọn dẹp.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var db = new HotelManagementContext();

                var tonTai = db.Phongs.FirstOrDefault(p => p.MaPh == maPH);
                if (tonTai != null)
                {
                    if (tonTai.DaXoa != true)
                    {
                        MessageBox.Show("Mã phòng đã tồn tại. Vui lòng nhập mã khác.", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtMaPhong.Focus();
                        return;
                    }

                    var traLoi = MessageBox.Show(
                        $"Mã phòng {maPH} từng bị xóa trước đây.\nBạn có muốn khôi phục phòng này với thông tin vừa nhập không?",
                        "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (traLoi != DialogResult.Yes) return;

                    tonTai.Ttph = trangThai;
                    tonTai.Ttdd = donDep;
                    tonTai.GhiChu = ghiChu.Length == 0 ? null : ghiChu;
                    tonTai.MaLph = maLPH;
                    tonTai.DaXoa = false;
                }
                else
                {
                    db.Phongs.Add(new Models.Phong
                    {
                        MaPh = maPH,
                        Ttph = trangThai,
                        Ttdd = donDep,
                        GhiChu = ghiChu.Length == 0 ? null : ghiChu,
                        MaLph = maLPH,
                        DaXoa = false
                    });
                }

                int result = db.SaveChanges();
                if (result > 0)
                {
                    MessageBox.Show("Thêm phòng thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show("Không thể thêm phòng.", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (DbUpdateException ex)
            {
                MessageBox.Show("Lỗi khi thêm phòng: " + (ex.InnerException?.Message ?? ex.Message),
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm phòng: " + ex.Message, "Lỗi",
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
