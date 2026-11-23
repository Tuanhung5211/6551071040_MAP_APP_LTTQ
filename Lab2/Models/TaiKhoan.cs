using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelManagement.Models;

public partial class TaiKhoan
{
    [Key]
    [StringLength(50)]
    public string TenTk { get; set; } = null!;

    [StringLength(1000)]
    public string Password { get; set; } = null!;

    public int CapDoQuyen { get; set; }

    [StringLength(5)]
    public string? MaNv { get; set; }

    public bool? DaXoa { get; set; }

    public virtual NhanVien? MaNvNavigation { get; set; }
}
