using System.ComponentModel.DataAnnotations;

namespace HotelManagement.Models;

public partial class Phong
{
    [Key]
    [StringLength(5)]
    public string MaPh { get; set; } = null!;

    [StringLength(20)]
    public string Ttph { get; set; } = null!;

    [StringLength(20)]
    public string Ttdd { get; set; } = null!;

    [StringLength(100)]
    public string? GhiChu { get; set; }

    [StringLength(5)]
    public string? MaLph { get; set; }

    public bool? DaXoa { get; set; }

    public virtual LoaiPhong? MaLphNavigation { get; set; }
    public virtual ICollection<Ctdp> Ctdps { get; set; } = new List<Ctdp>();
}
