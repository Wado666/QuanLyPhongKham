/* ================================================================
   CSDL: QuanLyPhongKham  (Hệ thống quản lý phòng khám và nhà thuốc)
   ================================================================ */

/* ================================================================
   1. TẠO CƠ SỞ DỮ LIỆU
   ================================================================ */
USE master;
GO
IF DB_ID(N'QuanLyPhongKham') IS NULL
    CREATE DATABASE QuanLyPhongKham COLLATE Vietnamese_CI_AS;
GO
USE QuanLyPhongKham;
GO

/* ================================================================
   2. XÓA BẢNG CŨ 
   ================================================================ */
DROP VIEW  IF EXISTS vw_TonKho;
DROP TABLE IF EXISTS XuatLo;
DROP TABLE IF EXISTS ChiTietHoaDon;
DROP TABLE IF EXISTS HoaDon;
DROP TABLE IF EXISTS ChiTietDonThuoc;
DROP TABLE IF EXISTS DonThuoc;
DROP TABLE IF EXISTS PhieuKham;
DROP TABLE IF EXISTS LoThuoc;
DROP TABLE IF EXISTS Thuoc;
DROP TABLE IF EXISTS NhaCungCap;
DROP TABLE IF EXISTS NhomThuoc;
DROP TABLE IF EXISTS DonViTinh;
DROP TABLE IF EXISTS BangGiaKham;
DROP TABLE IF EXISTS BenhNhan;
DROP TABLE IF EXISTS NguoiDung;
GO

/* ================================================================
   3. TẠO BẢNG (theo ERD PhongKham_ERD)
   ================================================================ */

-- Tài khoản đăng nhập. Mật khẩu lưu mã băm SHA-256 (64 ký tự hex
CREATE TABLE NguoiDung (
    TenDangNhap  VARCHAR(30)   NOT NULL,
    MatKhauHash  CHAR(64)      NOT NULL,
    HoTen        NVARCHAR(100) NOT NULL,
    VaiTro       NVARCHAR(20)  NOT NULL,
    CONSTRAINT PK_NguoiDung PRIMARY KEY (TenDangNhap),
    CONSTRAINT CK_NguoiDung_VaiTro CHECK (VaiTro IN (N'Quản trị viên', N'Lễ tân', N'Bác sĩ', N'Dược sĩ'))
);

CREATE TABLE BenhNhan (
    MaBN      CHAR(5)       NOT NULL,
    HoTen     NVARCHAR(100) NOT NULL,
    NgaySinh  DATE          NOT NULL,
    GioiTinh  NVARCHAR(5)   NOT NULL,
    DiaChi    NVARCHAR(200) NULL,
    SDT       CHAR(10)      NOT NULL,
    CONSTRAINT PK_BenhNhan PRIMARY KEY (MaBN),
    CONSTRAINT UQ_BenhNhan_SDT UNIQUE (SDT),
    CONSTRAINT CK_BenhNhan_GioiTinh CHECK (GioiTinh IN (N'Nam', N'Nữ', N'Khác')),
    CONSTRAINT CK_BenhNhan_SDT CHECK (LEN(SDT) = 10 AND SDT LIKE '0%')
);

CREATE TABLE BangGiaKham (
    MaGia       CHAR(4)       NOT NULL,
    TenDichVu   NVARCHAR(100) NOT NULL,
    GiaKham     DECIMAL(12,0) NOT NULL,
    CONSTRAINT PK_BangGiaKham PRIMARY KEY (MaGia),
    CONSTRAINT CK_BangGiaKham_Gia CHECK (GiaKham >= 0)
);

CREATE TABLE NhomThuoc (
    MaNhom   CHAR(4)       NOT NULL,
    TenNhom  NVARCHAR(100) NOT NULL,
    CONSTRAINT PK_NhomThuoc PRIMARY KEY (MaNhom)
);

CREATE TABLE DonViTinh (
    MaDVT   CHAR(4)      NOT NULL,
    TenDVT  NVARCHAR(30) NOT NULL,
    CONSTRAINT PK_DonViTinh PRIMARY KEY (MaDVT)
);

CREATE TABLE NhaCungCap (
    MaNCC   CHAR(4)       NOT NULL,
    TenNCC  NVARCHAR(100) NOT NULL,
    SDT     CHAR(10)      NULL,
    DiaChi  NVARCHAR(200) NULL,
    CONSTRAINT PK_NhaCungCap PRIMARY KEY (MaNCC)
);

CREATE TABLE Thuoc (
    MaThuoc   CHAR(4)       NOT NULL,
    TenThuoc  NVARCHAR(100) NOT NULL,
    HamLuong  NVARCHAR(30)  NULL,
    GiaBan    DECIMAL(12,0) NOT NULL,
    MaNhom    CHAR(4)       NOT NULL,
    MaDVT     CHAR(4)       NOT NULL,
    CONSTRAINT PK_Thuoc PRIMARY KEY (MaThuoc),
    CONSTRAINT CK_Thuoc_GiaBan CHECK (GiaBan >= 0),
    CONSTRAINT FK_Thuoc_NhomThuoc FOREIGN KEY (MaNhom) REFERENCES NhomThuoc (MaNhom),
    CONSTRAINT FK_Thuoc_DonViTinh FOREIGN KEY (MaDVT)  REFERENCES DonViTinh (MaDVT)
);

CREATE TABLE LoThuoc (
    MaLo        CHAR(4) NOT NULL,
    MaThuoc     CHAR(4) NOT NULL,
    MaNCC       CHAR(4) NOT NULL,
    NgayNhap    DATE    NOT NULL,
    HanDung     DATE    NOT NULL,
    SoLuongTon  INT     NOT NULL,
    CONSTRAINT PK_LoThuoc PRIMARY KEY (MaLo),
    CONSTRAINT CK_LoThuoc_Ton CHECK (SoLuongTon >= 0),
    CONSTRAINT CK_LoThuoc_HanDung CHECK (HanDung > NgayNhap),
    CONSTRAINT FK_LoThuoc_Thuoc      FOREIGN KEY (MaThuoc) REFERENCES Thuoc (MaThuoc),
    CONSTRAINT FK_LoThuoc_NhaCungCap FOREIGN KEY (MaNCC)   REFERENCES NhaCungCap (MaNCC)
);

-- Phiếu khám: bác sĩ khám (TenDangNhap) cho một bệnh nhân. DaThuPhi: lễ tân đã thu phí khám chưa.
CREATE TABLE PhieuKham (
    MaPK         CHAR(5)       NOT NULL,
    MaBN         CHAR(5)       NOT NULL,
    TenDangNhap  VARCHAR(30)   NOT NULL,
    MaGia        CHAR(4)       NULL,
    NgayKham     DATE          NOT NULL,
    TrieuChung   NVARCHAR(200) NULL,
    ChanDoan     NVARCHAR(200) NULL,
    TrangThai    NVARCHAR(20)  NOT NULL DEFAULT N'Đang khám',
    DaThuPhi     BIT           NOT NULL DEFAULT 0,
    CONSTRAINT PK_PhieuKham PRIMARY KEY (MaPK),
    CONSTRAINT CK_PhieuKham_TrangThai CHECK (TrangThai IN (N'Đang khám', N'Hoàn tất', N'Đã hủy')),
    CONSTRAINT FK_PhieuKham_BenhNhan   FOREIGN KEY (MaBN)        REFERENCES BenhNhan (MaBN),
    CONSTRAINT FK_PhieuKham_NguoiDung  FOREIGN KEY (TenDangNhap) REFERENCES NguoiDung (TenDangNhap),
    CONSTRAINT FK_PhieuKham_BangGia    FOREIGN KEY (MaGia)       REFERENCES BangGiaKham (MaGia)
);

-- Một phiếu khám có tối đa 1 đơn thuốc (0..1): UNIQUE trên MaPK
CREATE TABLE DonThuoc (
    MaDon      CHAR(5)      NOT NULL,
    MaPK       CHAR(5)      NOT NULL,
    NgayKe     DATE         NOT NULL,
    TrangThai  NVARCHAR(20) NOT NULL DEFAULT N'Chờ cấp',
    CONSTRAINT PK_DonThuoc PRIMARY KEY (MaDon),
    CONSTRAINT UQ_DonThuoc_MaPK UNIQUE (MaPK),
    CONSTRAINT CK_DonThuoc_TrangThai CHECK (TrangThai IN (N'Chờ cấp', N'Đã cấp')),
    CONSTRAINT FK_DonThuoc_PhieuKham FOREIGN KEY (MaPK) REFERENCES PhieuKham (MaPK)
);

-- Composition với DonThuoc: xóa đơn thì xóa luôn các dòng chi tiết
CREATE TABLE ChiTietDonThuoc (
    MaDon     CHAR(5)       NOT NULL,
    MaThuoc   CHAR(4)       NOT NULL,
    SoLuong   INT           NOT NULL,
    LieuDung  NVARCHAR(100) NULL,
    CONSTRAINT PK_ChiTietDonThuoc PRIMARY KEY (MaDon, MaThuoc),
    CONSTRAINT CK_ChiTietDonThuoc_SL CHECK (SoLuong > 0),
    CONSTRAINT FK_CTDT_DonThuoc FOREIGN KEY (MaDon)   REFERENCES DonThuoc (MaDon) ON DELETE CASCADE,
    CONSTRAINT FK_CTDT_Thuoc    FOREIGN KEY (MaThuoc) REFERENCES Thuoc (MaThuoc)
);

-- Hóa đơn bán thuốc do dược sĩ lập (TenDangNhap)
CREATE TABLE HoaDon (
    MaHD         CHAR(5)       NOT NULL,
    TenDangNhap  VARCHAR(30)   NOT NULL,
    NgayLap      DATE          NOT NULL,
    TongTien     DECIMAL(12,0) NOT NULL DEFAULT 0,
    LoaiBan      NVARCHAR(20)  NOT NULL,
    CONSTRAINT PK_HoaDon PRIMARY KEY (MaHD),
    CONSTRAINT CK_HoaDon_LoaiBan CHECK (LoaiBan IN (N'Theo đơn', N'Bán lẻ')),
    CONSTRAINT CK_HoaDon_TongTien CHECK (TongTien >= 0),
    CONSTRAINT FK_HoaDon_NguoiDung FOREIGN KEY (TenDangNhap) REFERENCES NguoiDung (TenDangNhap)
);

-- Composition với HoaDon
CREATE TABLE ChiTietHoaDon (
    MaHD     CHAR(5)       NOT NULL,
    MaThuoc  CHAR(4)       NOT NULL,
    SoLuong  INT           NOT NULL,
    DonGia   DECIMAL(12,0) NOT NULL,
    CONSTRAINT PK_ChiTietHoaDon PRIMARY KEY (MaHD, MaThuoc),
    CONSTRAINT CK_ChiTietHoaDon_SL  CHECK (SoLuong > 0),
    CONSTRAINT CK_ChiTietHoaDon_Gia CHECK (DonGia >= 0),
    CONSTRAINT FK_CTHD_HoaDon FOREIGN KEY (MaHD)    REFERENCES HoaDon (MaHD) ON DELETE CASCADE,
    CONSTRAINT FK_CTHD_Thuoc  FOREIGN KEY (MaThuoc) REFERENCES Thuoc (MaThuoc)
);
GO

/* ================================================================
   4. NHẬP DỮ LIỆU MẪU (khớp dữ liệu mẫu trong app C#)
   ================================================================ */

-- Mật khẩu của cả 4 tài khoản là 123456 (SHA-256)
INSERT INTO NguoiDung (TenDangNhap, MatKhauHash, HoTen, VaiTro) VALUES
('admin',  '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Nguyễn Quản Trị', N'Quản trị viên'),
('letan',  '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Trần Lễ Tân',     N'Lễ tân'),
('bacsi',  '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Lê Bác Sĩ',       N'Bác sĩ'),
('duocsi', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Phạm Dược Sĩ',    N'Dược sĩ');

INSERT INTO BenhNhan (MaBN, HoTen, NgaySinh, GioiTinh, DiaChi, SDT) VALUES
('BN001', N'Nguyễn Văn An',  '1990-03-12', N'Nam', N'12 Lê Văn Việt, TP. Thủ Đức',  '0901234567'),
('BN002', N'Trần Thị Bình',  '1985-07-25', N'Nữ',  N'45 Võ Văn Ngân, TP. Thủ Đức',  '0912345678'),
('BN003', N'Lê Hoàng Cường', '2001-11-02', N'Nam', N'8 Đặng Văn Bi, TP. Thủ Đức',    '0933456789'),
('BN004', N'Phạm Thị Dung',  '1978-01-30', N'Nữ',  N'230 Kha Vạn Cân, TP. Thủ Đức', '0944567890'),
('BN005', N'Hoàng Văn Em',   '2015-05-18', N'Nam', N'67 Phạm Văn Đồng, TP. Thủ Đức', '0955678901'),
('BN006', N'Đặng Thu Hà',    '1995-09-09', N'Nữ',  N'19 Tô Ngọc Vân, TP. Thủ Đức',  '0966789012');

INSERT INTO BangGiaKham (MaGia, TenDichVu, GiaKham) VALUES
('G001', N'Khám tổng quát',   150000),
('G002', N'Khám chuyên khoa', 250000),
('G003', N'Tái khám',          80000);

INSERT INTO NhomThuoc (MaNhom, TenNhom) VALUES
('NH01', N'Giảm đau - hạ sốt'),
('NH02', N'Kháng sinh'),
('NH03', N'Kháng histamin'),
('NH04', N'Vitamin và khoáng chất'),
('NH05', N'Bù nước - điện giải');

INSERT INTO DonViTinh (MaDVT, TenDVT) VALUES
('DV01', N'Viên'),
('DV02', N'Gói'),
('DV03', N'Chai');

INSERT INTO NhaCungCap (MaNCC, TenNCC, SDT, DiaChi) VALUES
('NC01', N'Công ty Dược phẩm Hậu Giang', '0283111222', N'288 Bis Nguyễn Văn Cừ, TP.HCM'),
('NC02', N'Công ty Dược Imexpharm',      '0277333444', N'04 Đường 30/4, Đồng Tháp'),
('NC03', N'Công ty Dược phẩm OPC',       '0283555666', N'1017 Hồng Bàng, TP.HCM');

INSERT INTO Thuoc (MaThuoc, TenThuoc, HamLuong, GiaBan, MaNhom, MaDVT) VALUES
('T001', N'Paracetamol', N'500mg', 1000, 'NH01', 'DV01'),
('T002', N'Amoxicillin', N'500mg', 3500, 'NH02', 'DV01'),
('T003', N'Loratadine',  N'10mg',  2500, 'NH03', 'DV01'),
('T004', N'Vitamin C',   N'500mg', 1500, 'NH04', 'DV01'),
('T005', N'Oresol',      NULL,     3000, 'NH05', 'DV02');

-- Tồn kho khớp báo cáo "Tồn kho hiện tại": Amoxicillin còn 25 và Loratadine còn 18 (sắp hết hàng)
INSERT INTO LoThuoc (MaLo, MaThuoc, MaNCC, NgayNhap, HanDung, SoLuongTon) VALUES
('L001', 'T001', 'NC01', '2026-06-10', '2027-12-31', 800),
('L014', 'T002', 'NC02', '2026-08-15', '2027-08-31',  25),
('L022', 'T003', 'NC03', '2026-09-01', '2027-05-31',  18),
('L030', 'T004', 'NC01', '2025-12-20', '2027-06-30', 400),
('L041', 'T005', 'NC03', '2025-12-05', '2027-06-30', 150);

INSERT INTO PhieuKham (MaPK, MaBN, TenDangNhap, MaGia, NgayKham, TrieuChung, ChanDoan, TrangThai, DaThuPhi) VALUES
('PK001', 'BN001', 'bacsi', 'G001', '2026-11-20', N'Sốt, đau họng',      N'Viêm họng cấp',     N'Hoàn tất', 1),
('PK002', 'BN002', 'bacsi', 'G001', '2026-11-21', N'Nghẹt mũi, hắt hơi',  N'Viêm mũi dị ứng',   N'Hoàn tất', 1),
('PK003', 'BN003', 'bacsi', 'G001', '2026-11-22', N'Đau bụng, tiêu chảy', N'Rối loạn tiêu hóa', N'Hoàn tất', 1),
('PK004', 'BN001', 'bacsi', 'G003', '2026-09-05', N'Ho kéo dài',         N'Viêm phế quản',     N'Hoàn tất', 1),
('PK005', 'BN004', 'bacsi', 'G001', '2026-11-23', N'Mệt mỏi, chóng mặt',  N'Thiếu vitamin',     N'Hoàn tất', 1),
('PK006', 'BN002', 'bacsi', NULL,   '2026-08-14', N'Đau đầu',             NULL,                 N'Đã hủy',   0);

-- DT001 đến DT003 đang chờ cấp (DT002 cố ý thiếu Amoxicillin: cần 30, tồn 25); DT004 đã cấp
INSERT INTO DonThuoc (MaDon, MaPK, NgayKe, TrangThai) VALUES
('DT001', 'PK001', '2026-11-20', N'Chờ cấp'),
('DT002', 'PK002', '2026-11-21', N'Chờ cấp'),
('DT003', 'PK003', '2026-11-22', N'Chờ cấp'),
('DT004', 'PK004', '2026-09-05', N'Đã cấp');

INSERT INTO ChiTietDonThuoc (MaDon, MaThuoc, SoLuong, LieuDung) VALUES
('DT001', 'T001', 20, N'2 viên/lần, ngày 3 lần'),
('DT001', 'T004', 10, N'1 viên/ngày'),
('DT002', 'T002', 30, N'2 viên/lần, ngày 3 lần'),
('DT002', 'T003', 10, N'1 viên/ngày'),
('DT002', 'T005',  5, N'Pha 1 gói/lần khi cần'),
('DT003', 'T005', 10, N'Pha 1 gói sau mỗi lần tiêu chảy'),
('DT003', 'T001', 10, N'1 viên/lần khi đau'),
('DT004', 'T001', 15, N'1 viên/lần, ngày 3 lần');

INSERT INTO HoaDon (MaHD, TenDangNhap, NgayLap, TongTien, LoaiBan) VALUES
('HD001', 'duocsi', '2026-09-05', 15000, N'Theo đơn'),
('HD002', 'duocsi', '2026-11-21', 16500, N'Bán lẻ'),
('HD003', 'duocsi', '2026-11-22', 10000, N'Bán lẻ'),
('HD004', 'duocsi', '2026-11-23', 18500, N'Bán lẻ');

INSERT INTO ChiTietHoaDon (MaHD, MaThuoc, SoLuong, DonGia) VALUES
('HD001', 'T001', 15, 1000),
('HD002', 'T004',  5, 1500),
('HD002', 'T005',  3, 3000),
('HD003', 'T001', 10, 1000),
('HD004', 'T003',  5, 2500),
('HD004', 'T005',  2, 3000);
GO

/* ================================================================
   5. VIEW TỒN KHO (dùng cho báo cáo "Tồn kho hiện tại")
   ================================================================ */
CREATE VIEW vw_TonKho AS
SELECT  t.TenThuoc + ISNULL(N' ' + t.HamLuong, N'') AS Thuoc,
        l.MaLo        AS Lo,
        l.SoLuongTon  AS Ton,
        l.HanDung,
        CASE WHEN l.HanDung < CAST(GETDATE() AS DATE)                    THEN N'Đã hết hạn'
             WHEN l.HanDung <= DATEADD(DAY, 30, CAST(GETDATE() AS DATE)) THEN N'Sắp hết hạn'
             WHEN l.SoLuongTon < 50                                      THEN N'Sắp hết hàng'
             ELSE N'' END AS CanhBao
FROM    LoThuoc l
JOIN    Thuoc   t ON t.MaThuoc = l.MaThuoc;
GO
