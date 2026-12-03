/*
QUAN LY DAO TAO VA DIEM DANH SINH VIEN
SQL Server - phien ban rut gon 20 bang

Lua chon:
- Diem danh thu cong
- Co van va giang vien la hai loai ho so rieng
- Ho tro hoc lai, moi lan hoc la mot dang ky moi
- Lich gom ca lich hoc dinh ky va lich thi
- Diem tong ket duoc tinh tu cac thanh phan diem o Backend
*/

-- Neu can tao database moi, bo dau -- o cac dong duoi:
-- CREATE DATABASE QuanLyDaoTao;
-- GO
-- USE QuanLyDaoTao;
-- GO

/* 1. VAI TRO */
CREATE TABLE VaiTro (
    VaiTroID INT IDENTITY(1,1) PRIMARY KEY,
    TenVaiTro NVARCHAR(30) NOT NULL UNIQUE
);

/* 2. TAI KHOAN */
CREATE TABLE TaiKhoan (
    TaiKhoanID INT IDENTITY(1,1) PRIMARY KEY,
    VaiTroID INT NOT NULL,
    TenDangNhap NVARCHAR(100) NOT NULL UNIQUE,
    MatKhauHash NVARCHAR(255) NOT NULL,
    TrangThai BIT NOT NULL DEFAULT 1,
    NgayTao DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT FK_TaiKhoan_VaiTro
        FOREIGN KEY (VaiTroID) REFERENCES VaiTro(VaiTroID)
);

/* 3. KHOA */
CREATE TABLE Khoa (
    KhoaID INT IDENTITY(1,1) PRIMARY KEY,
    TenKhoa NVARCHAR(150) NOT NULL UNIQUE
);

/* 4. NGANH */
CREATE TABLE Nganh (
    NganhID INT IDENTITY(1,1) PRIMARY KEY,
    KhoaID INT NOT NULL,
    TenNganh NVARCHAR(150) NOT NULL,
    CONSTRAINT FK_Nganh_Khoa
        FOREIGN KEY (KhoaID) REFERENCES Khoa(KhoaID),
    CONSTRAINT UQ_Nganh_Ten UNIQUE (KhoaID, TenNganh)
);

/* 5. CO VAN - tach rieng voi giang vien */
CREATE TABLE CoVan (
    CoVanID INT IDENTITY(1,1) PRIMARY KEY,
    TaiKhoanID INT NOT NULL UNIQUE,
    KhoaID INT NOT NULL,
    MaCoVan NVARCHAR(30) NOT NULL UNIQUE,
    HoTen NVARCHAR(150) NOT NULL,
    Email NVARCHAR(150) NULL,
    CONSTRAINT FK_CoVan_TaiKhoan
        FOREIGN KEY (TaiKhoanID) REFERENCES TaiKhoan(TaiKhoanID),
    CONSTRAINT FK_CoVan_Khoa
        FOREIGN KEY (KhoaID) REFERENCES Khoa(KhoaID)
);

/* 6. GIANG VIEN */
CREATE TABLE GiangVien (
    GiangVienID INT IDENTITY(1,1) PRIMARY KEY,
    TaiKhoanID INT NOT NULL UNIQUE,
    KhoaID INT NOT NULL,
    MaGiangVien NVARCHAR(30) NOT NULL UNIQUE,
    HoTen NVARCHAR(150) NOT NULL,
    Email NVARCHAR(150) NULL,
    CONSTRAINT FK_GiangVien_TaiKhoan
        FOREIGN KEY (TaiKhoanID) REFERENCES TaiKhoan(TaiKhoanID),
    CONSTRAINT FK_GiangVien_Khoa
        FOREIGN KEY (KhoaID) REFERENCES Khoa(KhoaID)
);

/* 7. LOP HANH CHINH
   NamBatDau/NamKetThuc thay cho bang NienKhoa rieng */
CREATE TABLE LopHanhChinh (
    LopID INT IDENTITY(1,1) PRIMARY KEY,
    NganhID INT NOT NULL,
    CoVanID INT NULL,
    TenLop NVARCHAR(100) NOT NULL,
    NamBatDau SMALLINT NOT NULL,
    NamKetThuc SMALLINT NOT NULL,
    CONSTRAINT FK_LopHanhChinh_Nganh
        FOREIGN KEY (NganhID) REFERENCES Nganh(NganhID),
    CONSTRAINT FK_LopHanhChinh_CoVan
        FOREIGN KEY (CoVanID) REFERENCES CoVan(CoVanID),
    CONSTRAINT CK_LopHanhChinh_Nam CHECK (NamKetThuc > NamBatDau),
    CONSTRAINT UQ_LopHanhChinh_TenLop UNIQUE (TenLop)
);

/* 8. SINH VIEN */
CREATE TABLE SinhVien (
    SinhVienID INT IDENTITY(1,1) PRIMARY KEY,
    TaiKhoanID INT NOT NULL UNIQUE,
    LopID INT NOT NULL,
    MaSinhVien NVARCHAR(30) NOT NULL UNIQUE,
    HoTen NVARCHAR(150) NOT NULL,
    GioiTinh NVARCHAR(10) NULL,
    NgaySinh DATE NULL,
    Email NVARCHAR(150) NULL,
    CONSTRAINT FK_SinhVien_TaiKhoan
        FOREIGN KEY (TaiKhoanID) REFERENCES TaiKhoan(TaiKhoanID),
    CONSTRAINT FK_SinhVien_LopHanhChinh
        FOREIGN KEY (LopID) REFERENCES LopHanhChinh(LopID),
    CONSTRAINT CK_SinhVien_GioiTinh
        CHECK (GioiTinh IS NULL OR GioiTinh IN (N'Nam', N'Nu', N'Khac'))
);

/* 9. MON HOC */
CREATE TABLE MonHoc (
    MonHocID INT IDENTITY(1,1) PRIMARY KEY,
    KhoaID INT NOT NULL,
    MaMonHoc NVARCHAR(30) NOT NULL UNIQUE,
    TenMonHoc NVARCHAR(150) NOT NULL,
    SoTinChi TINYINT NOT NULL,
    CONSTRAINT FK_MonHoc_Khoa
        FOREIGN KEY (KhoaID) REFERENCES Khoa(KhoaID),
    CONSTRAINT CK_MonHoc_SoTinChi CHECK (SoTinChi > 0)
);

/* 10. HOC KY
   NamHoc duoc luu truc tiep, khong can bang NienKhoa */
CREATE TABLE HocKy (
    HocKyID INT IDENTITY(1,1) PRIMARY KEY,
    TenHocKy NVARCHAR(50) NOT NULL,
    NamBatDau SMALLINT NOT NULL,
    NamKetThuc SMALLINT NOT NULL,
    NgayBatDau DATE NOT NULL,
    NgayKetThuc DATE NOT NULL,
    CONSTRAINT CK_HocKy_Nam CHECK (NamKetThuc > NamBatDau),
    CONSTRAINT CK_HocKy_Ngay CHECK (NgayKetThuc > NgayBatDau),
    CONSTRAINT UQ_HocKy UNIQUE (TenHocKy, NamBatDau, NamKetThuc)
);

/* 11. LOP HOC PHAN */
CREATE TABLE LopHocPhan (
    LopHocPhanID INT IDENTITY(1,1) PRIMARY KEY,
    MonHocID INT NOT NULL,
    HocKyID INT NOT NULL,
    GiangVienID INT NOT NULL,
    MaLopHocPhan NVARCHAR(30) NOT NULL UNIQUE,
    SiSoToiDa INT NOT NULL,
    HanDangKyTu DATETIME2 NULL,
    HanDangKyDen DATETIME2 NULL,
    TrangThai NVARCHAR(20) NOT NULL DEFAULT N'MO',
    NguongCanhBao DECIMAL(5,2) NOT NULL DEFAULT 20,
    CONSTRAINT FK_LopHocPhan_MonHoc
        FOREIGN KEY (MonHocID) REFERENCES MonHoc(MonHocID),
    CONSTRAINT FK_LopHocPhan_HocKy
        FOREIGN KEY (HocKyID) REFERENCES HocKy(HocKyID),
    CONSTRAINT FK_LopHocPhan_GiangVien
        FOREIGN KEY (GiangVienID) REFERENCES GiangVien(GiangVienID),
    CONSTRAINT CK_LopHocPhan_SiSo CHECK (SiSoToiDa > 0),
    CONSTRAINT CK_LopHocPhan_HanDangKy
        CHECK (HanDangKyDen IS NULL OR HanDangKyTu IS NULL OR HanDangKyDen > HanDangKyTu),
    CONSTRAINT CK_LopHocPhan_TrangThai
        CHECK (TrangThai IN (N'MO', N'DANG_HOC', N'KET_THUC', N'HUY')),
    CONSTRAINT CK_LopHocPhan_Nguong
        CHECK (NguongCanhBao BETWEEN 0 AND 100)
);

/* 12. DANG KY HOC - moi lan hoc lai tao mot dang ky moi */
CREATE TABLE DangKyHoc (
    DangKyID INT IDENTITY(1,1) PRIMARY KEY,
    SinhVienID INT NOT NULL,
    LopHocPhanID INT NOT NULL,
    DangKyTruocID INT NULL,
    LanHoc TINYINT NOT NULL DEFAULT 1,
    LoaiDangKy NVARCHAR(20) NOT NULL DEFAULT N'BINH_THUONG',
    TrangThai NVARCHAR(20) NOT NULL DEFAULT N'DA_DANG_KY',
    NgayDangKy DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT FK_DangKyHoc_SinhVien
        FOREIGN KEY (SinhVienID) REFERENCES SinhVien(SinhVienID),
    CONSTRAINT FK_DangKyHoc_LopHocPhan
        FOREIGN KEY (LopHocPhanID) REFERENCES LopHocPhan(LopHocPhanID),
    CONSTRAINT FK_DangKyHoc_DangKyTruoc
        FOREIGN KEY (DangKyTruocID) REFERENCES DangKyHoc(DangKyID),
    CONSTRAINT UQ_DangKyHoc_SinhVien_Lop UNIQUE (SinhVienID, LopHocPhanID),
    CONSTRAINT CK_DangKyHoc_LanHoc CHECK (LanHoc >= 1),
    CONSTRAINT CK_DangKyHoc_Loai
        CHECK (LoaiDangKy IN (N'BINH_THUONG', N'HOC_LAI')),
    CONSTRAINT CK_DangKyHoc_TrangThai
        CHECK (TrangThai IN (N'DA_DANG_KY', N'DA_HUY', N'DANG_HOC', N'HOAN_THANH'))
);

/* 13. LICH - gom lich hoc dinh ky va lich thi
   LoaiLich = HOC: dung ThuTrongTuan
   LoaiLich = THI: dung NgayDienRa */
CREATE TABLE Lich (
    LichID INT IDENTITY(1,1) PRIMARY KEY,
    LopHocPhanID INT NOT NULL,
    LoaiLich NVARCHAR(10) NOT NULL,
    ThuTrongTuan TINYINT NULL,
    NgayDienRa DATE NULL,
    GioBatDau TIME NOT NULL,
    GioKetThuc TIME NOT NULL,
    Phong NVARCHAR(50) NOT NULL,
    NgayApDungTu DATE NULL,
    NgayApDungDen DATE NULL,
    GhiChu NVARCHAR(500) NULL,
    CONSTRAINT FK_Lich_LopHocPhan
        FOREIGN KEY (LopHocPhanID) REFERENCES LopHocPhan(LopHocPhanID),
    CONSTRAINT CK_Lich_Loai CHECK (LoaiLich IN (N'HOC', N'THI')),
    CONSTRAINT CK_Lich_Thu CHECK (ThuTrongTuan IS NULL OR ThuTrongTuan BETWEEN 1 AND 7),
    CONSTRAINT CK_Lich_Gio CHECK (GioKetThuc > GioBatDau),
    CONSTRAINT CK_Lich_NgayApDung
        CHECK (NgayApDungDen IS NULL OR NgayApDungTu IS NULL OR NgayApDungDen >= NgayApDungTu),
    CONSTRAINT CK_Lich_LoaiNgay CHECK (
        (LoaiLich = N'HOC' AND ThuTrongTuan IS NOT NULL)
        OR (LoaiLich = N'THI' AND NgayDienRa IS NOT NULL)
    )
);

/* 14. BUOI HOC - tung buoi thuc te de diem danh */
CREATE TABLE BuoiHoc (
    BuoiHocID INT IDENTITY(1,1) PRIMARY KEY,
    LopHocPhanID INT NOT NULL,
    SoBuoi SMALLINT NOT NULL,
    NgayHoc DATE NOT NULL,
    GioBatDau TIME NULL,
    GioKetThuc TIME NULL,
    CONSTRAINT FK_BuoiHoc_LopHocPhan
        FOREIGN KEY (LopHocPhanID) REFERENCES LopHocPhan(LopHocPhanID),
    CONSTRAINT UQ_BuoiHoc_Lop_SoBuoi UNIQUE (LopHocPhanID, SoBuoi),
    CONSTRAINT CK_BuoiHoc_SoBuoi CHECK (SoBuoi > 0),
    CONSTRAINT CK_BuoiHoc_Gio
        CHECK (GioBatDau IS NULL OR GioKetThuc IS NULL OR GioKetThuc > GioBatDau)
);

/* 15. DIEM DANH - giang vien diem danh thu cong */
CREATE TABLE DiemDanh (
    DiemDanhID INT IDENTITY(1,1) PRIMARY KEY,
    BuoiHocID INT NOT NULL,
    SinhVienID INT NOT NULL,
    NguoiDiemDanh INT NOT NULL,
    TrangThai NVARCHAR(20) NOT NULL,
    GhiChu NVARCHAR(500) NULL,
    ThoiGianDiemDanh DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT FK_DiemDanh_BuoiHoc
        FOREIGN KEY (BuoiHocID) REFERENCES BuoiHoc(BuoiHocID),
    CONSTRAINT FK_DiemDanh_SinhVien
        FOREIGN KEY (SinhVienID) REFERENCES SinhVien(SinhVienID),
    CONSTRAINT FK_DiemDanh_TaiKhoan
        FOREIGN KEY (NguoiDiemDanh) REFERENCES TaiKhoan(TaiKhoanID),
    CONSTRAINT UQ_DiemDanh_Buoi_SinhVien UNIQUE (BuoiHocID, SinhVienID),
    CONSTRAINT CK_DiemDanh_TrangThai
        CHECK (TrangThai IN (N'CO_MAT', N'VANG_MAT', N'DI_MUON', N'CO_PHEP'))
);

/* 16. THANH PHAN DIEM */
CREATE TABLE ThanhPhanDiem (
    ThanhPhanID INT IDENTITY(1,1) PRIMARY KEY,
    LopHocPhanID INT NOT NULL,
    TenThanhPhan NVARCHAR(100) NOT NULL,
    TrongSo DECIMAL(5,2) NOT NULL,
    CONSTRAINT FK_ThanhPhanDiem_LopHocPhan
        FOREIGN KEY (LopHocPhanID) REFERENCES LopHocPhan(LopHocPhanID),
    CONSTRAINT UQ_ThanhPhanDiem_Ten UNIQUE (LopHocPhanID, TenThanhPhan),
    CONSTRAINT CK_ThanhPhanDiem_TrongSo CHECK (TrongSo > 0 AND TrongSo <= 100)
);

/* 17. DIEM */
CREATE TABLE Diem (
    DiemID INT IDENTITY(1,1) PRIMARY KEY,
    DangKyID INT NOT NULL,
    ThanhPhanID INT NOT NULL,
    DiemSo DECIMAL(4,2) NULL,
    NgayCapNhat DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT FK_Diem_DangKyHoc
        FOREIGN KEY (DangKyID) REFERENCES DangKyHoc(DangKyID),
    CONSTRAINT FK_Diem_ThanhPhanDiem
        FOREIGN KEY (ThanhPhanID) REFERENCES ThanhPhanDiem(ThanhPhanID),
    CONSTRAINT UQ_Diem_DangKy_ThanhPhan UNIQUE (DangKyID, ThanhPhanID),
    CONSTRAINT CK_Diem_DiemSo CHECK (DiemSo IS NULL OR DiemSo BETWEEN 0 AND 10)
);

/* 18. LICH SU DIEM - luu tru moi lan thay doi diem */
CREATE TABLE LichSuDiem (
    LichSuDiemID BIGINT IDENTITY(1,1) PRIMARY KEY,
    DiemID INT NOT NULL,
    NguoiSua INT NOT NULL,
    DiemCu DECIMAL(4,2) NULL,
    DiemMoi DECIMAL(4,2) NULL,
    LyDo NVARCHAR(500) NULL,
    ThoiGianSua DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT FK_LichSuDiem_Diem
        FOREIGN KEY (DiemID) REFERENCES Diem(DiemID),
    CONSTRAINT FK_LichSuDiem_TaiKhoan
        FOREIGN KEY (NguoiSua) REFERENCES TaiKhoan(TaiKhoanID),
    CONSTRAINT CK_LichSuDiem_DiemCu CHECK (DiemCu IS NULL OR DiemCu BETWEEN 0 AND 10),
    CONSTRAINT CK_LichSuDiem_DiemMoi CHECK (DiemMoi IS NULL OR DiemMoi BETWEEN 0 AND 10)
);

/* 19. PHUC KHAO */
CREATE TABLE PhucKhao (
    PhucKhaoID INT IDENTITY(1,1) PRIMARY KEY,
    DangKyID INT NOT NULL,
    NguoiXuLy INT NULL,
    LyDo NVARCHAR(1000) NOT NULL,
    TrangThai NVARCHAR(20) NOT NULL DEFAULT N'CHO_DUYET',
    KetQuaXuLy NVARCHAR(1000) NULL,
    NgayGui DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    NgayXuLy DATETIME2 NULL,
    CONSTRAINT FK_PhucKhao_DangKyHoc
        FOREIGN KEY (DangKyID) REFERENCES DangKyHoc(DangKyID),
    CONSTRAINT FK_PhucKhao_NguoiXuLy
        FOREIGN KEY (NguoiXuLy) REFERENCES TaiKhoan(TaiKhoanID),
    CONSTRAINT CK_PhucKhao_TrangThai
        CHECK (TrangThai IN (N'CHO_DUYET', N'DANG_XU_LY', N'DA_PHE_DUYET', N'TU_CHOI'))
);

/* 20. THONG BAO - gom ca thong bao va canh bao chuyen can */
CREATE TABLE ThongBao (
    ThongBaoID BIGINT IDENTITY(1,1) PRIMARY KEY,
    TaiKhoanID INT NOT NULL,
    TieuDe NVARCHAR(200) NOT NULL,
    NoiDung NVARCHAR(2000) NOT NULL,
    LoaiThongBao NVARCHAR(30) NOT NULL,
    KenhGui NVARCHAR(20) NOT NULL DEFAULT N'WEB',
    DaDoc BIT NOT NULL DEFAULT 0,
    TrangThaiGui NVARCHAR(20) NOT NULL DEFAULT N'CHO_GUI',
    NgayTao DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    NgayGui DATETIME2 NULL,
    CONSTRAINT FK_ThongBao_TaiKhoan
        FOREIGN KEY (TaiKhoanID) REFERENCES TaiKhoan(TaiKhoanID),
    CONSTRAINT CK_ThongBao_KenhGui
        CHECK (KenhGui IN (N'WEB', N'EMAIL')),
    CONSTRAINT CK_ThongBao_TrangThaiGui
        CHECK (TrangThaiGui IN (N'CHO_GUI', N'DA_GUI', N'THAT_BAI'))
);

/* INDEX */
CREATE INDEX IX_SinhVien_LopID ON SinhVien(LopID);
CREATE INDEX IX_LopHocPhan_MonHoc_HocKy ON LopHocPhan(MonHocID, HocKyID);
CREATE INDEX IX_DangKyHoc_SinhVien ON DangKyHoc(SinhVienID);
CREATE INDEX IX_DangKyHoc_LopHocPhan ON DangKyHoc(LopHocPhanID);
CREATE INDEX IX_BuoiHoc_Lop_Ngay ON BuoiHoc(LopHocPhanID, NgayHoc);
CREATE INDEX IX_DiemDanh_SinhVien ON DiemDanh(SinhVienID);
CREATE INDEX IX_PhucKhao_TrangThai ON PhucKhao(TrangThai);
CREATE INDEX IX_ThongBao_TaiKhoan_DaDoc ON ThongBao(TaiKhoanID, DaDoc);

/*
CAC QUY TAC CAN XU LY THEM TRONG BACKEND ASP.NET CORE:
1. Hoc lai: DangKyTruocID phai la lan hoc truoc cua cung sinh vien,
   cung mon hoc va ket qua lan truoc khong dat.
2. Diem danh: sinh vien phai dang ky lop hoc phan cua buoi hoc;
   nguoi diem danh phai la giang vien duoc phan cong.
3. Diem: ThanhPhanDiem va DangKyHoc phai thuoc cung LopHocPhan.
4. Tong TrongSo cua cac thanh phan diem trong mot lop hoc phan = 100.
5. Diem tong ket tu dong tinh tu DiemSo * TrongSo / 100.
   Co the tinh trong Backend va tra ve cho sinh vien, khong can bang rieng.
6. Canh bao chuyen can: so buoi vang / so buoi da dien ra * 100.
   Khi vuot NguongCanhBao, Backend tao ThongBao va gui email.
7. Khi sua diem: cap nhat Diem va them mot dong vao LichSuDiem
   trong cung mot transaction.
8. Kiem tra si so, trung lich hoc/thi va han dang ky trong Backend.
9. Import Excel sinh vien duoc xu ly trong Backend, khong can bang rieng.
*/
