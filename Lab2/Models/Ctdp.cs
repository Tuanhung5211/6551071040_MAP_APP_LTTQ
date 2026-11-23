using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelManagement.Models;

public partial class Ctdp
{
    [Key]
    [StringLength(7)]
    public string MaCtdp { get; set; } = null!;

    public int? SoNguoi { get; set; }

    [StringLength(5)]
    public string? MaPt { get; set; }

    [StringLength(5)]
    public string? MaPh { get; set; }

    public DateTime CheckIn { get; set; }

    public DateTime CheckOut { get; set; }

    [StringLength(20)]
    public string? TrangThai { get; set; }

    [Column(TypeName = "money")]
    public decimal? DonGia { get; set; }

    [Column(TypeName = "money")]
    public decimal ThanhTien { get; set; }

    public bool? DaXoa { get; set; }

    public bool? TheoGio { get; set; }

    public virtual PhieuThue? MaPtNavigation { get; set; }
    public virtual Phong? MaPhNavigation { get; set; }
    public virtual ICollection<Ctdv> Ctdvs { get; set; } = new List<Ctdv>();
    public virtual ICollection<HoaDon> HoaDons { get; set; } = new List<HoaDon>();
}
