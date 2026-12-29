USE QuanLyPhongKham;
GO

IF COL_LENGTH('HoaDon', 'TrangThai') IS NULL
BEGIN
    ALTER TABLE HoaDon
        ADD TrangThai NVARCHAR(20) NOT NULL
            CONSTRAINT DF_HoaDon_TrangThai DEFAULT N'Hoàn tất'
            CONSTRAINT CK_HoaDon_TrangThai CHECK (TrangThai IN (N'Hoàn tất', N'Đã hủy'));
END
GO

IF COL_LENGTH('NguoiDung', 'TrangThai') IS NULL
BEGIN
    ALTER TABLE NguoiDung
        ADD TrangThai BIT NOT NULL
            CONSTRAINT DF_NguoiDung_TrangThai DEFAULT 1;
END
GO

IF COL_LENGTH('NguoiDung', 'MatKhauHash') < 200
BEGIN
    ALTER TABLE NguoiDung
        ALTER COLUMN MatKhauHash VARCHAR(200) NOT NULL;
END
GO

IF OBJECT_ID('dbo.XuatLo', 'U') IS NULL
BEGIN
    CREATE TABLE XuatLo (
        MaHD     CHAR(5) NOT NULL,
        MaLo     CHAR(4) NOT NULL,
        SoLuong  INT     NOT NULL,
        CONSTRAINT PK_XuatLo PRIMARY KEY (MaHD, MaLo),
        CONSTRAINT CK_XuatLo_SL CHECK (SoLuong > 0),
        CONSTRAINT FK_XuatLo_HoaDon  FOREIGN KEY (MaHD) REFERENCES HoaDon (MaHD) ON DELETE CASCADE,
        CONSTRAINT FK_XuatLo_LoThuoc FOREIGN KEY (MaLo) REFERENCES LoThuoc (MaLo)
    );
END
GO

IF OBJECT_ID('dbo.NhatKyHoatDong', 'U') IS NULL
BEGIN
    CREATE TABLE NhatKyHoatDong (
        Id           INT           IDENTITY(1,1) NOT NULL,
        ThoiGian     DATETIME      NOT NULL CONSTRAINT DF_NhatKy_ThoiGian DEFAULT GETDATE(),
        TenDangNhap  VARCHAR(30)   NOT NULL,
        VaiTro       NVARCHAR(20)  NOT NULL,
        HanhDong     NVARCHAR(60)  NOT NULL,
        ChiTiet      NVARCHAR(300) NULL,
        CONSTRAINT PK_NhatKyHoatDong PRIMARY KEY (Id)
    );
END
GO
