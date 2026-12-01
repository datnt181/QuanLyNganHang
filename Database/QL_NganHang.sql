/* QL_NganHang - cai dat/cap nhat an toan, khong xoa CSDL hien co.
   Chay script nay trong SSMS. Cac bang va du lieu da co se duoc giu lai. */
USE master;
GO
IF DB_ID(N'QL_NganHang') IS NULL CREATE DATABASE QL_NganHang;
GO
USE QL_NganHang;
GO

IF OBJECT_ID(N'dbo.KhachHang', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.KhachHang
    (
        MaKhachHang CHAR(6) NOT NULL CONSTRAINT PK_KhachHang PRIMARY KEY,
        HoTen NVARCHAR(50) NOT NULL,
        CCCD VARCHAR(12) NOT NULL,
        NgaySinh DATE NULL,
        GioiTinh BIT NOT NULL,
        SDT VARCHAR(15) NULL,
        DiaChi NVARCHAR(200) NULL,
        Email VARCHAR(100) NULL,
        TrangThai VARCHAR(10) NOT NULL CONSTRAINT DF_KhachHang_TrangThai DEFAULT 'HoatDong',
        NgayTao DATETIME2(0) NOT NULL CONSTRAINT DF_KhachHang_NgayTao DEFAULT SYSDATETIME(),
        CONSTRAINT UQ_KhachHang_CCCD UNIQUE (CCCD),
        CONSTRAINT CK_KhachHang_Ma CHECK (MaKhachHang LIKE 'KH[0-9][0-9][0-9][0-9]'),
        CONSTRAINT CK_KhachHang_CCCD CHECK (CCCD NOT LIKE '%[^0-9]%' AND LEN(CCCD) BETWEEN 9 AND 12),
        CONSTRAINT CK_KhachHang_SDT CHECK (SDT IS NULL OR (SDT NOT LIKE '%[^0-9]%' AND LEN(SDT) BETWEEN 9 AND 15)),
        CONSTRAINT CK_KhachHang_Email CHECK (Email IS NULL OR Email LIKE '%_@_%._%'),
        CONSTRAINT CK_KhachHang_TrangThai CHECK (TrangThai IN ('HoatDong', 'Khoa'))
    );
END;
GO
/* Cap nhat cac CSDL cu, khong lam mat du lieu. */
IF COL_LENGTH(N'dbo.KhachHang', N'TrangThai') IS NULL
    ALTER TABLE dbo.KhachHang ADD TrangThai VARCHAR(10) NOT NULL CONSTRAINT DF_KhachHang_TrangThai DEFAULT 'HoatDong';
GO
IF OBJECT_ID(N'dbo.TaiKhoan', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TaiKhoan
    (
        MaTaiKhoan CHAR(5) NOT NULL CONSTRAINT PK_TaiKhoan PRIMARY KEY,
        Username VARCHAR(30) NOT NULL,
        PasswordHash CHAR(64) NOT NULL,
        VaiTro VARCHAR(10) NOT NULL CONSTRAINT DF_TaiKhoan_VaiTro DEFAULT 'NhanVien',
        HoTen NVARCHAR(50) NOT NULL,
        GioiTinh BIT NOT NULL,
        Email VARCHAR(100) NOT NULL,
        MaKhachHang CHAR(6) NULL,
        NgayTao DATETIME2(0) NOT NULL CONSTRAINT DF_TaiKhoan_NgayTao DEFAULT SYSDATETIME(),
        CONSTRAINT UQ_TaiKhoan_Username UNIQUE (Username),
        CONSTRAINT UQ_TaiKhoan_Email UNIQUE (Email),
        CONSTRAINT FK_TaiKhoan_KhachHang FOREIGN KEY (MaKhachHang) REFERENCES dbo.KhachHang(MaKhachHang),
        CONSTRAINT CK_TaiKhoan_Ma CHECK (MaTaiKhoan LIKE 'TK[0-9][0-9][0-9]'),
        CONSTRAINT CK_TaiKhoan_Username CHECK (LEN(Username) BETWEEN 4 AND 30),
        CONSTRAINT CK_TaiKhoan_VaiTro CHECK (VaiTro IN ('Admin', 'NhanVien', 'KhachHang')),
        CONSTRAINT CK_TaiKhoan_Email CHECK (Email LIKE '%_@_%._%')
    );
END;
GO
IF OBJECT_ID(N'dbo.TaiKhoanNganHang', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TaiKhoanNganHang
    (
        SoTaiKhoan VARCHAR(20) NOT NULL CONSTRAINT PK_TKNH PRIMARY KEY,
        MaKhachHang CHAR(6) NOT NULL,
        LoaiTK VARCHAR(20) NOT NULL CONSTRAINT DF_TKNH_Loai DEFAULT 'ThanhToan',
        SoDu DECIMAL(18,0) NOT NULL CONSTRAINT DF_TKNH_SoDu DEFAULT 0,
        TrangThai VARCHAR(10) NOT NULL CONSTRAINT DF_TKNH_TrangThai DEFAULT 'HoatDong',
        NgayMo DATETIME2(0) NOT NULL CONSTRAINT DF_TKNH_NgayMo DEFAULT SYSDATETIME(),
        CONSTRAINT FK_TKNH_KhachHang FOREIGN KEY (MaKhachHang) REFERENCES dbo.KhachHang(MaKhachHang),
        CONSTRAINT CK_TKNH_So CHECK (SoTaiKhoan NOT LIKE '%[^0-9]%' AND LEN(SoTaiKhoan) BETWEEN 6 AND 20),
        CONSTRAINT CK_TKNH_Loai CHECK (LoaiTK IN ('ThanhToan', 'TietKiem')),
        CONSTRAINT CK_TKNH_SoDu CHECK (SoDu >= 0),
        CONSTRAINT CK_TKNH_TrangThai CHECK (TrangThai IN ('HoatDong', 'Khoa', 'Dong'))
    );
END;
GO
/* ------------------------------------------------------------
   Bang GiaoDich - lich su giao dich (nap, rut, chuyen khoan).
   Loai: Nap / Rut / ChuyenDi / ChuyenDen.
   SoDuSau: so du cua SoTaiKhoan ngay sau khi giao dich thanh cong.
   ------------------------------------------------------------ */
CREATE TABLE GiaoDich
(
    MaGD       INT IDENTITY(1,1) NOT NULL,
    SoTaiKhoan VARCHAR(20)       NOT NULL,
    Loai       VARCHAR(10)       NOT NULL,
    SoTien     DECIMAL(18,2)     NOT NULL,
    SoDuSau    DECIMAL(18,2)     NOT NULL,
    ThoiGian   DATETIME          NOT NULL
        CONSTRAINT DF_GiaoDich_ThoiGian DEFAULT GETDATE(),
    GhiChu     NVARCHAR(255)     NULL,

    CONSTRAINT PK_GiaoDich PRIMARY KEY (MaGD),
    CONSTRAINT FK_GiaoDich_TKNH
        FOREIGN KEY (SoTaiKhoan) REFERENCES TaiKhoanNganHang(SoTaiKhoan),

    CONSTRAINT CK_GiaoDich_Loai
        CHECK (Loai IN ('Nap', 'Rut', 'ChuyenDi', 'ChuyenDen')),
    CONSTRAINT CK_GiaoDich_SoTien CHECK (SoTien > 0),
    CONSTRAINT CK_GiaoDich_SoDuSau CHECK (SoDuSau >= 0)
);
GO

CREATE INDEX IX_GiaoDich_TK_ThoiGian
    ON GiaoDich (SoTaiKhoan, ThoiGian DESC);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_TKNH_KhachHang_NgayMo' AND object_id = OBJECT_ID(N'dbo.TaiKhoanNganHang'))
    CREATE INDEX IX_TKNH_KhachHang_NgayMo ON dbo.TaiKhoanNganHang (MaKhachHang, NgayMo DESC);
GO
/* Du lieu mau chi duoc them mot lan. */
IF NOT EXISTS (SELECT 1 FROM dbo.KhachHang WHERE MaKhachHang = 'KH0001')
    INSERT dbo.KhachHang (MaKhachHang, HoTen, CCCD, NgaySinh, GioiTinh, SDT, DiaChi, Email)
    VALUES ('KH0001', N'Nguyễn Văn A', '012345678901', '1998-05-20', 1, '0909123456', N'123 Lê Lợi, Quận 1, TP.HCM', 'vana@gmail.com');
GO
IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoan WHERE Username = 'admin' OR MaTaiKhoan = 'TK001')
    INSERT dbo.TaiKhoan (MaTaiKhoan, Username, PasswordHash, VaiTro, HoTen, GioiTinh, Email)
    VALUES ('TK001', 'admin', CONVERT(CHAR(64), HASHBYTES('SHA2_256', 'admin123'), 2), 'Admin', N'Nguyễn Văn Quản', 1, 'admin@nganhang.vn');
IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoan WHERE Username = 'nhanvien' OR MaTaiKhoan = 'TK002')
    INSERT dbo.TaiKhoan (MaTaiKhoan, Username, PasswordHash, VaiTro, HoTen, GioiTinh, Email)
    VALUES ('TK002', 'nhanvien', CONVERT(CHAR(64), HASHBYTES('SHA2_256', 'nhanvien123'), 2), 'NhanVien', N'Dương Phương Hoa', 0, 'nhanvien@nganhang.vn');
IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoan WHERE Username = 'khach01' OR MaTaiKhoan = 'TK003')
    INSERT dbo.TaiKhoan (MaTaiKhoan, Username, PasswordHash, VaiTro, HoTen, GioiTinh, Email, MaKhachHang)
    VALUES ('TK003', 'khach01', CONVERT(CHAR(64), HASHBYTES('SHA2_256', 'khach123'), 2), 'KhachHang', N'Nguyễn Văn A', 1, 'vana@gmail.com', 'KH0001');
IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoanNganHang WHERE SoTaiKhoan = '1000000001')
    INSERT dbo.TaiKhoanNganHang (SoTaiKhoan, MaKhachHang, LoaiTK, SoDu) VALUES ('1000000001', 'KH0001', 'ThanhToan', 5000000);
GO
CREATE OR ALTER PROCEDURE dbo.usp_TKNH_DanhSach
AS
BEGIN
    SET NOCOUNT ON;
    SELECT t.MaKhachHang, k.HoTen AS TenKhachHang, t.SoTaiKhoan, t.LoaiTK,
           CASE t.LoaiTK WHEN 'ThanhToan' THEN N'Thanh toán' ELSE N'Tiết kiệm' END AS LoaiTKHienThi,
           t.SoDu, t.TrangThai,
           CASE t.TrangThai WHEN 'HoatDong' THEN N'Hoạt động' WHEN 'Khoa' THEN N'Khóa' ELSE N'Đóng' END AS TrangThaiHienThi,
           t.NgayMo
    FROM dbo.TaiKhoanNganHang AS t
    INNER JOIN dbo.KhachHang AS k ON k.MaKhachHang = t.MaKhachHang
    ORDER BY t.NgayMo DESC, t.SoTaiKhoan;
END;
GO
CREATE OR ALTER PROCEDURE dbo.usp_TKNH_Them
    @SoTaiKhoan VARCHAR(20), @MaKhachHang CHAR(6), @LoaiTK VARCHAR(20), @SoDu DECIMAL(18,0)
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.KhachHang WHERE MaKhachHang=@MaKhachHang AND TrangThai='HoatDong')
        THROW 50001, N'Khách hàng không tồn tại hoặc đã bị khóa.', 1;
    INSERT dbo.TaiKhoanNganHang (SoTaiKhoan, MaKhachHang, LoaiTK, SoDu) VALUES (@SoTaiKhoan, @MaKhachHang, @LoaiTK, @SoDu);
END;
GO
CREATE OR ALTER PROCEDURE dbo.usp_TKNH_Sua
    @SoTaiKhoan VARCHAR(20), @LoaiTK VARCHAR(20), @SoDu DECIMAL(18,0)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.TaiKhoanNganHang SET LoaiTK=@LoaiTK, SoDu=@SoDu WHERE SoTaiKhoan=@SoTaiKhoan;
    IF @@ROWCOUNT=0 THROW 50002, N'Không tìm thấy tài khoản ngân hàng.', 1;
END;
GO
CREATE OR ALTER PROCEDURE dbo.usp_TKNH_DoiTrangThai
    @SoTaiKhoan VARCHAR(20), @TrangThai VARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    IF @TrangThai NOT IN ('HoatDong', 'Khoa') THROW 50003, N'Trạng thái không hợp lệ.', 1;
    UPDATE dbo.TaiKhoanNganHang SET TrangThai=@TrangThai WHERE SoTaiKhoan=@SoTaiKhoan;
    IF @@ROWCOUNT=0 THROW 50002, N'Không tìm thấy tài khoản ngân hàng.', 1;
END;
GO


select * from khachhang;
select * from taikhoan;
select * from taikhoannganhang;
SELECT * FROM GiaoDich;
