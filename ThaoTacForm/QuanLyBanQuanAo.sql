CREATE DATABASE QuanLyBanQuanAo
GO

USE  QuanLyBanQuanAo
GO


--Tài khoản
--Danh mục
--Sản phẩm
--Khách hàng
-- Hoá đơn
-- Chi tiết hoá đơn


--Tạo tài khoản
CREATE TABLE Account 
(
  
   UserName NVARCHAR(100) PRIMARY KEY,
   DisplayName NVARCHAR(100) NOT NULL,
   PassWord NVARCHAR(1000) NOT NULL ,
   Type INT NOT NULL


)
GO

--Tạo khách hàng
CREATE TABLE KhachHang
(   
    MaKH NVARCHAR(50) PRIMARY KEY,
	HoTen NVARCHAR(50) NOT NULL,
	GioiTinh NVARCHAR(50)NOT NULL,
	NgaySinh DATETIME NOT NULL,
	Diachi NVARCHAR(50) NOT NULL,
	Dienthoai VARCHAR(20),
	

)
GO

--Tạo hoá đơn
CREATE TABLE HoaDon
(
  Sohd NVARCHAR(20) PRIMARY KEY,
  Ngaylaphd DATETIME NOT NULL,
  Ngayban DATETIME NOT NULL,
  MaKH NVARCHAR(50) NOT NULL,
  FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH)
)


GO

-- Tạo danh mục
CREATE TABLE DanhMuc
( 
 MaDM NVARCHAR(20) PRIMARY KEY,
 TenDanhMuc NVARCHAR(50) NOT NULL
)
GO

--Tạo sản phẩm
CREATE TABLE SanPham
(
  MaSP NVARCHAR(20) PRIMARY KEY,
  TenSP NVARCHAR(50) NOT NULL,
  Dongia FLOAT NOT NULL,
  MaDM NVARCHAR(20) NOT NULL,
  FOREIGN KEY (MaDM) REFERENCES DanhMuc(MaDM)
)

--Tạo chi tiết 
CREATE TABLE ChiTiet
( 
  id NVARCHAR(20) PRIMARY KEY, 
  Sohd NVARCHAR(20),
  MaSP NVARCHAR(20),
  Soluong INT,
  FOREIGN KEY (Sohd) REFERENCES HoaDon(Sohd),
  FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP)
)
GO


--Thêm tài khoản
INSERT INTO dbo.Account
              (UserName,
			   DisplayName,
			   PassWord,
			   Type
			   )
VALUES (N'nhut2112',
        N'Hoan Nhut',
		N'1',
		1
		)
INSERT INTO dbo.Account
              (UserName,
			   DisplayName,
			   PassWord,
			   Type
			   )
VALUES (N'nhanvien1',
        N'Nhan Vien',
		N'1',
		0
		)

GO
SELECT *FROM dbo.Account

--Thêm danh mục
INSERT dbo.DanhMuc VALUES('DM001',N'Áo sơ mi')
INSERT dbo.DanhMuc VALUES('DM002',N'Áo polo')
INSERT dbo.DanhMuc VALUES('DM003',N'Áo Khoác')
INSERT dbo.DanhMuc VALUES('DM004',N'Quần jeans')
INSERT dbo.DanhMuc VALUES('DM005',N'Quần tây')
INSERT dbo.DanhMuc VALUES('DM006',N'Quần short')

SELECT *FROM dbo.DanhMuc


--Thêm sản phẩm
INSERT INTO SanPham VALUES ('SP001', N'Áo Khoác Jeans Regular', 120000, 'DM003')
INSERT INTO SanPham VALUES ('SP002', N'Áo Sơ Mi Caro Vải Bamboo', 300000, 'DM001')
INSERT INTO SanPham VALUES ('SP003', N'Quần Tây Trơn Màu Trắng', 400000, 'DM005')

SELECT * FROM dbo.SanPham

--Thêm khách hàng
INSERT dbo.KhachHang VALUES('KH001',N'Huỳnh Đăng Quốc',N'Nam','2003-03-29',N'Đà Nẵng','0987654321')
INSERT dbo.KhachHang VALUES('KH002',N'Hồ Gia Huy',N'Nam','2003-04-27',N'Quảng Nam','123456789')
INSERT dbo.KhachHang VALUES('KH003',N'Trần Quốc Lỉnh',N'Nữ','2003-03-30',N'Đà Nẵng','090777777')

SELECT *FROM dbo.KhachHang

--Thêm hoá đơn
INSERT dbo.HoaDon VALUES('HD001','2025-02-02','2025-02-04','KH001')
INSERT dbo.HoaDon VALUES('HD002','2025-01-27','2025-02-27','KH002')
INSERT dbo.HoaDon VALUES('HD003','2025-01-27','2025-01-29','KH003')
SELECT *FROM dbo.HoaDon


--Thêm chi tiết
INSERT INTO ChiTiet VALUES('CT001', 'HD001', 'SP002', 2)
INSERT INTO ChiTiet VALUES('CT002', 'HD003', 'SP003', 5)

SELECT *FROM dbo.ChiTiet



GO


--Tạo hàm thủ tục để xuất thống kê trong Form Thống kê
CREATE PROC USP_GetChiTiet
AS
BEGIN 
SELECT c.Sohd as [Số hoá đơn],s.TenSP as[Tên sản phẩm], k.HoTen as [Khách hàng],

h.Ngayban as[Ngày bán], Soluong as[Số lượng], s.Dongia*c.Soluong as[Thành tiền] 

FROM dbo.ChiTiet c,dbo.SanPham s ,dbo.HoaDon h,dbo.KhachHang k WHERE c.MaSP=s.MaSP and c.Sohd = h.Sohd AND h.MaKH = k.MaKH
END

EXEC USP_GetChiTiet;

DROP PROCEDURE IF EXISTS USP_GetChiTiet;
