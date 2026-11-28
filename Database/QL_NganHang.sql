/* ============================================================
   QL_NganHang - Quan ly ngan hang (phan khung: tai khoan dang nhap)
   Script tao CSDL chay duoc NHIEU LAN lien tiep:
   neu CSDL da ton tai thi xoa roi tao lai.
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
   Bang TaiKhoan - phuc vu dang nhap / dang ky nhan vien.
   Mat khau luu duoi dang bam SHA-256 (64 ky tu hex IN HOA),
   khop HASHBYTES('SHA2_256', ..., 2) cua SQL Server.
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
    NgayTao      DATETIME      NOT NULL
        CONSTRAINT DF_TaiKhoan_NgayTao DEFAULT GETDATE(),

    CONSTRAINT PK_TaiKhoan PRIMARY KEY (MaTaiKhoan),
    CONSTRAINT UQ_TaiKhoan_Username UNIQUE (Username),
    CONSTRAINT UQ_TaiKhoan_Email UNIQUE (Email),

    CONSTRAINT CK_TaiKhoan_MaTaiKhoan
        CHECK (MaTaiKhoan LIKE 'TK[0-9][0-9][0-9]'),
    CONSTRAINT CK_TaiKhoan_Username
        CHECK (LEN(Username) BETWEEN 4 AND 30),
    CONSTRAINT CK_TaiKhoan_VaiTro
        CHECK (VaiTro IN ('Admin', 'NhanVien')),
    CONSTRAINT CK_TaiKhoan_Email
        CHECK (Email LIKE '%_@_%._%')
);
GO

/* ------------------------------------------------------------
   Du lieu mau - TaiKhoan
   admin    / admin123   (Admin)
   nhanvien / nhanvien123 (NhanVien)
   ------------------------------------------------------------ */
INSERT INTO TaiKhoan
    (MaTaiKhoan, Username, PasswordHash, VaiTro, HoTen, GioiTinh, Email)
VALUES
    ('TK001', 'admin',
     CONVERT(CHAR(64), HASHBYTES('SHA2_256', 'admin123'), 2),
     'Admin', N'Nguyễn Văn Quản', 1, 'admin@nganhang.vn'),
    ('TK002', 'nhanvien',
     CONVERT(CHAR(64), HASHBYTES('SHA2_256', 'nhanvien123'), 2),
     'NhanVien', N'Dương Phương Hoa', 0, 'nhanvien@nganhang.vn');
GO

/* Kiem chung nhanh */
SELECT MaTaiKhoan, Username, VaiTro, HoTen, GioiTinh, Email FROM TaiKhoan;
GO
