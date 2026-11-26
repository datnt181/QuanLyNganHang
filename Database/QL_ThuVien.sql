/* ============================================================
   QL_ThuVien - Quan ly thu vien mini (muon tra sach)
   Script tao CSDL chay duoc NHIEU LAN lien tiep:
   neu CSDL da ton tai thi xoa roi tao lai.
   Chuoi tieng Viet dung NVARCHAR va tien to N'...'.
   ============================================================ */

USE master;
GO

IF DB_ID(N'QL_ThuVien') IS NOT NULL
BEGIN
    ALTER DATABASE QL_ThuVien SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QL_ThuVien;
END
GO

CREATE DATABASE QL_ThuVien;
GO

USE QL_ThuVien;
GO

/* ------------------------------------------------------------
   Bang TaiKhoan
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
   Bang Sach
   ------------------------------------------------------------ */
CREATE TABLE Sach
(
    MaSach     CHAR(4)       NOT NULL,
    TenSach    NVARCHAR(100) NOT NULL,
    TacGia     NVARCHAR(100) NOT NULL,
    TheLoai    VARCHAR(10)   NOT NULL,
    NamXB      INT           NOT NULL,
    SoLuong    INT           NOT NULL,
    SoLuongCon INT           NOT NULL,

    CONSTRAINT PK_Sach PRIMARY KEY (MaSach),

    CONSTRAINT CK_Sach_MaSach
        CHECK (MaSach LIKE 'S[0-9][0-9][0-9]'),
    CONSTRAINT CK_Sach_TheLoai
        CHECK (TheLoai IN ('GiaoTrinh', 'ThamKhao', 'VanHoc', 'KhoaHoc')),
    CONSTRAINT CK_Sach_NamXB
        CHECK (NamXB BETWEEN 1900 AND YEAR(GETDATE())),
    CONSTRAINT CK_Sach_SoLuong
        CHECK (SoLuong >= 1),
    CONSTRAINT CK_Sach_SoLuongCon
        CHECK (SoLuongCon BETWEEN 0 AND SoLuong)
);
GO

/* ------------------------------------------------------------
   Bang PhieuMuon
   HanTra la cot tinh = NgayMuon + 14 ngay.
   MaPhieu dang PM + yyyyMMdd + '-' + 3 chu so (PM20261020-001).
   ------------------------------------------------------------ */
CREATE TABLE PhieuMuon
(
    MaPhieu   CHAR(14)      NOT NULL,
    MaSach    CHAR(4)       NOT NULL,
    MaThe     CHAR(8)       NOT NULL,
    TenBanDoc NVARCHAR(50)  NOT NULL,
    NgayMuon  DATE          NOT NULL,
    HanTra    AS DATEADD(DAY, 14, NgayMuon),
    NgayTra   DATE          NULL,
    TienPhat  DECIMAL(12,0) NOT NULL
        CONSTRAINT DF_PhieuMuon_TienPhat DEFAULT 0,

    CONSTRAINT PK_PhieuMuon PRIMARY KEY (MaPhieu),
    CONSTRAINT FK_PhieuMuon_Sach
        FOREIGN KEY (MaSach) REFERENCES Sach(MaSach),

    CONSTRAINT CK_PhieuMuon_MaPhieu
        CHECK (MaPhieu LIKE
            'PM[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]-[0-9][0-9][0-9]'),
    CONSTRAINT CK_PhieuMuon_MaThe
        CHECK (MaThe NOT LIKE '%[^0-9]%' AND LEN(MaThe) = 8),
    CONSTRAINT CK_PhieuMuon_NgayTra
        CHECK (NgayTra IS NULL OR NgayTra >= NgayMuon),
    CONSTRAINT CK_PhieuMuon_TienPhat
        CHECK (TienPhat BETWEEN 0 AND 200000)
);
GO

/* ------------------------------------------------------------
   Du lieu mau - TaiKhoan
   Mat khau luu duoi dang bam SHA-256 (64 ky tu hex IN HOA).
   ------------------------------------------------------------ */
INSERT INTO TaiKhoan
    (MaTaiKhoan, Username, PasswordHash, VaiTro, HoTen, GioiTinh, Email)
VALUES
    ('TK001', 'admin',
     CONVERT(CHAR(64), HASHBYTES('SHA2_256', 'admin123'), 2),
     'Admin', N'Nguyễn Văn Quản', 1, 'admin@thuvien.edu.vn'),
    ('TK002', 'thuthu01',
     CONVERT(CHAR(64), HASHBYTES('SHA2_256', 'thuthu123'), 2),
     'NhanVien', N'Dương Phương Hoa', 0, 'thuthu01@thuvien.edu.vn');
GO

/* ------------------------------------------------------------
   Du lieu mau - Sach (8 dau sach, du 4 the loai).
   SoLuongCon = SoLuong - so phieu chua tra cua sach do.
   S005 het ban (SoLuongCon = 0).
   ------------------------------------------------------------ */
INSERT INTO Sach
    (MaSach, TenSach, TacGia, TheLoai, NamXB, SoLuong, SoLuongCon)
VALUES
    ('S001', N'Lập trình C# căn bản',       N'Nguyễn Văn A',       'GiaoTrinh', 2022, 10,  9),
    ('S002', N'Cơ sở dữ liệu SQL Server',   N'Trần Văn B',         'GiaoTrinh', 2023,  8,  7),
    ('S003', N'Lập trình hướng đối tượng',  N'Lê Văn C',           'GiaoTrinh', 2021, 12, 11),
    ('S004', N'Tin học đại cương',          N'Phạm Văn D',         'ThamKhao',  2020,  6,  5),
    ('S005', N'Đắc Nhân Tâm',               N'Dale Carnegie',      'VanHoc',    2019,  5,  0),
    ('S006', N'Nhà Giả Kim',                N'Paulo Coelho',       'VanHoc',    2020,  7,  7),
    ('S007', N'Vũ trụ trong lòng bàn tay',  N'Trịnh Xuân Thuận',   'KhoaHoc',   2022,  4,  4),
    ('S008', N'Khoa học máy tính cơ bản',   N'Nguyễn Văn E',       'KhoaHoc',   2024,  9,  9);
GO

/* ------------------------------------------------------------
   Du lieu mau - PhieuMuon
   - The 22010456 dang giu 3 cuon chua tra: S001, S002, S003.
   - Co phieu qua han chua tra (NgayMuon 2026-10-01 / 2026-08-01).
   - Co phieu da tra (PM20260901-001).
   ------------------------------------------------------------ */
INSERT INTO PhieuMuon
    (MaPhieu, MaSach, MaThe, TenBanDoc, NgayMuon, NgayTra, TienPhat)
VALUES
    -- The 22010456 giu 3 cuon chua tra (3 dau sach khac nhau)
    ('PM20261001-001', 'S001', '22010456', N'Nguyễn Tuấn Đạt', '2026-10-01', NULL, 0),
    ('PM20261001-002', 'S002', '22010456', N'Nguyễn Tuấn Đạt', '2026-10-01', NULL, 0),
    ('PM20261001-003', 'S003', '22010456', N'Nguyễn Tuấn Đạt', '2026-10-01', NULL, 0),

    -- Phieu dang muon khac
    ('PM20261020-001', 'S004', '22010457', N'Trần Văn Minh',   '2026-10-20', NULL, 0),

    -- S005 het ban: 5 phieu chua tra
    ('PM20260801-001', 'S005', '22010458', N'Lê Thị Hoa',      '2026-08-01', NULL, 0),
    ('PM20261001-004', 'S005', '22010460', N'Phạm Văn Nam',    '2026-10-01', NULL, 0),
    ('PM20261001-005', 'S005', '22010461', N'Hoàng Thị Lan',   '2026-10-01', NULL, 0),
    ('PM20261001-006', 'S005', '22010462', N'Đỗ Văn Hùng',     '2026-10-01', NULL, 0),
    ('PM20261001-007', 'S005', '22010463', N'Vũ Thị Mai',      '2026-10-01', NULL, 0),

    -- Phieu da tra (tra dung han, khong phat)
    ('PM20260901-001', 'S001', '22010471', N'Nguyễn Văn An',   '2026-09-01', '2026-09-10', 0);
GO

/* ------------------------------------------------------------
   Kiem chung nhanh
   ------------------------------------------------------------ */
SELECT COUNT(*) AS SoTaiKhoan FROM TaiKhoan;
SELECT COUNT(*) AS SoSach     FROM Sach;
SELECT COUNT(*) AS SoPhieu    FROM PhieuMuon;
GO

SELECT
    PM.MaPhieu, PM.MaSach, S.TenSach, PM.MaThe, PM.TenBanDoc,
    PM.NgayMuon, PM.HanTra, PM.NgayTra, PM.TienPhat
FROM PhieuMuon PM
INNER JOIN Sach S ON PM.MaSach = S.MaSach
ORDER BY PM.NgayMuon DESC;
GO

/* ============================================================
   KIEM CHUNG RANG BUOC (chay thu de chup anh loi - mac dinh
   da duoc comment de script chay sach). Bo dau /* */ de thu.
   ============================================================ */
/*
-- 1) Ma sach sai dang (s01) -> loi CK_Sach_MaSach
INSERT INTO Sach (MaSach, TenSach, TacGia, TheLoai, NamXB, SoLuong, SoLuongCon)
VALUES ('s01', N'Sai ma', N'Tac gia', 'VanHoc', 2020, 3, 3);

-- 2) Nam xuat ban 2030 -> loi CK_Sach_NamXB
INSERT INTO Sach (MaSach, TenSach, TacGia, TheLoai, NamXB, SoLuong, SoLuongCon)
VALUES ('S099', N'Sai nam', N'Tac gia', 'VanHoc', 2030, 3, 3);

-- 3) SoLuongCon > SoLuong -> loi CK_Sach_SoLuongCon
INSERT INTO Sach (MaSach, TenSach, TacGia, TheLoai, NamXB, SoLuong, SoLuongCon)
VALUES ('S098', N'Sai ton kho', N'Tac gia', 'VanHoc', 2020, 3, 9);

-- 4) Xoa sach dang co phieu muon -> loi khoa ngoai (547)
DELETE FROM Sach WHERE MaSach = 'S001';
*/
