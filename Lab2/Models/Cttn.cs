using System.ComponentModel.DataAnnotations;

namespace HotelManagement.Models;

public partial class Cttn
{
    [StringLength(5)]
    public string MaLph { get; set; } = null!;

    [StringLength(5)]
    public string MaTn { get; set; } = null!;

    public int Sl { get; set; } = -1;

    public bool? DaXoa { get; set; }

    public virtual LoaiPhong MaLphNavigation { get; set; } = null!;
    public virtual TienNghi MaTnNavigation { get; set; } = null!;
}
