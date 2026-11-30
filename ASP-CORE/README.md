# Cửa hàng phim trực tuyến — ASP.NET Core MVC

Bài thực hành cá nhân của **Nguyễn Linh Thùy Trang** · **MSSV 31241026274** · **Lớp 26C1INF50902701**.

Ứng dụng mô phỏng cửa hàng phim trực tuyến, từ quản lý phim và thể loại đến giỏ hàng, đặt hàng và lưu hóa đơn. Giao diện Galaxy dùng banner tự chuyển poster và bố cục tự đổi số cột theo kích thước màn hình.

## Chức năng

| Khu vực | Chức năng |
| --- | --- |
| Cửa hàng | Xem poster, tên phim, thể loại, ngày phát hành, xếp hạng, tóm tắt và giá. |
| Danh mục | Thêm, xem, sửa và xóa phim hoặc thể loại. Form phim nhận poster và giữ ảnh cũ khi sửa mà không chọn tệp mới. |
| Giỏ hàng | Lưu theo phiên truy cập. Thêm lại một phim để tăng số lượng. Có thể xóa từng dòng và xem đơn giá, thành tiền, tổng tiền. |
| Đặt hàng | Kiểm tra thông tin người nhận và lưu hóa đơn, chi tiết hóa đơn, thông tin giao hàng trong SQL Server. Sau khi lưu, giỏ được xóa và trang xác nhận hiện ra. |
| Email | Ứng dụng thử gửi email xác nhận qua Gmail SMTP nếu đã cấu hình địa chỉ và App Password. |

Dữ liệu thực hành gồm **Viễn Tưởng** (Hành trình sao Hỏa, Tín hiệu từ Europa), **Phiêu lưu** (Bí mật đảo Sương Mù, Chuyến tàu qua rừng tuyết) và **Hoạt hình** (Mèo Mây và thành phố bay). Cơ sở dữ liệu mới chỉ có cấu trúc bảng sau khi chạy migration. Thêm các thể loại và phim qua giao diện khi cần dựng lại dữ liệu demo.

## Công nghệ và cấu trúc

- **.NET 10, ASP.NET Core MVC, C# và Razor Views** xử lý yêu cầu và dựng trang. Bootstrap và CSS tùy chỉnh hỗ trợ bố cục responsive.
- **Entity Framework Core 10 và SQL Server** quản lý dữ liệu và migration. **ASP.NET Core Identity** xử lý tài khoản, **Session** giữ giỏ hàng.
- **Somee** là môi trường triển khai của bài thực hành.

| Vị trí trong `ASP-CORE` | Nội dung |
| --- | --- |
| [SourceCode/Models](SourceCode/Models) | Phim, thể loại, hóa đơn, chi tiết hóa đơn và thông tin giao hàng. |
| [SourceCode/Controllers](SourceCode/Controllers) và [SourceCode/Views](SourceCode/Views) | Xử lý nghiệp vụ và giao diện. |
| [SourceCode/Data](SourceCode/Data) và [SourceCode/Migrations](SourceCode/Migrations) | DbContext và các migration của SQL Server. |
| [SourceCode/wwwroot](SourceCode/wwwroot) | CSS, JavaScript, Bootstrap và ảnh poster. |
| [SourceCode/appsettings.example.json](SourceCode/appsettings.example.json) | Mẫu các khóa cấu hình SQL Server và email. |
| `Report/` | Vị trí đặt `BaiTap_CaNhan_ASP_CORE_LMS.docx` và ảnh minh chứng trong `Report/images/`. |

`Movies.GenreID` liên kết phim với thể loại. Mỗi dòng `ChiTietHoaDons` tham chiếu một phim và một hóa đơn, đồng thời lưu số lượng. `ShippingDetails` được ghi cùng lần với hóa đơn và hiện chưa có khóa ngoại liên kết trực tiếp với `HoaDons`.

## Chạy dự án trên máy cá nhân

### 1. Chuẩn bị dự án

Cài **.NET 10 SDK** và chuẩn bị một cơ sở dữ liệu SQL Server thử nghiệm. Tài khoản SQL cần có quyền tạo hoặc cập nhật bảng để áp dụng migration. Có thể dùng SQL Server cục bộ hoặc cơ sở dữ liệu riêng trên Somee.

Mở PowerShell và chạy:

```powershell
git clone https://github.com/ngthytrang/Tuan3_.git
cd .\Tuan3_\ASP-CORE\SourceCode
dotnet --version
dotnet restore
```

Nếu đã clone repo, mở PowerShell tại `ASP-CORE/SourceCode` và chạy từ lệnh `dotnet --version`.

### 2. Cấu hình SQL Server

Chạy lệnh này để đặt chuỗi kết nối cho phiên PowerShell hiện tại. Nhập chuỗi kết nối khi được hỏi.

```powershell
$env:ConnectionStrings__DefaultConnection = Read-Host "Nhập chuỗi kết nối SQL Server thử nghiệm"
```

Ví dụ với SQL Server cục bộ và xác thực Windows:

```text
Server=localhost;Database=MvcMovieDemo;Trusted_Connection=True;TrustServerCertificate=True;
```

Thay tên máy chủ hoặc instance cho phù hợp. Nếu dùng Somee, lấy chuỗi kết nối từ trang quản lý cơ sở dữ liệu của tài khoản. Để lưu cấu hình riêng trên máy, có thể sao chép `appsettings.example.json` thành `appsettings.json` nếu chưa có file này, rồi điền khóa `ConnectionStrings:DefaultConnection`. `.gitignore` loại các file cấu hình thật khỏi Git.

Email là tùy chọn. Khi cần kiểm thử, đặt hai biến môi trường `Email__Address` và `Email__AppPassword` trong phiên chạy. Dùng địa chỉ email thuộc quyền quản lý của người kiểm thử.

### 3. Áp dụng migration và mở ứng dụng

Nếu chưa có `dotnet-ef`, cài công cụ dòng lệnh EF Core 10 một lần:

```powershell
dotnet tool install --global dotnet-ef --version "10.0.*"
```

Sau đó chạy trong cùng phiên PowerShell đã cấu hình SQL Server:

```powershell
dotnet ef database update
dotnet run --launch-profile https
```

Mở [https://localhost:7122](https://localhost:7122) hoặc địa chỉ Terminal in ra. Nếu HTTPS cục bộ cảnh báo chứng chỉ phát triển, chạy `dotnet dev-certs https --trust` và mở lại.

## Kiểm thử nhanh

1. Mở `/Genres` để tạo thể loại. Mở `/Movies/Create`, nhập phim, chọn thể loại, đặt ngày phát hành trong tương lai và tải poster. Kiểm tra phim hiện trên trang chủ.
2. Dùng `/Movies/Details/{id}` và `/Movies/Edit/{id}` để xem và sửa phim. Thay `{id}` bằng mã phim trong bảng `Movies`. Khi lưu bản sửa mà không tải ảnh mới, kiểm tra lại poster hiện có.
3. Nhấn **Thêm vào giỏ** hai lần với cùng một phim. Kiểm tra số lượng, đơn giá, thành tiền và tổng tiền, rồi thử xóa một dòng ở `/Movies/Cart`.
4. Thêm lại phim, mở **Thanh toán** và dùng thông tin thử nghiệm, ví dụ `Khách thử nghiệm`, `demo@example.invalid`, `Địa chỉ mẫu`, `0900000000`. Kiểm tra trang xác nhận, giỏ hàng đã trống và bản ghi mới trong `HoaDons`, `ChiTietHoaDons` và `ShippingDetails`.
5. Thu hẹp cửa sổ trình duyệt hoặc bật chế độ điện thoại để kiểm tra poster, lưới phim và nút giỏ hàng.

## Triển khai Somee

Từ `SourceCode`, xuất bản ở chế độ Release:

```powershell
dotnet publish -c Release -o ./publish
```

Trên Somee, cấu hình kết nối SQL Server cho môi trường chạy. Nén **nội dung bên trong** thư mục `publish` để `web.config` nằm ở gốc tệp ZIP. Dùng **Upload and Extract** trong File Manager để giải nén vào thư mục gốc của website. Poster có đường dẫn `/images/...` cần có tệp tương ứng trong `wwwroot/images` trên hosting.

**Website công khai:** [Mở cửa hàng phim trên Somee qua HTTP](http://uehmovie31241026274.somee.com/).

Nếu bấm từ GitHub mà trình duyệt chuyển sang HTTPS hoặc báo lỗi kết nối, sao chép nguyên địa chỉ dưới đây vào thanh địa chỉ, giữ phần `http://`:

```text
http://uehmovie31241026274.somee.com/
```
