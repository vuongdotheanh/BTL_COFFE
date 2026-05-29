SELECT TOP (1000) [IDNhanVien]
      ,[HoTen]
      ,[ChucVu]
      ,[TaiKhoan]
      ,[MatKhau]
      ,[TrangThai]
      ,[Email]
      ,[SDT]
  FROM [QLQuanCaPhe].[dbo].[NhanVien]


  ALTER TABLE NhanVien
ADD Anh NVARCHAR(255)