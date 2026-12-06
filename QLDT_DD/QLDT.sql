CREATE DATABASE QuanLyDaoTaoDiemDanh;
GO

USE QuanLyDaoTaoDiemDanh;
GO

-- 1. Bảng vai trò
CREATE TABLE VaiTro (
    MaVaiTro INT IDENTITY(1,1) PRIMARY KEY,
    TenVaiTro NVARCHAR(50) NOT NULL UNIQUE
);

-- 2. Bảng người dùng
CREATE TABLE NguoiDung (
    MaNguoiDung INT IDENTITY(1,1) PRIMARY KEY,
    MaVaiTro INT NOT NULL,
    HoTen NVARCHAR(100) NOT NULL,
    Email VARCHAR(100) NOT NULL UNIQUE,
    MatKhau VARCHAR(255) NOT NULL,
    SoDienThoai VARCHAR(15),
    TrangThai NVARCHAR(30) DEFAULT N'HoatDong',

    FOREIGN KEY (MaVaiTro)
        REFERENCES VaiTro(MaVaiTro)
);

-- 3. Bảng môn học
CREATE TABLE MonHoc (
    MaMonHoc INT IDENTITY(1,1) PRIMARY KEY,
    MaMon VARCHAR(20) NOT NULL UNIQUE,
    TenMon NVARCHAR(100) NOT NULL,
    SoTinChi INT NOT NULL CHECK (SoTinChi > 0)
);

-- 4. Bảng năm học
CREATE TABLE NamHoc (
    MaNamHoc INT IDENTITY(1,1) PRIMARY KEY,
    TenNamHoc NVARCHAR(20) NOT NULL UNIQUE
);

-- 5. Bảng học kỳ
CREATE TABLE HocKy (
    MaHocKy INT IDENTITY(1,1) PRIMARY KEY,
    MaNamHoc INT NOT NULL,
    TenHocKy NVARCHAR(50) NOT NULL,
    NgayBatDau DATE,
    NgayKetThuc DATE,

    FOREIGN KEY (MaNamHoc)
        REFERENCES NamHoc(MaNamHoc)
);

-- 6. Bảng khóa học
CREATE TABLE KhoaHoc (
    MaKhoaHoc INT IDENTITY(1,1) PRIMARY KEY,
    TenKhoaHoc NVARCHAR(100) NOT NULL,
    NamBatDau INT,
    NamKetThuc INT
);

-- 7. Bảng phân công cố vấn học tập
CREATE TABLE PhanCongCoVan (
    MaPhanCong INT IDENTITY(1,1) PRIMARY KEY,
    MaCoVan INT NOT NULL,
    MaKhoaHoc INT NOT NULL,

    FOREIGN KEY (MaCoVan) REFERENCES NguoiDung(MaNguoiDung),
    FOREIGN KEY (MaKhoaHoc) REFERENCES KhoaHoc(MaKhoaHoc)
);

-- 8. Bảng lớp học phần
CREATE TABLE LopHocPhan (
    MaLopHocPhan INT IDENTITY(1,1) PRIMARY KEY,
    MaLop VARCHAR(20) NOT NULL UNIQUE,
    MaMonHoc INT NOT NULL,
    MaHocKy INT NOT NULL,
    MaGiangVien INT NOT NULL,
    MaKhoaHoc INT,
    SiSoToiDa INT DEFAULT 50,
    TrangThai NVARCHAR(30) DEFAULT N'DangMo',

    FOREIGN KEY (MaMonHoc) REFERENCES MonHoc(MaMonHoc),
    FOREIGN KEY (MaHocKy) REFERENCES HocKy(MaHocKy),
    FOREIGN KEY (MaGiangVien) REFERENCES NguoiDung(MaNguoiDung),
    FOREIGN KEY (MaKhoaHoc) REFERENCES KhoaHoc(MaKhoaHoc)
);

-- 9. Bảng đăng ký học phần
CREATE TABLE DangKyHocPhan (
    MaDangKy INT IDENTITY(1,1) PRIMARY KEY,
    MaLopHocPhan INT NOT NULL,
    MaSinhVien INT NOT NULL,
    NgayDangKy DATETIME DEFAULT GETDATE(),
    TrangThai NVARCHAR(30) DEFAULT N'DaDangKy',

    FOREIGN KEY (MaLopHocPhan)
        REFERENCES LopHocPhan(MaLopHocPhan),

    FOREIGN KEY (MaSinhVien)
        REFERENCES NguoiDung(MaNguoiDung),

    UNIQUE (MaLopHocPhan, MaSinhVien)
);

-- 10. Bảng lịch học và lịch thi
CREATE TABLE LichHocThi (
    MaLich INT IDENTITY(1,1) PRIMARY KEY,
    MaLopHocPhan INT NOT NULL,
    LoaiLich NVARCHAR(20) NOT NULL,
    NgayHocThi DATE NOT NULL,
    GioBatDau TIME NOT NULL,
    GioKetThuc TIME NOT NULL,
    Phong NVARCHAR(50),

    FOREIGN KEY (MaLopHocPhan)
        REFERENCES LopHocPhan(MaLopHocPhan)
);

-- 11. Bảng buổi điểm danh
CREATE TABLE BuoiDiemDanh (
    MaBuoi INT IDENTITY(1,1) PRIMARY KEY,
    MaLopHocPhan INT NOT NULL,
    NgayDiemDanh DATE NOT NULL,
    SoThuTuBuoi INT NOT NULL,

    FOREIGN KEY (MaLopHocPhan)
        REFERENCES LopHocPhan(MaLopHocPhan)
);

-- 12. Bảng chi tiết điểm danh
CREATE TABLE ChiTietDiemDanh (
    MaChiTiet INT IDENTITY(1,1) PRIMARY KEY,
    MaBuoi INT NOT NULL,
    MaSinhVien INT NOT NULL,
    TrangThai NVARCHAR(20) NOT NULL,
    GhiChu NVARCHAR(255),

    FOREIGN KEY (MaBuoi) REFERENCES BuoiDiemDanh(MaBuoi),
    FOREIGN KEY (MaSinhVien) REFERENCES NguoiDung(MaNguoiDung)
);

-- 13. Bảng thành phần điểm
CREATE TABLE ThanhPhanDiem (
    MaThanhPhan INT IDENTITY(1,1) PRIMARY KEY,
    MaLopHocPhan INT NOT NULL,
    TenThanhPhan NVARCHAR(100) NOT NULL,
    TrongSo DECIMAL(5,2) NOT NULL,

    FOREIGN KEY (MaLopHocPhan)
        REFERENCES LopHocPhan(MaLopHocPhan)
);

-- 14. Bảng điểm
CREATE TABLE Diem (
    MaDiem INT IDENTITY(1,1) PRIMARY KEY,
    MaDangKy INT NOT NULL,
    MaThanhPhan INT NOT NULL,
    DiemSo DECIMAL(4,2),
    NgayCapNhat DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (MaDangKy) REFERENCES DangKyHocPhan(MaDangKy),
    FOREIGN KEY (MaThanhPhan) REFERENCES ThanhPhanDiem(MaThanhPhan)
);

-- 15. Bảng phúc khảo
CREATE TABLE PhucKhao (
    MaPhucKhao INT IDENTITY(1,1) PRIMARY KEY,
    MaDiem INT NOT NULL,
    MaSinhVien INT NOT NULL,
    LyDo NVARCHAR(500) NOT NULL,
    NgayGui DATETIME DEFAULT GETDATE(),
    PhanHoi NVARCHAR(500),
    TrangThai NVARCHAR(30) DEFAULT N'ChoXuLy',
    NguoiXuLy INT,

    FOREIGN KEY (MaDiem) REFERENCES Diem(MaDiem),
    FOREIGN KEY (MaSinhVien) REFERENCES NguoiDung(MaNguoiDung),
    FOREIGN KEY (NguoiXuLy) REFERENCES NguoiDung(MaNguoiDung)
);

-- 16. Bảng thông báo
CREATE TABLE ThongBao (
    MaThongBao INT IDENTITY(1,1) PRIMARY KEY,
    MaNguoiDung INT NOT NULL,
    TieuDe NVARCHAR(200) NOT NULL,
    NoiDung NVARCHAR(1000),
    NgayTao DATETIME DEFAULT GETDATE(),
    DaDoc BIT DEFAULT 0,

    FOREIGN KEY (MaNguoiDung)
        REFERENCES NguoiDung(MaNguoiDung)
);

-- 17. Bảng lịch sử thao tác
CREATE TABLE LichSuThaoTac (
    MaLichSu INT IDENTITY(1,1) PRIMARY KEY,
    MaNguoiDung INT,
    HanhDong NVARCHAR(50) NOT NULL,
    TenBang NVARCHAR(100),
    MaBanGhi INT,
    DuLieuCu NVARCHAR(MAX),
    DuLieuMoi NVARCHAR(MAX),
    ThoiGian DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (MaNguoiDung)
        REFERENCES NguoiDung(MaNguoiDung)
);
GO