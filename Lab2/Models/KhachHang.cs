using System.ComponentModel.DataAnnotations;

namespace HotelManagement.Models;

public partial class KhachHang
{
    [Key]
    [StringLength(5)]
    public string MaKh { get; set; } = null!;

    [StringLength(50)]
    public string TenKh { get; set; } = null!;

    [StringLength(10)]
    public string? Sdt { get; set; }

    [StringLength(12)]
    public string? CccdPassport { get; set; }

    [StringLength(30)]
    public string QuocTich { get; set; } = null!;

    [StringLength(3)]
    public string GioiTinh { get; set; } = null!;

    public bool? DaXoa { get; set; }

    public virtual ICollection<PhieuThue> PhieuThues { get; set; } = new List<PhieuThue>();
}
