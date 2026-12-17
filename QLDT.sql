USE master;
GO
ALTER TABLE NguoiDung
ADD MaKhoa INT NULL;

ALTER TABLE NguoiDung
ADD CONSTRAINT FK_NguoiDung_Khoa
FOREIGN KEY (MaKhoa)
REFERENCES Khoa(MaKhoa);
CREATE TABLE Khoa
(
    MaKhoa INT IDENTITY(1,1) PRIMARY KEY,
    TenKhoa NVARCHAR(100) NOT NULL UNIQUE
);
ALTER TABLE NguoiDung
ADD MaLop INT NULL;
ALTER TABLE NguoiDung
ADD CONSTRAINT FK_NguoiDung_Lop
FOREIGN KEY (MaLop)
REFERENCES Lop(MaLop);
CREATE TABLE Lop
(
    MaLop INT IDENTITY(1,1) PRIMARY KEY,
    TenLop NVARCHAR(100) NOT NULL UNIQUE,
    MaKhoaHoc INT NOT NULL,

    CONSTRAINT FK_Lop_KhoaHoc
    FOREIGN KEY (MaKhoaHoc)
    REFERENCES KhoaHoc(MaKhoaHoc)
);
-- 1. Bổ sung MaKhoa vào bảng Lop
ALTER TABLE Lop
ADD MaKhoa INT NULL;

-- 2. Tạo khóa ngoại Lop -> Khoa
ALTER TABLE Lop
ADD CONSTRAINT FK_Lop_Khoa
FOREIGN KEY (MaKhoa)
REFERENCES Khoa(MaKhoa);

INSERT INTO Lop (TenLop, MaKhoaHoc)
VALUES
(N'Công nghệ thông tin K18A', 1),
(N'Công nghệ thông tin K18B', 1);
IF DB_ID(N'QuanLyDaoTaoDiemDanh') IS NOT NULL
BEGIN
    ALTER DATABASE QuanLyDaoTaoDiemDanh SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QuanLyDaoTaoDiemDanh;
END
GO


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

CREATE TABLE MaXacThuc (
    MaXacThuc INT IDENTITY(1,1) PRIMARY KEY,
    MaNguoiDung INT NOT NULL,
    MaOTPHash VARCHAR(255) NOT NULL,
    ThoiGianHetHan DATETIME NOT NULL,
    DaSuDung BIT DEFAULT 0,
    SoLanThu INT DEFAULT 0,
    NgayTao DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (MaNguoiDung)
        REFERENCES NguoiDung(MaNguoiDung)
);


USE QuanLyDaoTaoDiemDanh;
GO

SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    -- 1. VAI TRO
    INSERT INTO VaiTro (TenVaiTro)
    VALUES
    (N'Admin'),
    (N'GiangVien'),
    (N'CoVan'),
    (N'SinhVien');

    DECLARE @AdminRole INT, @GVRole INT, @CVRole INT, @SVRole INT;

    SELECT @AdminRole = MaVaiTro FROM VaiTro WHERE TenVaiTro = N'Admin';
    SELECT @GVRole = MaVaiTro FROM VaiTro WHERE TenVaiTro = N'GiangVien';
    SELECT @CVRole = MaVaiTro FROM VaiTro WHERE TenVaiTro = N'CoVan';
    SELECT @SVRole = MaVaiTro FROM VaiTro WHERE TenVaiTro = N'SinhVien';


    -- 2. NGUOI DUNG
    INSERT INTO NguoiDung
    (MaVaiTro, HoTen, Email, MatKhau, SoDienThoai, TrangThai)
    VALUES
    (@AdminRole, N'Nguyen Van Admin', 'admin@gmail.com', '123456', '0900000001', N'HoatDong'),
    (@GVRole, N'Nguyen Van An', 'gv1@gmail.com', '123456', '0900000002', N'HoatDong'),
    (@CVRole, N'Tran Thi Binh', 'cv1@gmail.com', '123456', '0900000003', N'HoatDong'),
    (@SVRole, N'Nguyen Van Dung', 'sv1@gmail.com', '123456', '0900000004', N'HoatDong'),
    (@SVRole, N'Tran Van Nam', 'sv2@gmail.com', '123456', '0900000005', N'HoatDong'),
    (@SVRole, N'Le Thi Hoa', 'sv3@gmail.com', '123456', '0900000006', N'HoatDong');

    DECLARE @AdminID INT, @GV1 INT, @CV1 INT;
    DECLARE @SV1 INT, @SV2 INT, @SV3 INT;

    SELECT @AdminID = MaNguoiDung FROM NguoiDung WHERE Email = 'admin@gmail.com';
    SELECT @GV1 = MaNguoiDung FROM NguoiDung WHERE Email = 'gv1@gmail.com';
    SELECT @CV1 = MaNguoiDung FROM NguoiDung WHERE Email = 'cv1@gmail.com';
    SELECT @SV1 = MaNguoiDung FROM NguoiDung WHERE Email = 'sv1@gmail.com';
    SELECT @SV2 = MaNguoiDung FROM NguoiDung WHERE Email = 'sv2@gmail.com';
    SELECT @SV3 = MaNguoiDung FROM NguoiDung WHERE Email = 'sv3@gmail.com';


    -- 3. MON HOC
    INSERT INTO MonHoc (MaMon, TenMon, SoTinChi)
    VALUES
    ('CSDL', N'Co so du lieu', 3),
    ('LTW', N'Lap trinh Web', 3),
    ('CTDL', N'Cau truc du lieu va giai thuat', 4);


    -- 4. NAM HOC
    INSERT INTO NamHoc (TenNamHoc)
    VALUES (N'2026-2027');

    DECLARE @NamHoc INT;
    SELECT @NamHoc = MaNamHoc
    FROM NamHoc
    WHERE TenNamHoc = N'2026-2027';


    -- 5. HOC KY
    INSERT INTO HocKy
    (MaNamHoc, TenHocKy, NgayBatDau, NgayKetThuc)
    VALUES
    (@NamHoc, N'Hoc ky 1', '2026-09-01', '2027-01-15'),
    (@NamHoc, N'Hoc ky 2', '2027-02-01', '2027-06-30');

    DECLARE @HK1 INT, @HK2 INT;

    SELECT @HK1 = MaHocKy FROM HocKy WHERE TenHocKy = N'Hoc ky 1';
    SELECT @HK2 = MaHocKy FROM HocKy WHERE TenHocKy = N'Hoc ky 2';


    -- 6. KHOA HOC
    INSERT INTO KhoaHoc (TenKhoaHoc, NamBatDau, NamKetThuc)
    VALUES
    (N'Khoa 2024', 2024, 2028),
    (N'Khoa 2025', 2025, 2029);

    DECLARE @KhoaHoc1 INT, @KhoaHoc2 INT;

    SELECT @KhoaHoc1 = MaKhoaHoc FROM KhoaHoc WHERE TenKhoaHoc = N'Khoa 2024';
    SELECT @KhoaHoc2 = MaKhoaHoc FROM KhoaHoc WHERE TenKhoaHoc = N'Khoa 2025';


    -- 7. PHAN CONG CO VAN
    INSERT INTO PhanCongCoVan (MaCoVan, MaKhoaHoc)
    VALUES
    (@CV1, @KhoaHoc1);


    -- 8. LOP HOC PHAN
    INSERT INTO LopHocPhan
    (MaLop, MaMonHoc, MaHocKy, MaGiangVien, MaKhoaHoc, SiSoToiDa, TrangThai)
    VALUES
    ('CSDL01',
        (SELECT MaMonHoc FROM MonHoc WHERE MaMon = 'CSDL'),
        @HK1, @GV1, @KhoaHoc1, 50, N'DangMo'),

    ('LTW01',
        (SELECT MaMonHoc FROM MonHoc WHERE MaMon = 'LTW'),
        @HK1, @GV1, @KhoaHoc2, 50, N'DangMo');

    DECLARE @LopCSDL INT, @LopLTW INT;

    SELECT @LopCSDL = MaLopHocPhan FROM LopHocPhan WHERE MaLop = 'CSDL01';
    SELECT @LopLTW = MaLopHocPhan FROM LopHocPhan WHERE MaLop = 'LTW01';


    -- 9. DANG KY HOC PHAN
    INSERT INTO DangKyHocPhan
    (MaLopHocPhan, MaSinhVien, TrangThai)
    VALUES
    (@LopCSDL, @SV1, N'DaDangKy'),
    (@LopCSDL, @SV2, N'DaDangKy'),
    (@LopCSDL, @SV3, N'DaDangKy'),
    (@LopLTW, @SV1, N'DaDangKy'),
    (@LopLTW, @SV2, N'DaDangKy');

    DECLARE @DK1 INT, @DK2 INT, @DK3 INT, @DK4 INT, @DK5 INT;

    SELECT @DK1 = MaDangKy FROM DangKyHocPhan WHERE MaLopHocPhan = @LopCSDL AND MaSinhVien = @SV1;
    SELECT @DK2 = MaDangKy FROM DangKyHocPhan WHERE MaLopHocPhan = @LopCSDL AND MaSinhVien = @SV2;
    SELECT @DK3 = MaDangKy FROM DangKyHocPhan WHERE MaLopHocPhan = @LopCSDL AND MaSinhVien = @SV3;
    SELECT @DK4 = MaDangKy FROM DangKyHocPhan WHERE MaLopHocPhan = @LopLTW AND MaSinhVien = @SV1;
    SELECT @DK5 = MaDangKy FROM DangKyHocPhan WHERE MaLopHocPhan = @LopLTW AND MaSinhVien = @SV2;


    -- 10. LICH HOC THI
    INSERT INTO LichHocThi
    (MaLopHocPhan, LoaiLich, NgayHocThi, GioBatDau, GioKetThuc, Phong)
    VALUES
    (@LopCSDL, N'Hoc', '2026-09-05', '07:00', '09:00', N'P101'),
    (@LopCSDL, N'Hoc', '2026-09-12', '07:00', '09:00', N'P101'),
    (@LopCSDL, N'Thi', '2027-01-05', '07:00', '09:00', N'P201'),
    (@LopLTW, N'Hoc', '2026-09-06', '13:00', '15:00', N'P102');


    -- 11. BUOI DIEM DANH
    INSERT INTO BuoiDiemDanh
    (MaLopHocPhan, NgayDiemDanh, SoThuTuBuoi)
    VALUES
    (@LopCSDL, '2026-09-05', 1),
    (@LopCSDL, '2026-09-12', 2);

    DECLARE @Buoi1 INT, @Buoi2 INT;

    SELECT @Buoi1 = MaBuoi FROM BuoiDiemDanh WHERE MaLopHocPhan = @LopCSDL AND SoThuTuBuoi = 1;
    SELECT @Buoi2 = MaBuoi FROM BuoiDiemDanh WHERE MaLopHocPhan = @LopCSDL AND SoThuTuBuoi = 2;


    -- 12. CHI TIET DIEM DANH
    INSERT INTO ChiTietDiemDanh
    (MaBuoi, MaSinhVien, TrangThai, GhiChu)
    VALUES
    (@Buoi1, @SV1, N'CoMat', NULL),
    (@Buoi1, @SV2, N'CoMat', NULL),
    (@Buoi1, @SV3, N'Vang', N'Nghi khong phep'),
    (@Buoi2, @SV1, N'CoMat', NULL),
    (@Buoi2, @SV2, N'Vang', N'Nghi co phep'),
    (@Buoi2, @SV3, N'CoMat', NULL);


    -- 13. THANH PHAN DIEM
    INSERT INTO ThanhPhanDiem
    (MaLopHocPhan, TenThanhPhan, TrongSo)
    VALUES
    (@LopCSDL, N'Diem qua trinh', 40),
    (@LopCSDL, N'Diem cuoi ky', 60),
    (@LopLTW, N'Diem qua trinh', 40),
    (@LopLTW, N'Diem cuoi ky', 60);

    DECLARE @TP1 INT, @TP2 INT, @TP3 INT, @TP4 INT;

    SELECT @TP1 = MaThanhPhan FROM ThanhPhanDiem WHERE MaLopHocPhan = @LopCSDL AND TenThanhPhan = N'Diem qua trinh';
    SELECT @TP2 = MaThanhPhan FROM ThanhPhanDiem WHERE MaLopHocPhan = @LopCSDL AND TenThanhPhan = N'Diem cuoi ky';
    SELECT @TP3 = MaThanhPhan FROM ThanhPhanDiem WHERE MaLopHocPhan = @LopLTW AND TenThanhPhan = N'Diem qua trinh';
    SELECT @TP4 = MaThanhPhan FROM ThanhPhanDiem WHERE MaLopHocPhan = @LopLTW AND TenThanhPhan = N'Diem cuoi ky';


    -- 14. DIEM
    INSERT INTO Diem (MaDangKy, MaThanhPhan, DiemSo)
    VALUES
    (@DK1, @TP1, 8.00),
    (@DK1, @TP2, 7.50),
    (@DK2, @TP1, 7.00),
    (@DK2, @TP2, 8.00),
    (@DK3, @TP1, 6.50),
    (@DK3, @TP2, 7.00),
    (@DK4, @TP3, 8.50),
    (@DK4, @TP4, 9.00),
    (@DK5, @TP3, 7.50),
    (@DK5, @TP4, 8.00);


    -- 15. PHUC KHAO
    INSERT INTO PhucKhao
    (MaDiem, MaSinhVien, LyDo, PhanHoi, TrangThai, NguoiXuLy)
    VALUES
    ((SELECT TOP 1 MaDiem FROM Diem WHERE MaDangKy = @DK1 AND MaThanhPhan = @TP2),
     @SV1, N'Sinh vien de nghi kiem tra lai diem cuoi ky.',
     N'Da tiep nhan yeu cau.', N'ChoXuLy', @GV1);


    -- 16. THONG BAO
    INSERT INTO ThongBao (MaNguoiDung, TieuDe, NoiDung, DaDoc)
    VALUES
    (@SV1, N'Thong bao dang ky hoc phan', N'Ban da dang ky lop CSDL01 thanh cong.', 0),
    (@SV2, N'Thong bao dang ky hoc phan', N'Ban da dang ky lop CSDL01 thanh cong.', 0),
    (@SV3, N'Thong bao diem danh', N'Ban co mot buoi vang mat.', 0),
    (@GV1, N'Lich giang day', N'Ban co lich giang day lop CSDL01.', 0),
    (@AdminID, N'He thong', N'Du lieu mau da duoc khoi tao.', 1);


    -- 17. LICH SU THAO TAC
    INSERT INTO LichSuThaoTac
    (MaNguoiDung, HanhDong, TenBang, MaBanGhi, DuLieuCu, DuLieuMoi)
    VALUES
    (@AdminID, N'Them', N'NguoiDung', @SV1, NULL, N'Tao tai khoan sinh vien Dung'),
    (@GV1, N'Them', N'ChiTietDiemDanh', NULL, NULL, N'Diem danh buoi hoc thu nhat'),
    (@GV1, N'Them', N'Diem', NULL, NULL, N'Nhap diem lop CSDL01');

    COMMIT TRANSACTION;

    PRINT N'Them du lieu cho 17 bang thanh cong!';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;
END CATCH;
GO

SELECT N'VaiTro' AS TenBang, COUNT(*) AS SoLuong FROM VaiTro
UNION ALL SELECT N'NguoiDung', COUNT(*) FROM NguoiDung
UNION ALL SELECT N'MonHoc', COUNT(*) FROM MonHoc
UNION ALL SELECT N'NamHoc', COUNT(*) FROM NamHoc
UNION ALL SELECT N'HocKy', COUNT(*) FROM HocKy
UNION ALL SELECT N'KhoaHoc', COUNT(*) FROM KhoaHoc
UNION ALL SELECT N'PhanCongCoVan', COUNT(*) FROM PhanCongCoVan
UNION ALL SELECT N'LopHocPhan', COUNT(*) FROM LopHocPhan
UNION ALL SELECT N'DangKyHocPhan', COUNT(*) FROM DangKyHocPhan
UNION ALL SELECT N'LichHocThi', COUNT(*) FROM LichHocThi
UNION ALL SELECT N'BuoiDiemDanh', COUNT(*) FROM BuoiDiemDanh
UNION ALL SELECT N'ChiTietDiemDanh', COUNT(*) FROM ChiTietDiemDanh
UNION ALL SELECT N'ThanhPhanDiem', COUNT(*) FROM ThanhPhanDiem
UNION ALL SELECT N'Diem', COUNT(*) FROM Diem
UNION ALL SELECT N'PhucKhao', COUNT(*) FROM PhucKhao
UNION ALL SELECT N'ThongBao', COUNT(*) FROM ThongBao
UNION ALL SELECT N'LichSuThaoTac', COUNT(*) FROM LichSuThaoTac;