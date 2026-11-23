using Microsoft.EntityFrameworkCore;

namespace HotelManagement.Models;

// File partial riêng: giữ cấu hình kết nối không bị ghi đè khi scaffold lại CSDL.
public partial class HotelManagementContext
{
    // Đổi tên server cho đúng máy: "." | "localhost" | ".\SQLEXPRESS" | "(localdb)\MSSQLLocalDB"
    private const string ConnectionString =
        @"Server=(localdb)\MSSQLLocalDB;Database=HotelManagement;Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=5;";

    // Constructor không tham số để dùng: new HotelManagementContext()
    public HotelManagementContext()
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(ConnectionString);
        }
    }
}
