# Cửa hàng phim ASP.NET Core MVC

Bài thực hành cá nhân của Nguyễn Linh Thùy Trang, MSSV 31241026274.

## Mục tiêu và chức năng

Website quản lý phim và thể loại, tải poster, lưu giỏ hàng trong Session và xử lý đặt hàng. Khi hoàn tất, ứng dụng lưu hóa đơn, chi tiết đơn và thông tin giao hàng vào SQL Server.

## Công nghệ

ASP.NET Core MVC trên .NET 10, Razor Views, Bootstrap, Entity Framework Core, SQL Server và Somee Hosting.

## Cấu trúc

- `SourceCode/` chứa mã nguồn, migration và tài nguyên giao diện.
- `Report/` chứa báo cáo Word và ảnh minh chứng.

## Chạy trên máy cá nhân

Cài .NET 10 SDK rồi mở PowerShell tại thư mục `ASP-CORE`. Chạy:

    cd .\SourceCode
    dotnet restore
    Copy-Item .\appsettings.example.json .\appsettings.json

Mở `appsettings.json` trên máy và điền `ConnectionStrings:DefaultConnection` bằng chuỗi kết nối đến cơ sở dữ liệu SQL Server dùng để thử nghiệm. Chỉ điền `Email:Address` và `Email:AppPassword` nếu muốn thử gửi email xác nhận.

Cài `dotnet-ef` phiên bản 10 nếu máy chưa có, sau đó cập nhật cơ sở dữ liệu và chạy web:

    dotnet tool install --global dotnet-ef --version "10.0.*"
    dotnet ef database update
    dotnet run --launch-profile https

Mở địa chỉ HTTPS do Terminal in ra. Với cơ sở dữ liệu mới, vào `/Genres/Create` để tạo thể loại trước khi thêm phim.

## Website triển khai

http://uehmovie31241026274.somee.com/
