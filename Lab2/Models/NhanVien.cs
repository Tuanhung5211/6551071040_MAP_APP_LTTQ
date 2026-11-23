using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelManagement.Models;

public partial class NhanVien
{
    [Key]
    [StringLength(5)]
    public string MaNv { get; set; } = null!;

    [StringLength(50)]
    public string TenNv { get; set; } = null!;

    [StringLength(50)]
    public string ChucVu { get; set; } = null!;

    [Column(TypeName = "money")]
    public decimal Luong { get; set; }

    [StringLength(10)]
    public string? Sdt { get; set; }

    [StringLength(12)]
    public string? Cccd { get; set; }

    public DateOnly NgaySinh { get; set; }

    [StringLength(3)]
    public string GioiTinh { get; set; } = null!;

    [StringLength(100)]
    public string DiaChi { get; set; } = null!;

    [StringLength(100)]
    public string? Email { get; set; }

    public bool? DaXoa { get; set; }

    public virtual ICollection<TaiKhoan> TaiKhoans { get; set; } = new List<TaiKhoan>();
    public virtual ICollection<PhieuThue> PhieuThues { get; set; } = new List<PhieuThue>();
    public virtual ICollection<HoaDon> HoaDons { get; set; } = new List<HoaDon>();
}
