using System.ComponentModel.DataAnnotations;

namespace HotelManagement.Models;

public partial class TienNghi
{
    [Key]
    [StringLength(5)]
    public string MaTn { get; set; } = null!;

    [StringLength(50)]
    public string TenTn { get; set; } = null!;

    public bool? DaXoa { get; set; }

    public virtual ICollection<Cttn> Cttns { get; set; } = new List<Cttn>();
}
