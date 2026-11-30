/* Thêm 1 tài khoản dùng để demo
   Chạy: sqlcmd -S "(localdb)\MSSQLLocalDB" -E -f 65001 -i "C:\Code_Projects\VS\BTL_LTTQ\Lab2\SQL\AddDemoAccount.sql" */
USE HotelManagement;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.NhanVien WHERE MaNV = N'NV004')
BEGIN
    INSERT INTO dbo.NhanVien
        (MaNV, TenNV, ChucVu, Luong, SDT, CCCD, NgaySinh, GioiTinh, DiaChi, Email, DaXoa)
    VALUES
        (N'NV004', N'Nhân Viên Demo', N'Lễ tân', 7000000,
         N'0900000004', N'001200000004', '1998-03-12', N'Nữ',
         N'TP. Hồ Chí Minh', N'demo@hotel.com', 0);
END
GO

IF EXISTS (SELECT 1 FROM dbo.TaiKhoan WHERE TenTK = N'demo')
BEGIN
    UPDATE dbo.TaiKhoan
       SET Password = N'123456', CapDoQuyen = 1, MaNV = N'NV004', DaXoa = 0
     WHERE TenTK = N'demo';
END
ELSE
BEGIN
    INSERT INTO dbo.TaiKhoan (TenTK, Password, CapDoQuyen, MaNV, DaXoa)
    VALUES (N'demo', N'123456', 1, N'NV004', 0);
END
GO

SELECT TenTK, Password, CapDoQuyen, MaNV FROM dbo.TaiKhoan ORDER BY TenTK;
GO
