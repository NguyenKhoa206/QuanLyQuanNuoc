# Quản Lý Quán Nước

Ứng dụng desktop quản lý bán hàng và vận hành quán nước xây dựng bằng **C# Windows Forms** (`.NET Framework 4.7.2`) và **SQL Server**, tổ chức theo kiến trúc 3 lớp (`DTO` – `DAL` – `BLL` – `GUI`).

## Chức năng chính

Ứng dụng phân quyền sau khi đăng nhập (`FormDangNhap`) thành hai phân hệ:

### Phân hệ Quản lý (`Admin` – `FormQuanLy`)
- **Quản lý menu & danh mục (`QuanLyMenu`)**: thêm, sửa, xóa, tìm kiếm món và danh mục; chọn ảnh minh họa cho món; bật/tắt trạng thái `Đang bán` / `Ngừng bán`.
- **Quản lý nhân viên (`QuanLyNhanVien`)**: thêm, sửa, xóa hồ sơ nhân viên và tài khoản đăng nhập (phân vai trò `Admin` / `Nhân viên`).
- **Xem doanh thu (`XemDoanhThu`)**: thống kê doanh thu theo khoảng ngày hoặc toàn bộ thời gian, hiển thị báo cáo bằng ReportViewer (`BaoCaoDoanhThu.rdlc`).
- **Lịch sử thanh toán (`LichSuThanhToan`)**: lọc lịch sử hóa đơn theo khoảng ngày và xuất báo cáo bằng ReportViewer (`BaoCaoLichSu.rdlc`).
- **Thông tin tài khoản (`ThongTinTaiKhoan`)**: xem thông tin cá nhân và đổi mật khẩu.

### Phân hệ Nhân viên (`NhanVien` – `FormNhanVien`)
- **Đặt nước (`DatNuoc`)**: hiển thị menu đang bán theo từng tab danh mục; thêm món vào giỏ hàng, tăng/giảm số lượng, xóa món hoặc xóa toàn bộ giỏ; xác nhận hóa đơn và lưu giao dịch (`Tại quầy`).
- **Danh sách hóa đơn (`DanhSachHoaDon`, `FormChiTietHoaDon`)**: xem danh sách hóa đơn đã lập và chi tiết từng món trong hóa đơn.
- **Hồ sơ tài khoản (`HoSoTaiKhoan`)**: xem thông tin cá nhân và đổi mật khẩu.

## Công nghệ & thư viện

- **Nền tảng**: Windows Forms, `.NET Framework 4.7.2`
- **IDE**: Visual Studio (solution `DoAn/DoAn.sln` định dạng Visual Studio 2022 / v17)
- **Cơ sở dữ liệu**: Microsoft SQL Server
- **Gói NuGet** (khai báo trong `DoAn/DoAn/packages.config`):
  - `Guna.UI2.WinForms` (`2.0.4.7`)
  - `ThemeController.ForGunaUI2` (`1.0.0`)
  - `Microsoft.ReportingServices.ReportViewerControl.Winforms` (`150.1652.0`)
  - `Microsoft.SqlServer.Types` (`14.0.314.76`)
  - `Newtonsoft.Json` (`13.0.3`)

## Cấu trúc dự án

```text
DoAn/
├── QuanNuoc.sql                  # Script tạo CSDL QuanNuoc, khóa ngoại và dữ liệu mẫu
├── .gitignore
└── DoAn/
    ├── DoAn.sln                  # File Solution chính
    ├── DTO/                      # Các lớp đối tượng truyền dữ liệu (*DTO.cs)
    ├── DAL/                      # Kết nối SQL Server (DBConnect.cs) & truy vấn dữ liệu (*DAL.cs)
    ├── BLL/                      # Xử lý nghiệp vụ (*BLL.cs)
    └── DoAn/                     # Giao diện WinForms (GUI), báo cáo .rdlc, Resources & SqlServerTypes
```

> **Ghi chú:** Thư mục `DoAn/WindowsFormsApp1` tồn tại trong repository nhưng không nằm trong `DoAn/DoAn.sln`.

## Hướng dẫn cài đặt và chạy

### Yêu cầu môi trường
- Hệ điều hành Windows
- Visual Studio (khuyến nghị VS 2022) có workload **.NET desktop development** (`.NET Framework 4.7.2`)
- SQL Server (ví dụ SQL Server Express) và SQL Server Management Studio (SSMS)

### Các bước thực hiện

1. **Clone repository**
   ```bash
   git clone https://github.com/NguyenKhoa206/QuanLyQuanNuoc.git
   cd QuanLyQuanNuoc
   ```

2. **Khởi tạo cơ sở dữ liệu**
   - Mở file `QuanNuoc.sql` trong SSMS và nhấn **Execute** để tạo database `QuanNuoc`, các bảng (`NhanVien`, `TaiKhoan`, `DanhMuc`, `Mon`, `HoaDon`, `ChiTietHoaDon`) cùng dữ liệu mẫu ban đầu.

3. **Cấu hình chuỗi kết nối SQL Server**
   - Mở `DoAn/DAL/DBConnect.cs` và sửa dòng `conn` cho đúng tên SQL Server instance trên máy của bạn:
     ```csharp
     public static SqlConnection conn = new SqlConnection(
         @"Server=TEN_MAY_CUA_BAN\SQLEXPRESS;Database=QuanNuoc;Integrated Security=True;TrustServerCertificate=True;");
     ```
   - *(Mặc định trong repo đang trỏ tới `Server=Admin-PC\SQLEXPRESS`.)*

4. **Khôi phục NuGet & chạy ứng dụng**
   - Mở `DoAn/DoAn.sln` bằng Visual Studio.
   - Chuột phải vào Solution chọn **Restore NuGet Packages** (thư mục `packages/` được bỏ qua trong `.gitignore` nên cần restore trước khi build).
   - Đảm bảo project `DoAn` được đặt làm **Startup Project**, sau đó nhấn **F5** hoặc **Start** để build và chạy.

## Tài khoản đăng nhập mẫu

Được tạo sẵn trong `QuanNuoc.sql`:

| Tên đăng nhập | Mật khẩu | Vai trò |
|---|---|---|
| `Teo` | `123456` | `Admin` |
| `KietLac` | `123456` | `NhanVien` |
| `Huy` | `123456` | `NhanVien` |
| `Dat` | `123456` | `NhanVien` |
| `Than` | `123456` | `NhanVien` |
| `Vu` | `123456` | `NhanVien` |

## Lưu ý khi sử dụng

- `QuanNuoc.sql` khởi tạo sẵn nhân viên, tài khoản và 3 danh mục (`Cà phê`, `Trà sữa`, `Nước ép`), chưa có sẵn dữ liệu món (`Mon`). Bạn có thể đăng nhập tài khoản `Admin` (`Teo`) để thêm món trong mục **Quản lý menu**.
- Ảnh sản phẩm khi tải lên sẽ được copy vào thư mục `Images/` nằm cạnh file thực thi (`Application.StartupPath\Images\`, tức trong `bin/Debug/Images/`). Do thư mục `bin/` bị `.gitignore` bỏ qua, khi chạy trên máy mới bạn cần chọn lại ảnh món trong màn hình **Quản lý menu**.
- Hai file mẫu báo cáo `DoAn/DoAn/QuanLy/BaoCaoDoanhThu.rdlc` và `DoAn/DoAn/QuanLy/BaoCaoLichSu.rdlc` đã được cấu hình `CopyToOutputDirectory = PreserveNewest` để `ReportViewer` nạp đúng đường dẫn khi chạy.
