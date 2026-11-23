using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelManagement.Models;

public partial class DichVu
{
    [Key]
    [StringLength(5)]
    public string MaDv { get; set; } = null!;

    [StringLength(20)]
    public string TenDv { get; set; } = null!;

    [Column(TypeName = "money")]
    public decimal DonGia { get; set; }

    public int SlconLai { get; set; } = -1;

    [StringLength(20)]
    public string LoaiDv { get; set; } = null!;

    public bool? DaXoa { get; set; }

    public virtual ICollection<Ctdv> Ctdvs { get; set; } = new List<Ctdv>();
}
