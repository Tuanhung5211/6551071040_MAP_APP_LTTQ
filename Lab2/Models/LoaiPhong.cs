using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelManagement.Models;

public partial class LoaiPhong
{
    [Key]
    [StringLength(5)]
    public string MaLph { get; set; } = null!;

    [StringLength(20)]
    public string TenLph { get; set; } = null!;

    public int SoGiuong { get; set; }

    public int SoNguoiToiDa { get; set; }

    [Column(TypeName = "money")]
    public decimal GiaNgay { get; set; }

    [Column(TypeName = "money")]
    public decimal GiaGio { get; set; }

    public virtual ICollection<Cttn> Cttns { get; set; } = new List<Cttn>();
    public virtual ICollection<Phong> Phongs { get; set; } = new List<Phong>();
}
