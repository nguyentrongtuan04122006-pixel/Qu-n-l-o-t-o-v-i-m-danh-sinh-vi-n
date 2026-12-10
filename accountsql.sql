-- Tạo tài khoản đăng nhập
USE master;
GO

CREATE LOGIN qldd_app
WITH PASSWORD = 'Qldd@2026Demo!';
GO

-- Cấp quyền truy cập database
USE QuanLyDaoTaoDiemDanh;
GO

CREATE USER qldd_app FOR LOGIN qldd_app;
GO

ALTER ROLE db_datareader ADD MEMBER qldd_app;
ALTER ROLE db_datawriter ADD MEMBER qldd_app;
GO