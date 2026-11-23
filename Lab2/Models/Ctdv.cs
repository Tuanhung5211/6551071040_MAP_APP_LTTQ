using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelManagement.Models;

public partial class Ctdv
{
    [StringLength(7)]
    public string MaCtdp { get; set; } = null!;

    [StringLength(5)]
    public string MaDv { get; set; } = null!;

    [Column(TypeName = "money")]
    public decimal DonGia { get; set; }

    public int Sl { get; set; }

    public bool? DaXoa { get; set; }

    [Column(TypeName = "money")]
    public decimal ThanhTien { get; set; }

    public virtual Ctdp MaCtdpNavigation { get; set; } = null!;
    public virtual DichVu MaDvNavigation { get; set; } = null!;
}
