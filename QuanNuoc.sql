
CREATE DATABASE QuanNuoc;
GO
USE QuanNuoc;
GO

CREATE TABLE NhanVien (
    MaNV INT IDENTITY(1,1) PRIMARY KEY,
    TenNV NVARCHAR(100),
    GioiTinh NVARCHAR(10),
    DienThoai VARCHAR(15),
    Email VARCHAR(100),
    ChucVu NVARCHAR(50)
);

CREATE TABLE TaiKhoan (
    MaTK INT IDENTITY(1,1) PRIMARY KEY,
    TenDangNhap VARCHAR(50) UNIQUE,
    MatKhau VARCHAR(100),
    VaiTro NVARCHAR(20), -- Admin / NhanVien
    MaNV INT
);

CREATE TABLE DanhMuc (
    MaDanhMuc INT IDENTITY(1,1) PRIMARY KEY,
    TenDanhMuc NVARCHAR(100)
);

CREATE TABLE Mon (
    MaMon INT IDENTITY(1,1) PRIMARY KEY,
    TenMon NVARCHAR(100),
    Gia DECIMAL(10,2),
    MaDanhMuc INT,
    HinhAnh VARCHAR(100),
    TrangThai BIT DEFAULT 1 -- 1 là đang bán, 0 là đã ngừng bán
);

CREATE TABLE HoaDon (
    MaHoaDon INT IDENTITY(1,1) PRIMARY KEY,
    MaNV INT,
    NgayLap DATETIME DEFAULT GETDATE(),
    TongTien FLOAT,
    TrangThai NVARCHAR(50), -- Chưa thanh toán / Đã thanh toán
    LoaiDon NVARCHAR(50),   -- Tại quầy / Mang đi
    SoThuTu INT             -- số order giống Highlands
);

CREATE TABLE ChiTietHoaDon (
    MaCTHD INT IDENTITY(1,1) PRIMARY KEY,
    MaHoaDon INT,
    MaMon INT,
    Gia DECIMAL(18,2),
    SoLuong INT,
    ThanhTien FLOAT
);

ALTER TABLE TaiKhoan
ADD CONSTRAINT FK_TaiKhoan_NhanVien
FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV);

ALTER TABLE Mon
ADD CONSTRAINT FK_Mon_DanhMuc
FOREIGN KEY (MaDanhMuc) REFERENCES DanhMuc(MaDanhMuc);

ALTER TABLE HoaDon
ADD CONSTRAINT FK_HoaDon_NhanVien
FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV);

ALTER TABLE ChiTietHoaDon
ADD CONSTRAINT FK_CTHD_HoaDon
FOREIGN KEY (MaHoaDon) REFERENCES HoaDon(MaHoaDon);

ALTER TABLE ChiTietHoaDon
ADD CONSTRAINT FK_CTHD_Mon
FOREIGN KEY (MaMon) REFERENCES Mon(MaMon);

INSERT INTO NhanVien (TenNV, GioiTinh, DienThoai, Email, ChucVu)
VALUES 
(N'Nguyễn Minh Tài', N'Nam', '0901234567', 'a@gmail.com', N'Quản lý'),
(N'Lê Lý Thái Kiệt', N'Nữ', '0902345678', 'b@gmail.com', N'Nhân viên'),
(N'Trần Nguyễn Gia Huy', N'Nam', '0123456789', 'c@gmail.com', N'Nhân viên'),
(N'Nguyễn Anh Đạt', N'Nam', '0987654321', 'd@gmail.com', N'Nhân viên'),
(N'Ngô Văn Thân', N'Nam', '0147258369', 'alo@gmail.com', N'Nhân viên'),
(N'Nguyễn Anh Khoa Vũ', N'Nam', '0963852741', 'e@gmail.com', N'Nhân viên');

INSERT INTO TaiKhoan (TenDangNhap, MatKhau, VaiTro, MaNV)
VALUES
('Teo', '123456', N'Admin', 1),
('KietLac', '123456', N'NhanVien', 2),
('Huy', '123456', N'NhanVien', 3),
('Dat', '123456', N'NhanVien', 4),
('Than', '123456', N'NhanVien', 5),
('Vu', '123456', N'NhanVien', 6);


INSERT INTO DanhMuc (TenDanhMuc)
VALUES
(N'Cà phê'),
(N'Trà sữa'),
(N'Nước ép');