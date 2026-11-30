/* ============================================================
   DỮ LIỆU MẪU ĐỂ TEST LAB 3 (Phiếu thuê / Dịch vụ / Hóa đơn / Tài khoản / Dashboard)
   - Chạy được nhiều lần (IF NOT EXISTS), không xóa dữ liệu cũ.
   - Dùng chung CSDL với lab 1 & lab 2.
   Chạy:
     sqlcmd -S "(localdb)\MSSQLLocalDB" -E -f 65001 -i "C:\Code_Projects\VS\BTL_LTTQ\Lab2\SQL\SeedLab3.sql"
   ============================================================ */
USE HotelManagement;
GO

/* ---------- 1. Khách hàng bổ sung ---------- */
IF NOT EXISTS (SELECT 1 FROM dbo.KhachHang WHERE MaKH = N'KH004')
    INSERT dbo.KhachHang (MaKH, TenKH, SDT, CccdPassport, QuocTich, GioiTinh, DaXoa)
    VALUES (N'KH004', N'Nguyễn Thị D', N'0912345680', N'001100000004', N'Việt Nam', N'Nữ', 0);
IF NOT EXISTS (SELECT 1 FROM dbo.KhachHang WHERE MaKH = N'KH005')
    INSERT dbo.KhachHang (MaKH, TenKH, SDT, CccdPassport, QuocTich, GioiTinh, DaXoa)
    VALUES (N'KH005', N'Trần Văn E', N'0912345681', N'001100000005', N'Việt Nam', N'Nam', 0);
GO

/* ---------- 2. Dịch vụ có tồn kho giới hạn (để test trừ tồn kho) ---------- */
IF NOT EXISTS (SELECT 1 FROM dbo.DichVu WHERE MaDV = N'DV005')
    INSERT dbo.DichVu (MaDV, TenDV, DonGia, SLConLai, LoaiDV, DaXoa)
    VALUES (N'DV005', N'Minibar', 120000, 10, N'Đồ ăn', 0);
GO

/* ---------- 3. Phiếu thuê (NgPT trải trong tháng 11/2026 để lọc dashboard) ---------- */
IF NOT EXISTS (SELECT 1 FROM dbo.PhieuThue WHERE MaPT = N'PT003')
    INSERT dbo.PhieuThue (MaPT, NgPT, MaKH, MaNV, DaXoa) VALUES (N'PT003', '2026-11-05 09:20:00', N'KH004', N'NV002', 0);
IF NOT EXISTS (SELECT 1 FROM dbo.PhieuThue WHERE MaPT = N'PT004')
    INSERT dbo.PhieuThue (MaPT, NgPT, MaKH, MaNV, DaXoa) VALUES (N'PT004', '2026-11-10 08:45:00', N'KH005', N'NV003', 0);
IF NOT EXISTS (SELECT 1 FROM dbo.PhieuThue WHERE MaPT = N'PT005')
    INSERT dbo.PhieuThue (MaPT, NgPT, MaKH, MaNV, DaXoa) VALUES (N'PT005', '2026-11-18 13:10:00', N'KH003', N'NV002', 0);
IF NOT EXISTS (SELECT 1 FROM dbo.PhieuThue WHERE MaPT = N'PT006')
    INSERT dbo.PhieuThue (MaPT, NgPT, MaKH, MaNV, DaXoa) VALUES (N'PT006', '2026-11-28 10:05:00', N'KH004', N'NV002', 0);
GO

/* ---------- 4. Chi tiết phiếu thuê (CTDP) ----------
   ThanhTien = DonGia * số đêm. Trạng thái đa dạng để test sửa/hủy/thanh toán. */
IF NOT EXISTS (SELECT 1 FROM dbo.CTDP WHERE MaCTDP = N'CTDP003')
    INSERT dbo.CTDP (MaCTDP, SoNguoi, MaPT, MaPH, CheckIn, CheckOut, TrangThai, DonGia, ThanhTien, DaXoa, TheoGio)
    VALUES (N'CTDP003', 2, N'PT003', N'PH003', '2026-11-05 14:00:00', '2026-11-07 12:00:00', N'Đã thanh toán', 1200000, 2400000, 0, 0);
IF NOT EXISTS (SELECT 1 FROM dbo.CTDP WHERE MaCTDP = N'CTDP004')
    INSERT dbo.CTDP (MaCTDP, SoNguoi, MaPT, MaPH, CheckIn, CheckOut, TrangThai, DonGia, ThanhTien, DaXoa, TheoGio)
    VALUES (N'CTDP004', 3, N'PT004', N'PH007', '2026-11-10 14:00:00', '2026-11-12 12:00:00', N'Đã thanh toán', 3000000, 6000000, 0, 0);
IF NOT EXISTS (SELECT 1 FROM dbo.CTDP WHERE MaCTDP = N'CTDP005')
    INSERT dbo.CTDP (MaCTDP, SoNguoi, MaPT, MaPH, CheckIn, CheckOut, TrangThai, DonGia, ThanhTien, DaXoa, TheoGio)
    VALUES (N'CTDP005', 2, N'PT004', N'PH008', '2026-11-10 14:00:00', '2026-11-11 12:00:00', N'Đã thanh toán', 3000000, 3000000, 0, 0);
IF NOT EXISTS (SELECT 1 FROM dbo.CTDP WHERE MaCTDP = N'CTDP006')
    INSERT dbo.CTDP (MaCTDP, SoNguoi, MaPT, MaPH, CheckIn, CheckOut, TrangThai, DonGia, ThanhTien, DaXoa, TheoGio)
    VALUES (N'CTDP006', 1, N'PT005', N'PH001', '2026-11-18 14:00:00', '2026-11-20 12:00:00', N'Đang thuê', 800000, 1600000, 0, 0);
IF NOT EXISTS (SELECT 1 FROM dbo.CTDP WHERE MaCTDP = N'CTDP007')
    INSERT dbo.CTDP (MaCTDP, SoNguoi, MaPT, MaPH, CheckIn, CheckOut, TrangThai, DonGia, ThanhTien, DaXoa, TheoGio)
    VALUES (N'CTDP007', 3, N'PT005', N'PH003', '2026-11-18 14:00:00', '2026-11-19 12:00:00', N'Đang thuê', 1200000, 1200000, 0, 0);
IF NOT EXISTS (SELECT 1 FROM dbo.CTDP WHERE MaCTDP = N'CTDP008')
    INSERT dbo.CTDP (MaCTDP, SoNguoi, MaPT, MaPH, CheckIn, CheckOut, TrangThai, DonGia, ThanhTien, DaXoa, TheoGio)
    VALUES (N'CTDP008', 2, N'PT006', N'PH015', '2026-11-28 14:00:00', '2026-11-30 12:00:00', N'Đã đặt', 2000000, 4000000, 0, 0);
IF NOT EXISTS (SELECT 1 FROM dbo.CTDP WHERE MaCTDP = N'CTDP009')
    INSERT dbo.CTDP (MaCTDP, SoNguoi, MaPT, MaPH, CheckIn, CheckOut, TrangThai, DonGia, ThanhTien, DaXoa, TheoGio)
    VALUES (N'CTDP009', 4, N'PT006', N'PH010', '2026-11-28 14:00:00', '2026-11-29 12:00:00', N'Đã đặt', 1200000, 1200000, 0, 0);
GO

/* ---------- 5. Dịch vụ đã dùng (CTDV) ---------- */
IF NOT EXISTS (SELECT 1 FROM dbo.CTDV WHERE MaCTDP = N'CTDP003' AND MaDV = N'DV001')
    INSERT dbo.CTDV (MaCTDP, MaDV, DonGia, SL, DaXoa, ThanhTien) VALUES (N'CTDP003', N'DV001', 50000, 2, 0, 100000);
IF NOT EXISTS (SELECT 1 FROM dbo.CTDV WHERE MaCTDP = N'CTDP003' AND MaDV = N'DV002')
    INSERT dbo.CTDV (MaCTDP, MaDV, DonGia, SL, DaXoa, ThanhTien) VALUES (N'CTDP003', N'DV002', 80000, 3, 0, 240000);
IF NOT EXISTS (SELECT 1 FROM dbo.CTDV WHERE MaCTDP = N'CTDP004' AND MaDV = N'DV004')
    INSERT dbo.CTDV (MaCTDP, MaDV, DonGia, SL, DaXoa, ThanhTien) VALUES (N'CTDP004', N'DV004', 300000, 1, 0, 300000);
IF NOT EXISTS (SELECT 1 FROM dbo.CTDV WHERE MaCTDP = N'CTDP004' AND MaDV = N'DV005')
    INSERT dbo.CTDV (MaCTDP, MaDV, DonGia, SL, DaXoa, ThanhTien) VALUES (N'CTDP004', N'DV005', 120000, 4, 0, 480000);
IF NOT EXISTS (SELECT 1 FROM dbo.CTDV WHERE MaCTDP = N'CTDP005' AND MaDV = N'DV003')
    INSERT dbo.CTDV (MaCTDP, MaDV, DonGia, SL, DaXoa, ThanhTien) VALUES (N'CTDP005', N'DV003', 200000, 1, 0, 200000);
IF NOT EXISTS (SELECT 1 FROM dbo.CTDV WHERE MaCTDP = N'CTDP006' AND MaDV = N'DV002')
    INSERT dbo.CTDV (MaCTDP, MaDV, DonGia, SL, DaXoa, ThanhTien) VALUES (N'CTDP006', N'DV002', 80000, 2, 0, 160000);
IF NOT EXISTS (SELECT 1 FROM dbo.CTDV WHERE MaCTDP = N'CTDP006' AND MaDV = N'DV005')
    INSERT dbo.CTDV (MaCTDP, MaDV, DonGia, SL, DaXoa, ThanhTien) VALUES (N'CTDP006', N'DV005', 120000, 2, 0, 240000);
IF NOT EXISTS (SELECT 1 FROM dbo.CTDV WHERE MaCTDP = N'CTDP007' AND MaDV = N'DV001')
    INSERT dbo.CTDV (MaCTDP, MaDV, DonGia, SL, DaXoa, ThanhTien) VALUES (N'CTDP007', N'DV001', 50000, 1, 0, 50000);
IF NOT EXISTS (SELECT 1 FROM dbo.CTDV WHERE MaCTDP = N'CTDP008' AND MaDV = N'DV004')
    INSERT dbo.CTDV (MaCTDP, MaDV, DonGia, SL, DaXoa, ThanhTien) VALUES (N'CTDP008', N'DV004', 300000, 1, 0, 300000);
GO

/* ---------- 6. Hóa đơn ----------
   TriGia = ThanhTien phòng + tổng CTDV. Các trạng thái khác nhau để test. */
IF NOT EXISTS (SELECT 1 FROM dbo.HoaDon WHERE MaHD = N'HD003')
    INSERT dbo.HoaDon (MaHD, NgHD, TriGia, MaNV, TrangThai, MaCTDP, DaXoa)
    VALUES (N'HD003', '2026-11-07 11:00:00', 2740000, N'NV003', N'Đã thanh toán', N'CTDP003', 0);
IF NOT EXISTS (SELECT 1 FROM dbo.HoaDon WHERE MaHD = N'HD004')
    INSERT dbo.HoaDon (MaHD, NgHD, TriGia, MaNV, TrangThai, MaCTDP, DaXoa)
    VALUES (N'HD004', '2026-11-12 09:30:00', 6780000, N'NV003', N'Đã thanh toán', N'CTDP004', 0);
IF NOT EXISTS (SELECT 1 FROM dbo.HoaDon WHERE MaHD = N'HD005')
    INSERT dbo.HoaDon (MaHD, NgHD, TriGia, MaNV, TrangThai, MaCTDP, DaXoa)
    VALUES (N'HD005', '2026-11-11 15:45:00', 3200000, N'NV003', N'Chờ KH xác nhận', N'CTDP005', 0);
IF NOT EXISTS (SELECT 1 FROM dbo.HoaDon WHERE MaHD = N'HD006')
    INSERT dbo.HoaDon (MaHD, NgHD, TriGia, MaNV, TrangThai, MaCTDP, DaXoa)
    VALUES (N'HD006', '2026-11-20 10:15:00', 2000000, N'NV002', N'Chưa thanh toán', N'CTDP006', 0);
IF NOT EXISTS (SELECT 1 FROM dbo.HoaDon WHERE MaHD = N'HD007')
    INSERT dbo.HoaDon (MaHD, NgHD, TriGia, MaNV, TrangThai, MaCTDP, DaXoa)
    VALUES (N'HD007', '2026-11-19 12:20:00', 1250000, N'NV002', N'Đã thanh toán', N'CTDP007', 0);
GO

/* ---------- 7. Tài khoản bổ sung (1 hoạt động + 1 đã xóa để test khôi phục) ---------- */
IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoan WHERE TenTK = N'thungan')
    INSERT dbo.TaiKhoan (TenTK, Password, CapDoQuyen, MaNV, DaXoa)
    VALUES (N'thungan', N'123456', 1, N'NV003', 0);
IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoan WHERE TenTK = N'oldaccount')
    INSERT dbo.TaiKhoan (TenTK, Password, CapDoQuyen, MaNV, DaXoa)
    VALUES (N'oldaccount', N'123456', 1, N'NV002', 1);
GO

/* ---------- Kiểm tra ---------- */
SELECT 'PhieuThue' AS Bang, COUNT(*) AS So FROM dbo.PhieuThue WHERE DaXoa != 1
UNION ALL SELECT 'CTDP', COUNT(*) FROM dbo.CTDP WHERE DaXoa != 1
UNION ALL SELECT 'CTDV', COUNT(*) FROM dbo.CTDV WHERE DaXoa != 1
UNION ALL SELECT 'HoaDon', COUNT(*) FROM dbo.HoaDon WHERE DaXoa != 1
UNION ALL SELECT 'TaiKhoan', COUNT(*) FROM dbo.TaiKhoan WHERE DaXoa != 1;
GO

SELECT h.MaHD, h.NgHD, h.TriGia, h.TrangThai, h.MaCTDP, nv.TenNV
FROM dbo.HoaDon h LEFT JOIN dbo.NhanVien nv ON nv.MaNV = h.MaNV
WHERE h.DaXoa != 1 ORDER BY h.MaHD;
GO
