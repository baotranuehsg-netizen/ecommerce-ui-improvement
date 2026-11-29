# Trạm Vali

Website bán vali thực hành ASP.NET Core MVC. Sinh viên Trần Quốc Bảo, MSSV 31241028457, lớp 26C1INF50902702 - ST5.

## Chức năng

- Xem, tìm theo tên và lọc vali theo thể loại.
- Đăng ký và đăng nhập bằng ASP.NET Core Identity. Vai trò Administrator quản lý sản phẩm và thể loại.
- Upload JPG, PNG hoặc WebP tối đa 4 MB, dùng ảnh mặc định khi thêm sản phẩm chưa có ảnh, giữ ảnh khi chỉnh sửa mà không tải ảnh mới.
- Giỏ hàng trong Session, có cập nhật số lượng, xóa và tính tổng từ dữ liệu SQL Server.
- Checkout kiểm tra thông tin giao hàng, lưu đơn và hiển thị xác nhận. Có thể gửi email qua Gmail SMTP nếu cấu hình App Password.
- Dữ liệu demo tùy chọn gồm 6 sản phẩm và 3 thể loại. Ảnh vali tạo bằng ImageGen cho bài thực hành.

## Cấu trúc

| Thư mục | Nội dung |
| --- | --- |
| `SourceCode/31241028457_TranQuocBao/` | Project .NET 10, MVC, Razor, Identity, CSS, ảnh và EF Core Migrations |
| `Report/` | Báo cáo Word và thư mục ảnh minh chứng |

## Chạy local với SQL Server Express

Cần .NET 10 SDK và SQL Server. Cấu hình phát triển mặc định dùng Windows Authentication tới `.\SQLEXPRESS`, cơ sở dữ liệu `TramVali_31241028457`. Từ thư mục `ASP-CORE`, mở PowerShell và chạy:

```powershell
dotnet tool restore
cd SourceCode/31241028457_TranQuocBao
dotnet restore
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet ef database update
dotnet run --launch-profile http
```

Mở địa chỉ ở dòng `Now listening on`. Dùng profile `https` và chứng chỉ phát triển tin cậy nếu cần chụp minh chứng HTTPS theo đề. Nếu SQL Server dùng instance khác, đặt `ConnectionStrings:DefaultConnection` trong User Secrets, tham khảo `appsettings.example.json`.

### Tạo tài khoản quản trị

Mở PowerShell trong thư mục chứa file .csproj. Thay email mẫu bằng email quản trị do bạn chọn. Nếu email đã có trong Identity, lệnh cấp vai trò cho tài khoản đó. Nếu email chưa có, lệnh tạo tài khoản với mật khẩu bạn nhập trong terminal.

```powershell
$env:ASPNETCORE_ENVIRONMENT = 'Development'
$env:Admin__Email = 'admin@example.test'
try {
    $env:Admin__Password = Read-Host 'Mật khẩu quản trị' -MaskInput
    dotnet run --no-launch-profile -- --setup-admin
} finally {
    Remove-Item Env:Admin__Password, Env:Admin__Email -ErrorAction SilentlyContinue
}
```

Đăng nhập để mở **Quản lý sản phẩm** và **Thể loại**. Để nhập dữ liệu bài nộp, dùng một CSDL chưa có dữ liệu demo, tạo 3 thể loại trước rồi tạo ít nhất 5 sản phẩm. Ảnh có sẵn trong `wwwroot/images/` để chọn khi thử chức năng upload.

| Tên gợi ý | Thể loại | Giá | Tệp ảnh |
| --- | --- | ---: | --- |
| Aero Cabin 20 | Vali xách tay | 1.290.000 ₫ | `aero.jpg` |
| Ivory Cabin 20 | Vali xách tay | 1.490.000 ₫ | `ivory.jpg` |
| Sage Voyage 24 | Vali cỡ trung | 1.890.000 ₫ | `sage.jpg` |
| Silver Route 24 | Vali cỡ trung | 2.190.000 ₫ | `silver.jpg` |
| Metro Check 28 | Vali cỡ lớn | 2.490.000 ₫ | `metro.jpg` |
| Dune Check 28 | Vali cỡ lớn | 2.690.000 ₫ | `dune.jpg` |

Khi nhập, chọn ngày phát hành trong tương lai và xếp hạng từ 1 đến 5. Viết tóm tắt có ít nhất 11 ký tự và dùng số nguyên không có dấu phân cách trong ô giá, ví dụ `1290000`.

<details>
<summary>Ảnh minh họa tạo bằng ImageGen</summary>

- `hero.jpg`. Prompt cho ảnh ngang 3:2: chụp quảng cáo một vali cabin vỏ cứng xanh cobalt, tay kéo nhôm, đặt tại nhà ga có vách kính với ánh sáng ban ngày và máy bay mờ ở xa. Không người, chữ hoặc logo.
- `aero.jpg`, `metro.jpg`, `ivory.jpg`, `sage.jpg`, `dune.jpg`, `silver.jpg`. Prompt cho bộ ảnh studio 3 × 2: lần lượt là vali cabin xanh cobalt, vali lớn màu than, vali cabin màu ngà, vali cỡ trung xanh sage, vali lớn màu cát và vali cỡ trung màu bạc. Mỗi vali nằm giữa một ô vuông, chụp góc ba phần tư với nền nhẹ cùng tông. Không chữ hoặc logo.

</details>

### Nạp dữ liệu thử tùy chọn

Dùng một cơ sở dữ liệu riêng khi thử dữ liệu demo. Sau khi áp dụng migration, chạy:

```powershell
$env:Demo__Enabled = 'true'
dotnet run --launch-profile http
```

Ứng dụng chỉ thêm dữ liệu demo khi cả hai bảng thể loại và sản phẩm còn trống. Xóa biến môi trường `Demo__Enabled` sau khi thử.

## Cấu hình Somee và email

Tạo cơ sở dữ liệu SQL Server trên Somee, cấu hình chuỗi kết nối qua User Secrets khi làm việc local hoặc cấu hình riêng trên hosting. Đặt khóa `ConnectionStrings:DefaultConnection` rồi chạy `dotnet ef database update` để tạo bảng trên đúng CSDL đích. Dùng cùng cấu hình SQL Server khi tạo quản trị cho bản triển khai.

Thiết lập `Email:Address` và `Email:AppPassword` nếu dùng Gmail. Khi SMTP không được cấu hình hoặc gửi thất bại, đơn hàng đã ghi vẫn được xác nhận trên website. Không đưa cấu hình chứa thông tin đăng nhập, thư mục publish, file ảnh upload thực tế hoặc dữ liệu khách hàng vào GitHub.

```powershell
dotnet publish -c Release -o ./publish
```

Trên hosting IIS, cấu hình các khóa bí mật bằng biến môi trường hoặc tệp cấu hình riêng được giữ trên hosting. Nén **nội dung** trong thư mục `publish` sao cho `web.config` nằm ở gốc ZIP. Thư mục upload cần quyền ghi cho ứng dụng. Sau khi chạy, kiểm tra tên miền, dữ liệu SQL Server, ảnh, giỏ và checkout bằng dữ liệu giả.
