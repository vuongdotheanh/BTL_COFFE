SELECT TOP (1000) [IDNhanVien]
      ,[HoTen]
      ,[ChucVu]
      ,[TaiKhoan]
      ,[MatKhau]
      ,[TrangThai]
  FROM [QLQuanCaPhe].[dbo].[NhanVien]


  ALTER TABLE NhanVien
ADD Email NVARCHAR(100),
    SDT NVARCHAR(20)