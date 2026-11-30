/* ============================================================
   Chuẩn hóa dữ liệu phòng theo đúng mã/trạng thái mà PDF dùng:
   - Loại phòng: NOR01, NOR02, VIP01, VIP02
   - Tình trạng dọn dẹp: "Đã dọn dẹp" / "Chưa dọn dẹp"
   - Mỗi loại phòng / trạng thái / tình trạng dọn dẹp có ít nhất 2 phòng
   Chạy: sqlcmd -S "(localdb)\MSSQLLocalDB" -E -f 65001 -i "...\SQL\ReseedRooms.sql"
   ============================================================ */
USE HotelManagement;
GO

-- CTTN tham chiếu loại phòng cũ -> xóa để tạo lại theo mã mới
DELETE FROM dbo.CTTN;
GO

/* ---------- 4 loại phòng đúng mã PDF ---------- */
IF EXISTS (SELECT 1 FROM dbo.LoaiPhong WHERE MaLPH = N'NOR01')
    UPDATE dbo.LoaiPhong SET TenLPH = N'Phòng thường đơn', SoGiuong = 1, SoNguoiToiDa = 2, GiaNgay = 800000, GiaGio = 150000 WHERE MaLPH = N'NOR01';
ELSE
    INSERT dbo.LoaiPhong (MaLPH, TenLPH, SoGiuong, SoNguoiToiDa, GiaNgay, GiaGio) VALUES (N'NOR01', N'Phòng thường đơn', 1, 2, 800000, 150000);

IF EXISTS (SELECT 1 FROM dbo.LoaiPhong WHERE MaLPH = N'NOR02')
    UPDATE dbo.LoaiPhong SET TenLPH = N'Phòng thường đôi', SoGiuong = 2, SoNguoiToiDa = 4, GiaNgay = 1200000, GiaGio = 200000 WHERE MaLPH = N'NOR02';
ELSE
    INSERT dbo.LoaiPhong (MaLPH, TenLPH, SoGiuong, SoNguoiToiDa, GiaNgay, GiaGio) VALUES (N'NOR02', N'Phòng thường đôi', 2, 4, 1200000, 200000);

IF EXISTS (SELECT 1 FROM dbo.LoaiPhong WHERE MaLPH = N'VIP01')
    UPDATE dbo.LoaiPhong SET TenLPH = N'Phòng VIP đơn', SoGiuong = 1, SoNguoiToiDa = 2, GiaNgay = 2000000, GiaGio = 350000 WHERE MaLPH = N'VIP01';
ELSE
    INSERT dbo.LoaiPhong (MaLPH, TenLPH, SoGiuong, SoNguoiToiDa, GiaNgay, GiaGio) VALUES (N'VIP01', N'Phòng VIP đơn', 1, 2, 2000000, 350000);

IF EXISTS (SELECT 1 FROM dbo.LoaiPhong WHERE MaLPH = N'VIP02')
    UPDATE dbo.LoaiPhong SET TenLPH = N'Phòng VIP đôi', SoGiuong = 2, SoNguoiToiDa = 4, GiaNgay = 3000000, GiaGio = 500000 WHERE MaLPH = N'VIP02';
ELSE
    INSERT dbo.LoaiPhong (MaLPH, TenLPH, SoGiuong, SoNguoiToiDa, GiaNgay, GiaGio) VALUES (N'VIP02', N'Phòng VIP đôi', 2, 4, 3000000, 500000);
GO

/* ---------- Cập nhật 5 phòng cũ sang mã loại mới ---------- */
UPDATE dbo.Phong SET MaLPH = N'NOR01', TTPH = N'Bình thường', TTDD = N'Đã dọn dẹp', GhiChu = N'View biển' WHERE MaPH = N'PH001';
UPDATE dbo.Phong SET MaLPH = N'NOR01', TTPH = N'Đã đặt',     TTDD = N'Chưa dọn dẹp', GhiChu = NULL           WHERE MaPH = N'PH002';
UPDATE dbo.Phong SET MaLPH = N'NOR02', TTPH = N'Bình thường', TTDD = N'Đã dọn dẹp', GhiChu = N'Ban công'     WHERE MaPH = N'PH003';
UPDATE dbo.Phong SET MaLPH = N'NOR02', TTPH = N'Đang thuê',   TTDD = N'Chưa dọn dẹp', GhiChu = N'Đang dọn'     WHERE MaPH = N'PH004';
UPDATE dbo.Phong SET MaLPH = N'VIP01', TTPH = N'Bình thường', TTDD = N'Đã dọn dẹp', GhiChu = N'Phòng VIP'     WHERE MaPH = N'PH005';
GO

/* ---------- Thêm phòng: mỗi loại 4 phòng, mỗi trạng thái/tình trạng >= 2 ---------- */
IF NOT EXISTS (SELECT 1 FROM dbo.Phong WHERE MaPH = N'PH006') INSERT dbo.Phong (MaPH,TTPH,TTDD,GhiChu,MaLPH,DaXoa) VALUES (N'PH006', N'Đang sửa chữa', N'Chưa dọn dẹp', NULL, N'VIP01', 0);
IF NOT EXISTS (SELECT 1 FROM dbo.Phong WHERE MaPH = N'PH007') INSERT dbo.Phong (MaPH,TTPH,TTDD,GhiChu,MaLPH,DaXoa) VALUES (N'PH007', N'Bình thường',   N'Đã dọn dẹp',   NULL, N'VIP02', 0);
IF NOT EXISTS (SELECT 1 FROM dbo.Phong WHERE MaPH = N'PH008') INSERT dbo.Phong (MaPH,TTPH,TTDD,GhiChu,MaLPH,DaXoa) VALUES (N'PH008', N'Bình thường',   N'Chưa dọn dẹp', NULL, N'VIP02', 0);
IF NOT EXISTS (SELECT 1 FROM dbo.Phong WHERE MaPH = N'PH009') INSERT dbo.Phong (MaPH,TTPH,TTDD,GhiChu,MaLPH,DaXoa) VALUES (N'PH009', N'Đang thuê',     N'Đã dọn dẹp',   NULL, N'NOR01', 0);
IF NOT EXISTS (SELECT 1 FROM dbo.Phong WHERE MaPH = N'PH010') INSERT dbo.Phong (MaPH,TTPH,TTDD,GhiChu,MaLPH,DaXoa) VALUES (N'PH010', N'Đã đặt',        N'Đã dọn dẹp',   NULL, N'NOR02', 0);
IF NOT EXISTS (SELECT 1 FROM dbo.Phong WHERE MaPH = N'PH011') INSERT dbo.Phong (MaPH,TTPH,TTDD,GhiChu,MaLPH,DaXoa) VALUES (N'PH011', N'Đã đặt',        N'Chưa dọn dẹp', NULL, N'VIP01', 0);
IF NOT EXISTS (SELECT 1 FROM dbo.Phong WHERE MaPH = N'PH012') INSERT dbo.Phong (MaPH,TTPH,TTDD,GhiChu,MaLPH,DaXoa) VALUES (N'PH012', N'Đang thuê',     N'Đã dọn dẹp',   NULL, N'VIP02', 0);
IF NOT EXISTS (SELECT 1 FROM dbo.Phong WHERE MaPH = N'PH013') INSERT dbo.Phong (MaPH,TTPH,TTDD,GhiChu,MaLPH,DaXoa) VALUES (N'PH013', N'Đang sửa chữa', N'Chưa dọn dẹp', NULL, N'NOR01', 0);
IF NOT EXISTS (SELECT 1 FROM dbo.Phong WHERE MaPH = N'PH014') INSERT dbo.Phong (MaPH,TTPH,TTDD,GhiChu,MaLPH,DaXoa) VALUES (N'PH014', N'Bình thường',   N'Chưa dọn dẹp', NULL, N'NOR02', 0);
IF NOT EXISTS (SELECT 1 FROM dbo.Phong WHERE MaPH = N'PH015') INSERT dbo.Phong (MaPH,TTPH,TTDD,GhiChu,MaLPH,DaXoa) VALUES (N'PH015', N'Bình thường',   N'Đã dọn dẹp',   NULL, N'VIP01', 0);
IF NOT EXISTS (SELECT 1 FROM dbo.Phong WHERE MaPH = N'PH016') INSERT dbo.Phong (MaPH,TTPH,TTDD,GhiChu,MaLPH,DaXoa) VALUES (N'PH016', N'Đang sửa chữa', N'Chưa dọn dẹp', NULL, N'VIP02', 0);
GO

/* ---------- Tiện nghi cho 4 loại phòng ---------- */
INSERT dbo.CTTN (MaLPH, MaTN, SL, DaXoa)
SELECT l.MaLPH, t.MaTN, CASE WHEN l.MaLPH IN (N'NOR02', N'VIP01', N'VIP02') THEN 1 ELSE -1 END, 0
FROM dbo.LoaiPhong l CROSS JOIN dbo.TienNghi t
WHERE l.MaLPH IN (N'NOR01', N'NOR02', N'VIP01', N'VIP02');
GO

-- Xóa 3 loại phòng cũ nếu không còn phòng nào dùng
DELETE FROM dbo.LoaiPhong WHERE MaLPH IN (N'LP001', N'LP002', N'LP003')
  AND NOT EXISTS (SELECT 1 FROM dbo.Phong p WHERE p.MaLPH = dbo.LoaiPhong.MaLPH);
GO

/* ---------- Kiểm tra ---------- */
SELECT MaLPH, TenLPH FROM dbo.LoaiPhong ORDER BY MaLPH;
SELECT 'LoaiPhong' AS Nhom, MaLPH AS GiaTri, COUNT(*) AS SoPhong FROM dbo.Phong WHERE DaXoa != 1 GROUP BY MaLPH
UNION ALL SELECT 'TrangThai', TTPH, COUNT(*) FROM dbo.Phong WHERE DaXoa != 1 GROUP BY TTPH
UNION ALL SELECT 'DonDep', TTDD, COUNT(*) FROM dbo.Phong WHERE DaXoa != 1 GROUP BY TTDD
ORDER BY Nhom, GiaTri;
GO
