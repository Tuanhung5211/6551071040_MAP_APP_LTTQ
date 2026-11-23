using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelManagement.Models;

public partial class HoaDon
{
    [Key]
    [StringLength(5)]
    public string MaHd { get; set; } = null!;

    public DateTime? NgHd { get; set; }

    [Column(TypeName = "money")]
    public decimal TriGia { get; set; }

    [StringLength(5)]
    public string? MaNv { get; set; }

    [StringLength(20)]
    public string TrangThai { get; set; } = null!;

    [StringLength(7)]
    public string? MaCtdp { get; set; }

    public bool? DaXoa { get; set; }

    public virtual NhanVien? MaNvNavigation { get; set; }
    public virtual Ctdp? MaCtdpNavigation { get; set; }
}
