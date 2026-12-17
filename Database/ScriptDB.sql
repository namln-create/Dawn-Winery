/* =====================================================================
   TỬU TRANG DAWN - SCRIPT KHỞI TẠO CƠ SỞ DỮ LIỆU (SQL Server)
   - Tạo CSDL DawnWinery, các bảng, ràng buộc
   - Chèn dữ liệu mẫu DÙNG CHUNG cho mọi màn hình (bàn, sản phẩm, hóa đơn 30 ngày...)
   Chạy: mở bằng SSMS rồi Execute (F5), hoặc
         sqlcmd -S . -E -C -f 65001 -i Database\ScriptDB.sql
   ===================================================================== */
SET QUOTED_IDENTIFIER ON;   -- bắt buộc cho filtered index (sqlcmd mặc định OFF)
SET ANSI_NULLS ON;
GO
USE master;
GO

IF DB_ID(N'DawnWinery') IS NOT NULL
BEGIN
    ALTER DATABASE DawnWinery SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE DawnWinery;
END
GO

CREATE DATABASE DawnWinery;
GO

USE DawnWinery;
SET NOCOUNT ON;
GO

/* ======================= NHÂN SỰ (người A) ======================= */

CREATE TABLE NhanVien (
    MaNV         VARCHAR(10)   NOT NULL PRIMARY KEY,
    HoTen        NVARCHAR(100) NOT NULL,
    GioiTinh     NVARCHAR(5)   NOT NULL CONSTRAINT CK_NhanVien_GioiTinh CHECK (GioiTinh IN (N'Nam', N'Nữ')),
    NgaySinh     DATE          NOT NULL,
    SoDienThoai  VARCHAR(10)   NOT NULL,
    ChucVu       NVARCHAR(30)  NOT NULL,
    CaLam        NVARCHAR(10)  NOT NULL DEFAULT N'Sáng'
        CONSTRAINT CK_NhanVien_Ca CHECK (CaLam IN (N'Sáng', N'Chiều', N'Tối')),
    NgayVaoLam   DATE          NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    Luong        DECIMAL(18,0) NOT NULL CONSTRAINT CK_NhanVien_Luong CHECK (Luong >= 0),
    TrangThai    NVARCHAR(20)  NOT NULL DEFAULT N'Đang làm'
        CONSTRAINT CK_NhanVien_TrangThai CHECK (TrangThai IN (N'Đang làm', N'Nghỉ việc'))
);

CREATE TABLE TaiKhoan (
    TenDangNhap  VARCHAR(30)   NOT NULL PRIMARY KEY,
    MatKhauHash  CHAR(64)      NOT NULL,          -- SHA-256 dạng HEX, không lưu mật khẩu thô
    MaNV         VARCHAR(10)   NOT NULL UNIQUE REFERENCES NhanVien(MaNV),
    VaiTro       NVARCHAR(20)  NOT NULL
        CONSTRAINT CK_TaiKhoan_VaiTro CHECK (VaiTro IN (N'Quản lý', N'Thu Ngân', N'Phục vụ'))
);

/* ===================== KHO - THỰC ĐƠN (người B) ===================== */

CREATE TABLE LoaiSanPham (
    MaLoai       INT IDENTITY(1,1) PRIMARY KEY,
    TenLoai      NVARCHAR(50)  NOT NULL UNIQUE,
    Nhom         NVARCHAR(20)  NOT NULL
        CONSTRAINT CK_Loai_Nhom CHECK (Nhom IN (N'Rượu vang', N'Rượu mạnh', N'Món nhắm', N'Đồ uống khác'))
);

CREATE TABLE SanPham (
    MaSP         VARCHAR(10)   NOT NULL PRIMARY KEY,
    TenSP        NVARCHAR(100) NOT NULL,
    MaLoai       INT           NOT NULL REFERENCES LoaiSanPham(MaLoai),
    XuatXu       NVARCHAR(50)  NULL,
    NamSX        INT           NULL CONSTRAINT CK_SP_Nam CHECK (NamSX BETWEEN 1900 AND 2100),
    DoCon        DECIMAL(4,1)  NULL CONSTRAINT CK_SP_DoCon CHECK (DoCon BETWEEN 0 AND 100),
    GiaNhap      DECIMAL(18,0) NOT NULL CONSTRAINT CK_SP_GiaNhap CHECK (GiaNhap >= 0),
    GiaBan       DECIMAL(18,0) NOT NULL,
    SoLuongTon   INT           NOT NULL DEFAULT 0 CONSTRAINT CK_SP_Ton CHECK (SoLuongTon >= 0),
    HinhAnh      NVARCHAR(260) NULL,              -- đường dẫn tương đối, vd: Images\R001.jpg
    NgungBan     BIT           NOT NULL DEFAULT 0,
    CONSTRAINT CK_SP_Gia CHECK (GiaBan >= GiaNhap AND GiaBan > 0)
);

CREATE TABLE PhieuNhap (
    MaPN         INT IDENTITY(1,1) PRIMARY KEY,
    NgayNhap     DATETIME      NOT NULL DEFAULT GETDATE(),
    MaNV         VARCHAR(10)   NOT NULL REFERENCES NhanVien(MaNV),
    GhiChu       NVARCHAR(200) NULL
);

CREATE TABLE ChiTietPhieuNhap (
    MaPN         INT           NOT NULL REFERENCES PhieuNhap(MaPN) ON DELETE CASCADE,
    MaSP         VARCHAR(10)   NOT NULL REFERENCES SanPham(MaSP),
    SoLuong      INT           NOT NULL CHECK (SoLuong > 0),
    GiaNhap      DECIMAL(18,0) NOT NULL CHECK (GiaNhap >= 0),
    PRIMARY KEY (MaPN, MaSP)
);

/* ======================= BÀN - ĐẶT BÀN (người B) ======================= */

CREATE TABLE Ban (
    MaBan        VARCHAR(10)   NOT NULL PRIMARY KEY,
    KhuVuc       NVARCHAR(30)  NOT NULL,
    SoGhe        INT           NOT NULL CHECK (SoGhe > 0),
    TrangThai    NVARCHAR(20)  NOT NULL DEFAULT N'Trống'
        CONSTRAINT CK_Ban_TrangThai CHECK (TrangThai IN (N'Trống', N'Đã đặt', N'Đang dùng'))
);

CREATE TABLE DatBan (
    MaDatBan     INT IDENTITY(1,1) PRIMARY KEY,
    MaBan        VARCHAR(10)   NOT NULL REFERENCES Ban(MaBan),
    TenKhach     NVARCHAR(100) NOT NULL,
    SoDienThoai  VARCHAR(10)   NOT NULL,
    ThoiGian     DATETIME      NOT NULL,
    SoNguoi      INT           NOT NULL CHECK (SoNguoi > 0),
    GhiChu       NVARCHAR(200) NULL,
    TrangThai    NVARCHAR(20)  NOT NULL DEFAULT N'Đã đặt'
        CONSTRAINT CK_DatBan_TrangThai CHECK (TrangThai IN (N'Đã đặt', N'Đã nhận', N'Đã hủy'))
);

/* ========================= HÓA ĐƠN (người B) ========================= */

CREATE TABLE HoaDon (
    MaHD         INT IDENTITY(1,1) PRIMARY KEY,
    MaBan        VARCHAR(10)   NOT NULL REFERENCES Ban(MaBan),
    MaNV         VARCHAR(10)   NOT NULL REFERENCES NhanVien(MaNV),
    NgayLap      DATETIME      NOT NULL DEFAULT GETDATE(),
    TamTinh      DECIMAL(18,0) NOT NULL DEFAULT 0 CHECK (TamTinh >= 0),
    GiamGia      DECIMAL(5,2)  NOT NULL DEFAULT 0 CHECK (GiamGia BETWEEN 0 AND 100),   -- phần trăm
    TongTien     DECIMAL(18,0) NOT NULL DEFAULT 0 CHECK (TongTien >= 0),
    PhuongThucTT NVARCHAR(20)  NULL
        CONSTRAINT CK_HoaDon_PTTT CHECK (PhuongThucTT IN (N'Tiền mặt', N'Chuyển khoản', N'Thẻ')),
    TrangThai    NVARCHAR(20)  NOT NULL DEFAULT N'Chờ thanh toán'
        CONSTRAINT CK_HoaDon_TrangThai CHECK (TrangThai IN (N'Chờ thanh toán', N'Đã thanh toán'))
);

-- Mỗi bàn chỉ có tối đa 1 đơn đang chờ thanh toán
CREATE UNIQUE INDEX UX_HoaDon_BanCho ON HoaDon(MaBan) WHERE TrangThai = N'Chờ thanh toán';

CREATE TABLE ChiTietHoaDon (
    MaHD         INT           NOT NULL REFERENCES HoaDon(MaHD) ON DELETE CASCADE,
    MaSP         VARCHAR(10)   NOT NULL REFERENCES SanPham(MaSP),
    SoLuong      INT           NOT NULL CHECK (SoLuong > 0),
    DonGia       DECIMAL(18,0) NOT NULL CHECK (DonGia > 0),
    PRIMARY KEY (MaHD, MaSP)
);
GO

/* ============================ DỮ LIỆU MẪU ============================ */

INSERT INTO NhanVien (MaNV, HoTen, GioiTinh, NgaySinh, SoDienThoai, ChucVu, CaLam, NgayVaoLam, Luong, TrangThai) VALUES
('NV001', N'Nguyễn Văn An',  N'Nam', '1990-05-20', '0910000001', N'Quản lý',   N'Sáng',  '2023-03-01', 18000000, N'Đang làm'),
('NV002', N'Trần Thị Bích',  N'Nữ',  '1999-04-12', '0910000002', N'Thu ngân',  N'Chiều', '2023-06-15', 9000000,  N'Đang làm'),
('NV003', N'Lê Hoàng Nam',   N'Nam', '1996-09-30', '0910000003', N'Sommelier', N'Tối',   '2023-09-02', 14000000, N'Đang làm'),
('NV004', N'Phạm Thu Trang', N'Nữ',  '2002-01-18', '0910000004', N'Phục vụ',   N'Tối',   '2024-01-20', 7500000,  N'Đang làm'),
('NV005', N'Đỗ Minh Quân',   N'Nam', '1998-11-05', '0910000005', N'Bếp',       N'Sáng',  '2024-05-10', 8500000,  N'Nghỉ việc');

-- Mật khẩu mặc định của mọi tài khoản: 123456
INSERT INTO TaiKhoan (TenDangNhap, MatKhauHash, MaNV, VaiTro) VALUES
('admin',    CONVERT(CHAR(64), HASHBYTES('SHA2_256', '123456'), 2), 'NV001', N'Quản lý'),
('bich.tn',  CONVERT(CHAR(64), HASHBYTES('SHA2_256', '123456'), 2), 'NV002', N'Thu Ngân'),
('trang.pt', CONVERT(CHAR(64), HASHBYTES('SHA2_256', '123456'), 2), 'NV004', N'Phục vụ');

SET IDENTITY_INSERT LoaiSanPham ON;
INSERT INTO LoaiSanPham (MaLoai, TenLoai, Nhom) VALUES
(1,  N'Vang đỏ',            N'Rượu vang'),
(2,  N'Vang trắng',         N'Rượu vang'),
(3,  N'Vang hồng',          N'Rượu vang'),
(4,  N'Vang nổ',            N'Rượu vang'),
(5,  N'Vang ngọt',          N'Rượu vang'),
(6,  N'Whisky',             N'Rượu mạnh'),
(7,  N'Cognac',             N'Rượu mạnh'),
(8,  N'Rượu truyền thống',  N'Rượu mạnh'),
(9,  N'Đồ nguội',           N'Món nhắm'),
(10, N'Món nóng',           N'Món nhắm'),
(11, N'Nước giải khát',     N'Đồ uống khác');
SET IDENTITY_INSERT LoaiSanPham OFF;

INSERT INTO SanPham (MaSP, TenSP, MaLoai, XuatXu, NamSX, DoCon, GiaNhap, GiaBan, SoLuongTon) VALUES
('R001', N'Cabernet Sauvignon',      1, N'Chile',       2019, 13.5, 420000,  650000,  24),
('R002', N'Brut Réserve',            4, N'Pháp',        2018, 12.0, 610000,  890000,  3),
('R003', N'Chardonnay',              2, N'Úc',          2020, 13.0, 380000,  580000,  18),
('R004', N'Single Malt 12 năm',      6, N'Scotland',    2011, 40.0, 1100000, 1650000, 9),
('R005', N'Rượu mơ ngâm',            8, N'Việt Nam',    2023, 18.0, 180000,  290000,  40),
('R006', N'Rosé Provence',           3, N'Pháp',        2022, 12.5, 330000,  520000,  15),
('R007', N'Merlot',                  1, N'Chile',       2020, 13.5, 400000,  610000,  20),
('R008', N'Pinot Noir',              1, N'New Zealand', 2019, 13.0, 470000,  720000,  12),
('R009', N'Riesling',                5, N'Đức',         2021, 9.0,  350000,  540000,  4),
('R010', N'Shiraz',                  1, N'Úc',          2018, 14.5, 450000,  690000,  2),
('R011', N'Cognac VSOP',             7, N'Pháp',        2016, 40.0, 1250000, 1850000, 6),
('R012', N'Rượu nếp cái hoa vàng',   8, N'Việt Nam',    2024, 29.0, 120000,  220000,  30),
('M001', N'Đĩa phô mai tổng hợp',    9, NULL, NULL, NULL, 180000, 320000, 25),
('M002', N'Thịt nguội Prosciutto',   9, NULL, NULL, NULL, 220000, 380000, 20),
('M003', N'Bò lúc lắc tiêu đen',    10, NULL, NULL, NULL, 160000, 290000, 30),
('M004', N'Hạt điều rang muối',     10, NULL, NULL, NULL, 40000,  90000,  50),
('D001', N'Nước khoáng Evian',      11, N'Pháp', NULL, NULL, 25000, 60000, 48),
('D002', N'Nước ép cam',            11, NULL, NULL, NULL, 20000,  55000,  40),
('D003', N'Mocktail Dawn',          11, NULL, NULL, NULL, 30000,  85000,  35);

-- Ảnh minh họa sản phẩm (file nằm trong GUI/Images, được chép ra thư mục chạy khi build)
UPDATE SanPham SET HinhAnh = N'Images\R001.jpg' WHERE MaSP = 'R001';
UPDATE SanPham SET HinhAnh = N'Images\R002.jpg' WHERE MaSP = 'R002';
UPDATE SanPham SET HinhAnh = N'Images\R003.jpg' WHERE MaSP = 'R003';
UPDATE SanPham SET HinhAnh = N'Images\R004.jpg' WHERE MaSP = 'R004';
UPDATE SanPham SET HinhAnh = N'Images\R005.jpg' WHERE MaSP = 'R005';
UPDATE SanPham SET HinhAnh = N'Images\R006.jpg' WHERE MaSP = 'R006';
UPDATE SanPham SET HinhAnh = N'Images\R007.jpg' WHERE MaSP = 'R007';
UPDATE SanPham SET HinhAnh = N'Images\R008.jpg' WHERE MaSP = 'R008';
UPDATE SanPham SET HinhAnh = N'Images\R009.jpg' WHERE MaSP = 'R009';
UPDATE SanPham SET HinhAnh = N'Images\R010.jpg' WHERE MaSP = 'R010';
UPDATE SanPham SET HinhAnh = N'Images\R011.jpg' WHERE MaSP = 'R011';
UPDATE SanPham SET HinhAnh = N'Images\R012.jpg' WHERE MaSP = 'R012';
UPDATE SanPham SET HinhAnh = N'Images\M001.jpg' WHERE MaSP = 'M001';
UPDATE SanPham SET HinhAnh = N'Images\M002.jpg' WHERE MaSP = 'M002';
UPDATE SanPham SET HinhAnh = N'Images\M003.jpg' WHERE MaSP = 'M003';
UPDATE SanPham SET HinhAnh = N'Images\M004.jpg' WHERE MaSP = 'M004';
UPDATE SanPham SET HinhAnh = N'Images\D001.jpg' WHERE MaSP = 'D001';
UPDATE SanPham SET HinhAnh = N'Images\D002.jpg' WHERE MaSP = 'D002';
UPDATE SanPham SET HinhAnh = N'Images\D003.jpg' WHERE MaSP = 'D003';

INSERT INTO Ban (MaBan, KhuVuc, SoGhe) VALUES
('B01', N'Sảnh chính', 2), ('B02', N'Sảnh chính', 4), ('B03', N'Sảnh chính', 4),
('B04', N'Sảnh chính', 4), ('B05', N'Sảnh chính', 6), ('B06', N'Sảnh chính', 6),
('B07', N'Sân vườn',   2), ('B08', N'Sân vườn',   4), ('B09', N'Sân vườn',   4),
('B10', N'Sân vườn',   8), ('VIP1', N'Hầm rượu',  8), ('VIP2', N'Hầm rượu', 10);
GO

/* Lượt đặt bàn tối nay */
DECLARE @homNay DATETIME = CAST(CAST(GETDATE() AS DATE) AS DATETIME);
INSERT INTO DatBan (MaBan, TenKhach, SoDienThoai, ThoiGian, SoNguoi, GhiChu) VALUES
('B03',  N'Trần Minh Khoa', '0900000001', DATEADD(MINUTE, 19*60,      @homNay), 4, N'Kỷ niệm ngày cưới'),
('B07',  N'Lê Thu Hà',      '0900000002', DATEADD(MINUTE, 19*60 + 30, @homNay), 2, NULL),
('VIP2', N'Phạm Quốc Bảo',  '0900000003', DATEADD(MINUTE, 20*60,      @homNay), 8, N'Tiệc công ty');
UPDATE Ban SET TrangThai = N'Đã đặt' WHERE MaBan IN ('B03', 'B07', 'VIP2');
GO

/* Hóa đơn ĐÃ THANH TOÁN của 30 ngày gần nhất (cho Tổng quan / Báo cáo).
   Dùng seed cố định để kết quả lặp lại được. */
DECLARE @d INT = 29, @i INT, @soHD INT, @maHD INT, @k INT, @soMon INT, @seed INT = 7, @giam INT;
DECLARE @sp TABLE (STT INT IDENTITY(0,1), MaSP VARCHAR(10), GiaBan DECIMAL(18,0));
INSERT INTO @sp (MaSP, GiaBan) SELECT MaSP, GiaBan FROM SanPham ORDER BY MaSP;
DECLARE @nSP INT = (SELECT COUNT(*) FROM @sp);

WHILE @d >= 0
BEGIN
    SET @soHD = 3 + ((@d * 7 + 3) % 5);           -- 3..7 hóa đơn / ngày
    SET @i = 0;
    WHILE @i < @soHD
    BEGIN
        INSERT INTO HoaDon (MaBan, MaNV, NgayLap, PhuongThucTT, TrangThai)
        VALUES ((SELECT MaBan FROM Ban ORDER BY MaBan OFFSET ((@d + @i * 5) % 12) ROWS FETCH NEXT 1 ROWS ONLY),
                CASE WHEN @i % 2 = 0 THEN 'NV002' ELSE 'NV001' END,
                CASE WHEN @d = 0  -- hôm nay: các hóa đơn trong vài giờ vừa qua
                     THEN DATEADD(MINUTE, -(60 + @i * 37), GETDATE())
                     ELSE DATEADD(MINUTE, 17 * 60 + @i * 47 + (@d % 4) * 9,
                                  CAST(CAST(DATEADD(DAY, -@d, GETDATE()) AS DATE) AS DATETIME)) END,
                CASE (@d + @i) % 3 WHEN 0 THEN N'Tiền mặt' WHEN 1 THEN N'Chuyển khoản' ELSE N'Thẻ' END,
                N'Đã thanh toán');
        SET @maHD = SCOPE_IDENTITY();

        SET @soMon = 1 + ((@d + @i) % 3);          -- 1..3 món / hóa đơn
        SET @k = 0;
        WHILE @k < @soMon
        BEGIN
            SET @seed = (@seed * 31 + 11) % 997;
            INSERT INTO ChiTietHoaDon (MaHD, MaSP, SoLuong, DonGia)
            SELECT @maHD, s.MaSP, 1 + (@seed % 3), s.GiaBan
            FROM @sp s
            WHERE s.STT = @seed % @nSP
              AND NOT EXISTS (SELECT 1 FROM ChiTietHoaDon c WHERE c.MaHD = @maHD AND c.MaSP = s.MaSP);
            SET @k = @k + 1;
        END

        SET @giam = CASE WHEN @i % 4 = 3 THEN 10 ELSE 0 END;
        UPDATE HoaDon
        SET TamTinh  = x.Tong,
            GiamGia  = @giam,
            TongTien = ROUND(x.Tong * (100 - @giam) / 100.0, 0)
        FROM (SELECT ISNULL(SUM(SoLuong * DonGia), 0) AS Tong FROM ChiTietHoaDon WHERE MaHD = @maHD) x
        WHERE MaHD = @maHD;
        SET @i = @i + 1;
    END
    SET @d = @d - 1;
END
GO

/* 2 bàn đang có khách với đơn CHỜ THANH TOÁN */
DECLARE @hd INT;
INSERT INTO HoaDon (MaBan, MaNV, NgayLap, TrangThai) VALUES ('B02', 'NV004', DATEADD(MINUTE, -40, GETDATE()), N'Chờ thanh toán');
SET @hd = SCOPE_IDENTITY();
INSERT INTO ChiTietHoaDon (MaHD, MaSP, SoLuong, DonGia) VALUES (@hd, 'R001', 2, 650000), (@hd, 'M001', 1, 320000);
UPDATE HoaDon SET TamTinh = 1620000, TongTien = 1620000 WHERE MaHD = @hd;

INSERT INTO HoaDon (MaBan, MaNV, NgayLap, TrangThai) VALUES ('B06', 'NV004', DATEADD(MINUTE, -15, GETDATE()), N'Chờ thanh toán');
SET @hd = SCOPE_IDENTITY();
INSERT INTO ChiTietHoaDon (MaHD, MaSP, SoLuong, DonGia) VALUES (@hd, 'R004', 1, 1650000), (@hd, 'M004', 2, 90000);
UPDATE HoaDon SET TamTinh = 1830000, TongTien = 1830000 WHERE MaHD = @hd;

UPDATE Ban SET TrangThai = N'Đang dùng' WHERE MaBan IN ('B02', 'B06');
GO

PRINT N'Đã khởi tạo CSDL DawnWinery thành công.';
GO
