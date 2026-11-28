/* ============================================================
   QL_NganHang - Quan ly ngan hang
   Bang: TaiKhoan (dang nhap) - KhachHang - TaiKhoanNganHang.
   Script chay duoc NHIEU LAN: neu CSDL da ton tai thi xoa roi tao lai.
   Chuoi tieng Viet dung NVARCHAR va tien to N'...'.
   ============================================================ */

USE master;
GO

IF DB_ID(N'QL_NganHang') IS NOT NULL
BEGIN
    ALTER DATABASE QL_NganHang SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QL_NganHang;
END
GO

CREATE DATABASE QL_NganHang;
GO

USE QL_NganHang;
GO

/* ------------------------------------------------------------
   Bang KhachHang - thong tin khach hang cua ngan hang.
   ------------------------------------------------------------ */
CREATE TABLE KhachHang
(
    MaKhachHang CHAR(6)        NOT NULL,
    HoTen       NVARCHAR(50)   NOT NULL,
    CCCD        VARCHAR(12)    NOT NULL,
    NgaySinh    DATE           NULL,
    GioiTinh    BIT            NOT NULL,
    SDT         VARCHAR(15)    NULL,
    DiaChi      NVARCHAR(200)  NULL,
    Email       VARCHAR(100)   NULL,
    NgayTao     DATETIME       NOT NULL
        CONSTRAINT DF_KhachHang_NgayTao DEFAULT GETDATE(),

    CONSTRAINT PK_KhachHang PRIMARY KEY (MaKhachHang),
    CONSTRAINT UQ_KhachHang_CCCD UNIQUE (CCCD),

    CONSTRAINT CK_KhachHang_MaKhachHang
        CHECK (MaKhachHang LIKE 'KH[0-9][0-9][0-9][0-9]'),
    CONSTRAINT CK_KhachHang_CCCD
        CHECK (CCCD NOT LIKE '%[^0-9]%' AND LEN(CCCD) BETWEEN 9 AND 12),
    CONSTRAINT CK_KhachHang_SDT
        CHECK (SDT IS NULL OR (SDT NOT LIKE '%[^0-9]%' AND LEN(SDT) BETWEEN 9 AND 15)),
    CONSTRAINT CK_KhachHang_Email
        CHECK (Email IS NULL OR Email LIKE '%_@_%._%')
);
GO

/* ------------------------------------------------------------
   Bang TaiKhoan - tai khoan dang nhap he thong.
   VaiTro: Admin / NhanVien / KhachHang.
   MaKhachHang: NULL voi Admin & NhanVien; tro toi KhachHang voi vai tro KhachHang.
   Mat khau luu SHA-256 (64 ky tu hex IN HOA), khop HASHBYTES('SHA2_256', ..., 2).
   ------------------------------------------------------------ */
CREATE TABLE TaiKhoan
(
    MaTaiKhoan   CHAR(5)       NOT NULL,
    Username     VARCHAR(30)   NOT NULL,
    PasswordHash CHAR(64)      NOT NULL,
    VaiTro       VARCHAR(10)   NOT NULL
        CONSTRAINT DF_TaiKhoan_VaiTro DEFAULT 'NhanVien',
    HoTen        NVARCHAR(50)  NOT NULL,
    GioiTinh     BIT           NOT NULL,
    Email        VARCHAR(100)  NOT NULL,
    MaKhachHang  CHAR(6)       NULL,
    NgayTao      DATETIME      NOT NULL
        CONSTRAINT DF_TaiKhoan_NgayTao DEFAULT GETDATE(),

    CONSTRAINT PK_TaiKhoan PRIMARY KEY (MaTaiKhoan),
    CONSTRAINT UQ_TaiKhoan_Username UNIQUE (Username),
    CONSTRAINT UQ_TaiKhoan_Email UNIQUE (Email),
    CONSTRAINT FK_TaiKhoan_KhachHang
        FOREIGN KEY (MaKhachHang) REFERENCES KhachHang(MaKhachHang),

    CONSTRAINT CK_TaiKhoan_MaTaiKhoan
        CHECK (MaTaiKhoan LIKE 'TK[0-9][0-9][0-9]'),
    CONSTRAINT CK_TaiKhoan_Username
        CHECK (LEN(Username) BETWEEN 4 AND 30),
    CONSTRAINT CK_TaiKhoan_VaiTro
        CHECK (VaiTro IN ('Admin', 'NhanVien', 'KhachHang')),
    CONSTRAINT CK_TaiKhoan_Email
        CHECK (Email LIKE '%_@_%._%')
);
GO

/* ------------------------------------------------------------
   Bang TaiKhoanNganHang - tai khoan ngan hang cua khach (1 khach - nhieu TK).
   ------------------------------------------------------------ */
CREATE TABLE TaiKhoanNganHang
(
    SoTaiKhoan  VARCHAR(20)   NOT NULL,
    MaKhachHang CHAR(6)       NOT NULL,
    LoaiTK      VARCHAR(20)   NOT NULL
        CONSTRAINT DF_TKNH_LoaiTK DEFAULT 'ThanhToan',
    SoDu        DECIMAL(18,0) NOT NULL
        CONSTRAINT DF_TKNH_SoDu DEFAULT 0,
    TrangThai   VARCHAR(10)   NOT NULL
        CONSTRAINT DF_TKNH_TrangThai DEFAULT 'HoatDong',
    NgayMo      DATETIME      NOT NULL
        CONSTRAINT DF_TKNH_NgayMo DEFAULT GETDATE(),

    CONSTRAINT PK_TKNH PRIMARY KEY (SoTaiKhoan),
    CONSTRAINT FK_TKNH_KhachHang
        FOREIGN KEY (MaKhachHang) REFERENCES KhachHang(MaKhachHang),

    CONSTRAINT CK_TKNH_SoTaiKhoan
        CHECK (SoTaiKhoan NOT LIKE '%[^0-9]%' AND LEN(SoTaiKhoan) BETWEEN 6 AND 20),
    CONSTRAINT CK_TKNH_LoaiTK
        CHECK (LoaiTK IN ('ThanhToan', 'TietKiem')),
    CONSTRAINT CK_TKNH_SoDu
        CHECK (SoDu >= 0),
    CONSTRAINT CK_TKNH_TrangThai
        CHECK (TrangThai IN ('HoatDong', 'Khoa', 'Dong'))
);
GO

/* ------------------------------------------------------------
   Du lieu mau
   admin    / admin123    (Admin)
   nhanvien / nhanvien123 (NhanVien)
   khach01  / khach123    (KhachHang -> Nguyen Van A)
   ------------------------------------------------------------ */
INSERT INTO KhachHang
    (MaKhachHang, HoTen, CCCD, NgaySinh, GioiTinh, SDT, DiaChi, Email)
VALUES
    ('KH0001', N'Nguyễn Văn A', '012345678901', '1998-05-20', 1,
     '0909123456', N'123 Lê Lợi, Quận 1, TP.HCM', 'vana@gmail.com');
GO

INSERT INTO TaiKhoan
    (MaTaiKhoan, Username, PasswordHash, VaiTro, HoTen, GioiTinh, Email, MaKhachHang)
VALUES
    ('TK001', 'admin',
     CONVERT(CHAR(64), HASHBYTES('SHA2_256', 'admin123'), 2),
     'Admin', N'Nguyễn Văn Quản', 1, 'admin@nganhang.vn', NULL),
    ('TK002', 'nhanvien',
     CONVERT(CHAR(64), HASHBYTES('SHA2_256', 'nhanvien123'), 2),
     'NhanVien', N'Dương Phương Hoa', 0, 'nhanvien@nganhang.vn', NULL),
    ('TK003', 'khach01',
     CONVERT(CHAR(64), HASHBYTES('SHA2_256', 'khach123'), 2),
     'KhachHang', N'Nguyễn Văn A', 1, 'vana@gmail.com', 'KH0001');
GO

INSERT INTO TaiKhoanNganHang
    (SoTaiKhoan, MaKhachHang, LoaiTK, SoDu, TrangThai)
VALUES
    ('1000000001', 'KH0001', 'ThanhToan', 5000000, 'HoatDong');
GO

/* Kiem chung nhanh */
SELECT MaTaiKhoan, Username, VaiTro, HoTen, MaKhachHang FROM TaiKhoan;
SELECT * FROM KhachHang;
SELECT * FROM TaiKhoanNganHang;
GO
