using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using HotelManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelManagement.ChiTietTienNghi
{
    public partial class FormDanhSachChiTietTienNghi : Form
    {
        private const string KhongGioiHan = "Không giới hạn";

        // Cho phép mở form cho một loại phòng cụ thể (từ cột colTienNghi của danh sách loại phòng).
        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public string MaLoaiPhong { get; set; } = string.Empty;

        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public string TenLoaiPhong { get; set; } = string.Empty;

        private readonly Image _iconSua = Properties.Resources.edit;
        private readonly Image _iconXoa = Properties.Resources.delete;

        public FormDanhSachChiTietTienNghi()
        {
            InitializeComponent();
        }

        public FormDanhSachChiTietTienNghi(string maLPH) : this()
        {
            MaLoaiPhong = maLPH ?? string.Empty;
        }

        public FormDanhSachChiTietTienNghi(string maLPH, string tenLoaiPhong) : this(maLPH)
        {
            TenLoaiPhong = tenLoaiPhong ?? string.Empty;
        }

        private void FormDanhSachChiTietTienNghi_Load(object sender, EventArgs e)
        {
            KhoiTaoBangDuLieu();

            if (string.IsNullOrWhiteSpace(MaLoaiPhong))
            {
                lblTenLoaiPhong.Text = "Chọn loại phòng để xem tiện nghi";
                btnCapNhat.Enabled = false;
                lblChonLoaiPhong.Visible = true;
                cboLoaiPhong.Visible = true;
                NapDanhSachLoaiPhong();
                return;
            }

            lblTenLoaiPhong.Text = $"Loại phòng: {TenLoaiPhong} ({MaLoaiPhong})";
            LoadChiTietTienNghi();
        }

        private void NapDanhSachLoaiPhong()
        {
            try
            {
                using var db = new HotelManagementContext();

                var danhSach = db.LoaiPhongs
                    .AsNoTracking()
                    .OrderBy(l => l.TenLph)
                    .Select(l => new
                    {
                        l.MaLph,
                        l.TenLph
                    })
                    .ToList();

                cboLoaiPhong.DataSource = danhSach;
                cboLoaiPhong.DisplayMember = "TenLph";
                cboLoaiPhong.ValueMember = "MaLph";
                cboLoaiPhong.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi load danh sách loại phòng: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboLoaiPhong_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboLoaiPhong.SelectedIndex < 0)
                return;

            MaLoaiPhong = cboLoaiPhong.SelectedValue?.ToString() ?? string.Empty;
            TenLoaiPhong = cboLoaiPhong.Text;
            btnCapNhat.Enabled = !string.IsNullOrWhiteSpace(MaLoaiPhong);
            lblTenLoaiPhong.Text = $"Loại phòng: {TenLoaiPhong} ({MaLoaiPhong})";
            LoadChiTietTienNghi();
        }

        private void KhoiTaoBangDuLieu()
        {
            if (dtgDanhSachTienNghiTheoLoaiPhong.Columns.Count > 0)
                return;

            dtgDanhSachTienNghiTheoLoaiPhong.Columns.Add("MaTN", "Mã tiện nghi");
            dtgDanhSachTienNghiTheoLoaiPhong.Columns["MaTN"]!.Visible = false;
            dtgDanhSachTienNghiTheoLoaiPhong.Columns.Add("TenTN", "Tên tiện nghi");
            dtgDanhSachTienNghiTheoLoaiPhong.Columns.Add("SL", "Số lượng");
            dtgDanhSachTienNghiTheoLoaiPhong.Columns.Add("GhiChu", "Ghi chú");

            dtgDanhSachTienNghiTheoLoaiPhong.Columns["TenTN"]!.FillWeight = 45;
            dtgDanhSachTienNghiTheoLoaiPhong.Columns["SL"]!.FillWeight = 18;
            dtgDanhSachTienNghiTheoLoaiPhong.Columns["GhiChu"]!.FillWeight = 37;
            dtgDanhSachTienNghiTheoLoaiPhong.Columns["SL"]!.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dtgDanhSachTienNghiTheoLoaiPhong.Columns.Add(TaoCotAnh("Sua", "Sửa", _iconSua, 60));
            dtgDanhSachTienNghiTheoLoaiPhong.Columns.Add(TaoCotAnh("Xoa", "Xóa", _iconXoa, 60));
        }

        private static DataGridViewImageColumn TaoCotAnh(string ten, string tieuDe, Image anh, int doRong)
        {
            return new DataGridViewImageColumn
            {
                Name = ten,
                HeaderText = tieuDe,
                Image = anh,
                ImageLayout = DataGridViewImageCellLayout.Zoom,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = doRong,
                Resizable = DataGridViewTriState.False,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
        }

        private void LoadChiTietTienNghi()
        {
            try
            {
                if (dtgDanhSachTienNghiTheoLoaiPhong.Columns.Count == 0)
                    KhoiTaoBangDuLieu();

                if (string.IsNullOrWhiteSpace(MaLoaiPhong))
                    return;

                using var db = new HotelManagementContext();

                var danhSach = db.Cttns
                    .AsNoTracking()
                    .Where(c => c.MaLph == MaLoaiPhong && c.DaXoa != true
                                && c.MaTnNavigation.DaXoa != true)
                    .OrderBy(c => c.MaTn)
                    .Select(c => new
                    {
                        c.MaTn,
                        TenTn = c.MaTnNavigation.TenTn,
                        c.Sl
                    })
                    .ToList();

                dtgDanhSachTienNghiTheoLoaiPhong.Rows.Clear();

                foreach (var item in danhSach)
                {
                    bool voHan = item.Sl < 0;
                    string hienThiSoLuong = voHan ? KhongGioiHan : item.Sl.ToString();
                    string ghiChu = voHan ? "Sử dụng không giới hạn"
                        : item.Sl >= 1 ? "Có thể sử dụng tốt"
                        : "Đang không sử dụng được";

                    int viTri = dtgDanhSachTienNghiTheoLoaiPhong.Rows.Add(
                        item.MaTn, item.TenTn, hienThiSoLuong, ghiChu, _iconSua, _iconXoa);

                    if (item.Sl == 0)
                    {
                        dtgDanhSachTienNghiTheoLoaiPhong.Rows[viTri].Cells["GhiChu"].Style.ForeColor =
                            Color.Red;
                    }
                }

                dtgDanhSachTienNghiTheoLoaiPhong.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi load tiện nghi của loại phòng: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static int DocSoLuongTuDong(DataGridViewRow dong)
        {
            string? giaTri = dong.Cells["SL"].Value?.ToString();
            if (string.IsNullOrWhiteSpace(giaTri))
                return -1;
            if (giaTri.Contains(KhongGioiHan, StringComparison.OrdinalIgnoreCase))
                return -1;
            return int.TryParse(giaTri.Trim(), out int soLuong) ? soLuong : -1;
        }

        private void dtgDanhSachTienNghiTheoLoaiPhong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            string tenCot = dtgDanhSachTienNghiTheoLoaiPhong.Columns[e.ColumnIndex].Name;
            if (tenCot != "Sua" && tenCot != "Xoa")
                return;

            DataGridViewRow dong = dtgDanhSachTienNghiTheoLoaiPhong.Rows[e.RowIndex];
            string maTN = dong.Cells["MaTN"].Value?.ToString() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(maTN))
                return;

            string tenTN = dong.Cells["TenTN"].Value?.ToString() ?? string.Empty;
            int soLuong = DocSoLuongTuDong(dong);

            if (tenCot == "Sua")
            {
                using (var f = new FormSuaChiTietTienNghi(MaLoaiPhong, maTN, tenTN, soLuong))
                {
                    if (f.ShowDialog(this) == DialogResult.OK)
                        LoadChiTietTienNghi();
                }
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa tiện nghi '{tenTN}'?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                using var db = new HotelManagementContext();

                var chiTiet = db.Cttns.FirstOrDefault(c => c.MaLph == MaLoaiPhong
                                                           && c.MaTn == maTN
                                                           && c.DaXoa != true);
                if (chiTiet == null)
                {
                    MessageBox.Show("Không tìm thấy tiện nghi cần xóa!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    chiTiet.DaXoa = true;
                    if (db.SaveChanges() > 0)
                    {
                        MessageBox.Show("Xóa thành công!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Xóa thất bại!", "Lỗi",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa tiện nghi: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            LoadChiTietTienNghi();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(MaLoaiPhong))
            {
                MessageBox.Show("Vui lòng chọn loại phòng!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var f = new FormThemChiTietTienNghi(MaLoaiPhong))
            {
                f.ShowDialog(this);
            }

            LoadChiTietTienNghi();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
