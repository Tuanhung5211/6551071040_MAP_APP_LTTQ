using System.ComponentModel.DataAnnotations;

namespace HotelManagement.Models;

public partial class PhieuThue
{
    [Key]
    [StringLength(5)]
    public string MaPt { get; set; } = null!;

    public DateTime NgPt { get; set; }

    [StringLength(5)]
    public string? MaKh { get; set; }

    [StringLength(5)]
    public string? MaNv { get; set; }

    public bool? DaXoa { get; set; }

    public virtual KhachHang? MaKhNavigation { get; set; }
    public virtual NhanVien? MaNvNavigation { get; set; }
    public virtual ICollection<Ctdp> Ctdps { get; set; } = new List<Ctdp>();
}
