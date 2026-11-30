using System.Drawing;
using System.Globalization;
using ClosedXML.Excel;
using HotelManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelManagement.NhanVien;

public partial class FormDanhSachNhanVien : Form
{
    private static readonly CultureInfo ViVN = new("vi-VN");

    public FormDanhSachNhanVien()
    {
        InitializeComponent();
    }

    private void FormDanhSachNhanVien_Load(object sender, EventArgs e)
    {
        LoadDanhSachNhanVien();
    }

    private void KhoiTaoBangDuLieu()
    {
        dtgDanhSachNhanVien.AllowUserToAddRows = false;
        dtgDanhSachNhanVien.AllowUserToDeleteRows = false;
        dtgDanhSachNhanVien.AllowUserToResizeRows = false;
        dtgDanhSachNhanVien.ReadOnly = true;
        dtgDanhSachNhanVien.MultiSelect = false;
        dtgDanhSachNhanVien.RowHeadersVisible = false;
        dtgDanhSachNhanVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dtgDanhSachNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dtgDanhSachNhanVien.RowTemplate.Height = 40;

        var iconCol = new DataGridViewImageColumn
        {
            Name = "Icon",
            HeaderText = "",
            ImageLayout = DataGridViewImageCellLayout.Zoom,
            AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
            Width = 40
        };
        dtgDanhSachNhanVien.Columns.Add(iconCol);

        dtgDanhSachNhanVien.Columns.Add("MaNV", "Mã NV");
        dtgDanhSachNhanVien.Columns.Add("TenNV", "Tên nhân viên");
        dtgDanhSachNhanVien.Columns.Add("ChucVu", "Chức vụ");
        dtgDanhSachNhanVien.Columns.Add("Luong", "Lương");
        dtgDanhSachNhanVien.Columns.Add("SDT", "Số điện thoại");
        dtgDanhSachNhanVien.Columns.Add("CCCD", "Số CCCD");
        dtgDanhSachNhanVien.Columns.Add("NgaySinh", "Ngày sinh");
        dtgDanhSachNhanVien.Columns.Add("GioiTinh", "Giới tính");
        dtgDanhSachNhanVien.Columns.Add("DiaChi", "Địa chỉ");
        dtgDanhSachNhanVien.Columns.Add("Email", "Email");

        dtgDanhSachNhanVien.Columns["MaNV"]!.FillWeight = 7;
        dtgDanhSachNhanVien.Columns["TenNV"]!.FillWeight = 14;
        dtgDanhSachNhanVien.Columns["ChucVu"]!.FillWeight = 12;
        dtgDanhSachNhanVien.Columns["Luong"]!.FillWeight = 10;
        dtgDanhSachNhanVien.Columns["SDT"]!.FillWeight = 10;
        dtgDanhSachNhanVien.Columns["CCCD"]!.FillWeight = 12;
        dtgDanhSachNhanVien.Columns["NgaySinh"]!.FillWeight = 10;
        dtgDanhSachNhanVien.Columns["GioiTinh"]!.FillWeight = 8;
        dtgDanhSachNhanVien.Columns["DiaChi"]!.FillWeight = 15;
        dtgDanhSachNhanVien.Columns["Email"]!.FillWeight = 15;
        dtgDanhSachNhanVien.Columns["Luong"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        dtgDanhSachNhanVien.Columns["Luong"]!.DefaultCellStyle.Format = "#,##0' ₫'";
        dtgDanhSachNhanVien.Columns["Luong"]!.DefaultCellStyle.FormatProvider = ViVN;

        var suaCol = new DataGridViewImageColumn
        {
            Name = "Sua",
            HeaderText = "Sửa",
            ImageLayout = DataGridViewImageCellLayout.Zoom,
            AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
            Width = 50
        };
        dtgDanhSachNhanVien.Columns.Add(suaCol);

        var xoaCol = new DataGridViewImageColumn
        {
            Name = "Xoa",
            HeaderText = "Xóa",
            ImageLayout = DataGridViewImageCellLayout.Zoom,
            AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
            Width = 50
        };
        dtgDanhSachNhanVien.Columns.Add(xoaCol);
    }

    private void LoadDanhSachNhanVien(string tuKhoa = "")
    {
        try
        {
            if (dtgDanhSachNhanVien.Columns.Count == 0)
                KhoiTaoBangDuLieu();

            using var db = new HotelManagementContext();

            var query = db.NhanViens
                .AsNoTracking()
                .Where(n => n.DaXoa != true);

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                query = query.Where(n =>
                    n.MaNv.Contains(tuKhoa) ||
                    n.TenNv.Contains(tuKhoa) ||
                    (n.Sdt != null && n.Sdt.Contains(tuKhoa)) ||
                    (n.Cccd != null && n.Cccd.Contains(tuKhoa)) ||
                    (n.Email != null && n.Email.Contains(tuKhoa)));
            }

            var danhSach = query
                .OrderBy(n => n.MaNv)
                .Select(n => new
                {
                    n.MaNv,
                    n.TenNv,
                    n.ChucVu,
                    n.Luong,
                    n.Sdt,
                    n.Cccd,
                    n.NgaySinh,
                    n.GioiTinh,
                    n.DiaChi,
                    n.Email
                })
                .ToList();

            Image iconNhanVien = Properties.Resources.NhanVien;
            Image iconSua = Properties.Resources.edit;
            Image iconXoa = Properties.Resources.delete;

            dtgDanhSachNhanVien.Rows.Clear();
            foreach (var nv in danhSach)
            {
                dtgDanhSachNhanVien.Rows.Add(
                    iconNhanVien,
                    nv.MaNv,
                    nv.TenNv,
                    nv.ChucVu,
                    nv.Luong,
                    nv.Sdt ?? "",
                    nv.Cccd ?? "",
                    nv.NgaySinh.ToDateTime(TimeOnly.MinValue).ToString("dd/MM/yyyy"),
                    nv.GioiTinh,
                    nv.DiaChi,
                    nv.Email ?? "",
                    iconSua,
                    iconXoa);
            }

            dtgDanhSachNhanVien.ClearSelection();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi khi load nhân viên: " + ex.Message, "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void txtTimKiem_TextChanged(object sender, EventArgs e)
    {
        LoadDanhSachNhanVien(txtTimKiem.Text.Trim());
    }

    private void dtgDanhSachNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0)
            return;

        string tenCot = dtgDanhSachNhanVien.Columns[e.ColumnIndex].Name;
        bool laSua = tenCot == "colSua" || tenCot == "Sua";
        bool laXoa = tenCot == "colXoa" || tenCot == "Xoa";
        if (!laSua && !laXoa)
            return;

        string? maNV = dtgDanhSachNhanVien.Rows[e.RowIndex].Cells["MaNV"].Value?.ToString();
        if (string.IsNullOrEmpty(maNV))
            return;

        if (laSua)
        {
            using var f = new FormSuaNhanVien(maNV);
            f.ShowDialog();
            LoadDanhSachNhanVien(txtTimKiem.Text.Trim());
            return;
        }

        if (MessageBox.Show("Bạn có chắc chắn muốn xóa nhân viên này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
        {
            XoaNhanVien(maNV);
        }
    }

    private void XoaNhanVien(string maNV)
    {
        try
        {
            using var db = new HotelManagementContext();

            // Xóa mềm nhân viên và toàn bộ tài khoản liên kết (theo tài liệu lab 2).
            var nhanVien = db.NhanViens
                .Include(n => n.TaiKhoans)
                .FirstOrDefault(n => n.MaNv == maNV && n.DaXoa != true);

            if (nhanVien == null)
            {
                MessageBox.Show("Không tìm thấy nhân viên cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            nhanVien.DaXoa = true;
            foreach (var taiKhoan in nhanVien.TaiKhoans)
            {
                taiKhoan.DaXoa = true;
            }

            if (db.SaveChanges() > 0)
            {
                MessageBox.Show("Xóa nhân viên thành công.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Xóa nhân viên thất bại!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi khi xóa nhân viên: " + ex.Message, "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        LoadDanhSachNhanVien(txtTimKiem.Text.Trim());
    }

    private void btnXuatExcel_Click(object sender, EventArgs e)
    {
        if (dtgDanhSachNhanVien.Rows.Count == 0)
        {
            MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using SaveFileDialog saveDialog = new SaveFileDialog();
        saveDialog.Title = "Xuất danh sách nhân viên";
        saveDialog.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
        saveDialog.FileName = "DanhSachNhanVien_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx";

        if (saveDialog.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            string[] tenCot = { "MaNV", "TenNV", "ChucVu", "Luong", "SDT", "CCCD",
                "NgaySinh", "GioiTinh", "DiaChi", "Email" };

            using (XLWorkbook workbook = new XLWorkbook())
            {
                IXLWorksheet worksheet = workbook.Worksheets.Add("Danh sách nhân viên");

                for (int j = 0; j < tenCot.Length; j++)
                {
                    worksheet.Cell(1, j + 1).Value =
                        dtgDanhSachNhanVien.Columns[tenCot[j]]!.HeaderText;
                }
                worksheet.Range(1, 1, 1, tenCot.Length).Style.Font.Bold = true;

                for (int i = 0; i < dtgDanhSachNhanVien.Rows.Count; i++)
                {
                    for (int j = 0; j < tenCot.Length; j++)
                    {
                        var o = worksheet.Cell(i + 2, j + 1);
                        object? giaTri = dtgDanhSachNhanVien.Rows[i].Cells[tenCot[j]].Value;

                        // Lương được lưu dưới dạng số trong lưới để xuất Excel đúng kiểu số.
                        if (giaTri is decimal tien)
                        {
                            o.Value = tien;
                            o.Style.NumberFormat.Format = "#,##0";
                        }
                        else
                        {
                            o.Value = giaTri?.ToString() ?? "";
                        }
                    }
                }

                worksheet.Columns().AdjustToContents();
                workbook.SaveAs(saveDialog.FileName);
            }

            DialogResult moFile = MessageBox.Show(
                "Xuất dữ liệu thành công!\nBạn có muốn mở file vừa xuất không?",
                "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

            if (moFile == DialogResult.Yes)
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(saveDialog.FileName)
                {
                    UseShellExecute = true
                });
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi khi xuất file Excel: " + ex.Message, "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnThemMoi_Click(object sender, EventArgs e)
    {
        using var f = new FormThemNhanVien();
        f.ShowDialog();
        LoadDanhSachNhanVien(txtTimKiem.Text.Trim());
    }
}
