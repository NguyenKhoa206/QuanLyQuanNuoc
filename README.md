# Quản Lý Quán Nước

Ứng dụng desktop quản lý bán hàng và vận hành quán nước xây dựng bằng **C# Windows Forms** (`.NET Framework 4.7.2`) và **Microsoft SQL Server**, tổ chức theo kiến trúc **3 lớp** (`GUI` – `BLL` – `DAL` kết hợp `DTO`).

---

## 1. Kiến trúc tổng thể

### Sơ đồ phụ thuộc & luồng xử lý

```mermaid
flowchart TD
    UI["DoAn (Presentation / WinForms UI)"] -->|"Gọi xử lý nghiệp vụ"| BLL["BLL (Business Logic Layer)"]
    BLL -->|"Gọi truy vấn dữ liệu"| DAL["DAL (Data Access Layer)"]
    DAL -->|"ADO.NET (SqlClient)"| DB[("SQL Server: QuanNuoc")]
    UI -.->|"Project Reference & Report DataSource"| DTO["DTO (Data Transfer Objects)"]
    BLL -.->|"Project Reference"| DTO
    DAL -.->|"Project Reference"| DTO
```

### Phân tách trách nhiệm các tầng

| Tầng / Project | Kiểu output | Project tham chiếu | Vai trò & đặc điểm triển khai thực tế |
|---|---|---|---|
| **Presentation (`DoAn`)** | `WinExe` | `BLL`, `DAL`, `DTO` | Hiển thị giao diện WinForms (`Guna.UI2` + control chuẩn + `ReportViewer`), quản lý phiên đăng nhập (`Session.User`), giỏ hàng tạm (`DataTable`) và bắt sự kiện người dùng. Trong code UI thực tế đều gọi qua `BLL`. |
| **Business Logic (`BLL`)** | `Library` | `DAL`, `DTO` | Kiểm tra hợp lệ dữ liệu đầu vào (chuỗi rỗng, giá `> 0`, độ dài mật khẩu `>= 6`), kiểm tra trùng lặp, chặn xóa danh mục còn món, tính thành tiền và điều phối xuống `DAL`. |
| **Data Access (`DAL`)** | `Library` | `DTO` | Mở/đóng kết nối SQL Server tập trung qua `DBConnect`, thực thi câu lệnh T-SQL bằng `SqlCommand` / `SqlDataAdapter`, dùng `SqlTransaction` khi tạo đồng thời `NhanVien` và `TaiKhoan`. |
| **Data Transfer Object (`DTO`)** | `Library` | — | Định nghĩa các lớp mô hình dữ liệu bảng và báo cáo. Phần lớn luồng dữ liệu `DAL ↔ BLL ↔ UI` dùng `DataTable` và tham số rời; `DoanhThuDTO` và `ChiTietViewDTO` được khai báo làm `GenericObjectDataSource` cho ReportViewer. |

---

## 2. Cấu trúc thư mục chi tiết

```text
D:\DoAn\
├── .gitignore                              # Loại trừ .vs/, bin/, obj/, packages/, *.user, *.nupkg...
├── QuanNuoc.sql                            # Script khởi tạo CSDL QuanNuoc, khóa ngoại và dữ liệu mẫu
├── README.md                               # Tài liệu dự án
└── DoAn\
    ├── DoAn.sln                            # Solution Visual Studio 2022 (gồm DoAn, DTO, BLL, DAL)
    ├── DoAn\                               # [GUI] Ứng dụng WinForms khởi chạy chính
    │   ├── App.config                      # Cấu hình runtime .NET Framework 4.7.2
    │   ├── packages.config                 # Danh sách 5 gói NuGet của tầng giao diện
    │   ├── Program.cs                      # Điểm vào ứng dụng, khởi chạy FormDangNhap
    │   ├── Session.cs                      # Lưu trạng thái phiên đăng nhập (Session.User)
    │   ├── Dangnhap.cs / .Designer.cs / .resx
    │   ├── QuanLy\                         # Phân hệ Quản trị (Admin)
    │   │   ├── FormQuanLy.*                # Dashboard điều hướng các form con của Admin
    │   │   ├── QuanLyMenu.*                # Tab quản lý món & tab quản lý danh mục
    │   │   ├── QuanLyNhanVien.*            # Quản lý hồ sơ nhân viên & tài khoản đăng nhập
    │   │   ├── XemDoanhThu.*               # Thống kê doanh thu hóa đơn đã thanh toán
    │   │   ├── LichSuThanhToan.*           # Tra cứu chi tiết lịch sử bán hàng theo ngày
    │   │   ├── ThongTinTaiKhoan.*          # Xem hồ sơ & đổi mật khẩu Admin
    │   │   ├── BaoCaoDoanhThu.rdlc         # Mẫu báo cáo ReportViewer doanh thu
    │   │   └── BaoCaoLichSu.rdlc           # Mẫu báo cáo ReportViewer lịch sử thanh toán
    │   ├── NhanVien\                       # Phân hệ Nhân viên bán hàng
    │   │   ├── FormNhanVien.*              # Dashboard điều hướng các form con của Nhân viên
    │   │   ├── DatNuoc.*                   # Giao diện gọi món theo tab danh mục & giỏ hàng
    │   │   ├── DanhSachHoaDon.*            # Danh sách hóa đơn đã lập
    │   │   ├── FormChiTietHoaDon.*         # Form modal xem chi tiết món theo mã hóa đơn
    │   │   └── HoSoTaiKhoan.*              # Xem hồ sơ & đổi mật khẩu Nhân viên
    │   ├── Properties\
    │   │   ├── AssemblyInfo.cs
    │   │   ├── Resources.resx / .Designer.cs
    │   │   ├── Settings.settings / .Designer.cs
    │   │   └── DataSources\                # Nguồn dữ liệu đối tượng cho ReportViewer (*.datasource)
    │   ├── Resources\                      # Tài nguyên ảnh tĩnh (.jpg, .png, .gif, .jfif) cho UI
    │   └── SqlServerTypes\                 # Loader.cs & native DLL (x86/x64) phục vụ ReportViewer
    ├── BLL\                                # [BLL] 8 lớp nghiệp vụ (*BLL.cs)
    ├── DAL\                                # [DAL] DBConnect.cs & 8 lớp truy xuất dữ liệu (*DAL.cs)
    ├── DTO\                                # [DTO] 9 lớp đối tượng dữ liệu (*DTO.cs)
    └── WindowsFormsApp1\                   # Project WinForms mặc định dư thừa (không thuộc DoAn.sln)
```

---

## 3. Phân tích chi tiết các module & file mã nguồn

### 3.1. Tầng Giao diện (`DoAn/DoAn/`)

#### Khởi chạy & Phiên đăng nhập
| Thành phần | Chức năng chi tiết |
|---|---|
| `Program.cs` | Thiết lập visual styles và khởi chạy `FormDangNhap` (`Dangnhap.cs`). |
| `Dangnhap.cs` (`FormDangNhap`) | Kiểm tra tài khoản/mật khẩu qua `TaiKhoanBLL.Login`, chặn dấu cách ở ô nhập, gán `Session.User`, điều hướng `VaiTro == "Admin"` sang `FormQuanLy` hoặc ngược lại sang `FormNhanVien`. |
| `Session.cs` | Lưu biến tĩnh `public static string User` phục vụ màn hình hồ sơ và đổi mật khẩu. |

#### Phân hệ Quản lý (`DoAn/DoAn/QuanLy/`)
| Form / File | Chức năng chi tiết |
|---|---|
| `FormQuanLy.cs` | Container chính cho `Admin`, nhúng các form con vào `panel_Body` qua `OpenChildForm(...)` và xử lý đăng xuất về `FormDangNhap`. |
| `QuanLyMenu.cs` | Gồm 2 tab: **Món** (CRUD món, tìm kiếm theo tên món/danh mục, chọn trạng thái `Đang bán`/`Ngừng bán`, upload ảnh copy với tên `Guid` vào `Application.StartupPath\Images\`) và **Danh mục** (CRUD danh mục, lọc trực tiếp trên `DataTable`, chặn xóa khi danh mục còn món). |
| `QuanLyNhanVien.cs` | CRUD đồng thời thông tin `NhanVien` và `TaiKhoan`; ẩn/hiện mật khẩu; tự nạp danh sách `ChucVu` theo `VaiTro` (`Admin`: *Quản lý*, *Công tác viên*; `Nhân viên`: *Thu ngân*, *Phục vụ*, *Pha chế*); validate mật khẩu `>= 6` ký tự, SĐT `10` chữ số, email chứa `@` và `.`, kiểm tra trùng email & tên tài khoản. |
| `XemDoanhThu.cs` + `BaoCaoDoanhThu.rdlc` | Mặc định tải toàn bộ doanh thu từ đầu tháng tới hiện tại hoặc toàn bộ lịch sử qua `DoanhThuBLL`; cho phép lọc từ `dtp_from` đến `dtp_to` và render báo cáo `DataSet1` lên `ReportViewer`. |
| `LichSuThanhToan.cs` + `BaoCaoLichSu.rdlc` | Lọc danh sách chi tiết món bán ra theo khoảng ngày (`LichSuThanhToanBLL.GetReport`) với mặc định từ đầu tháng đến hôm nay, hiển thị lên `ReportViewer` (`MaHoaDon`, `NgayLap`, `TenMon`, `SoLuong`, `Gia`, `ThanhTien`). |
| `ThongTinTaiKhoan.cs` | Hiển thị thông tin nhân viên đang đăng nhập (`Session.User`, các ô thông tin khóa chỉnh sửa) và cho phép đổi mật khẩu qua `TaiKhoanBLL.DoiMatKhau`. |

#### Phân hệ Nhân viên (`DoAn/DoAn/NhanVien/`)
| Form / File | Chức năng chi tiết |
|---|---|
| `FormNhanVien.cs` | Container chính cho nhân viên, điều hướng 3 màn hình (`DatNuoc`, `DanhSachHoaDon`, `HoSoTaiKhoan`) trong `panel_Body` và xử lý đăng xuất. |
| `DatNuoc.cs` | Tự động sinh `TabPage` theo bảng `DanhMuc`, render các card món đang bán (`TrangThai = 1`) kèm ảnh từ `Images\`, quản lý giỏ hàng bằng `DataTable gioHang` (hỗ trợ `+`, `-`, `X`, xóa toàn bộ giỏ), tính tổng tiền, hiện hộp thoại xác nhận hóa đơn và ghi nhận vào `HoaDon` + `ChiTietHoaDon` với loại đơn `"Tại quầy"`. |
| `DanhSachHoaDon.cs` | Hiển thị danh sách hóa đơn (`MaHoaDon`, `NgayLap`) lấy từ `HoaDonBLL.GetList()`, có nút `chi tiết` mở `FormChiTietHoaDon`. |
| `FormChiTietHoaDon.cs` | Form modal nhận `maHD`, gọi `ChiTietHoaDonBLL.GetListChiTiet(maHD)` để hiển thị `TenMon`, `SoLuong`, `Gia`, `ThanhTien`. |
| `HoSoTaiKhoan.cs` | Hiển thị hồ sơ cá nhân theo `Session.User` (chỉ đọc) và hỗ trợ đổi mật khẩu tương tự `ThongTinTaiKhoan`. |

#### Tài nguyên & Cấu hình phụ trợ (`DoAn/DoAn/`)
- `Properties/DataSources/`: Chứa `DTO.ChiTietViewDTO.datasource`, `DTO.DoanhThuDTO.datasource`, `DTO.DoanhThuDTO1.datasource` phục vụ thiết kế `.rdlc`.
- `Resources/`: Chứa 12 file ảnh tĩnh (`.jpg`, `.png`, `.gif`, `.jfif`), trong đó 6 ảnh được khai báo qua `Properties/Resources.resx`.
- `SqlServerTypes/`: Chứa `Loader.cs` và các thư viện native `msvcr120.dll`, `SqlServerSpatial140.dll` (`x86` và `x64`) cần thiết cho `Microsoft.SqlServer.Types` và `ReportViewer`.

---

### 3.2. Tầng Nghiệp vụ (`DoAn/BLL/`)

| File / Lớp | Phương thức & trách nhiệm chính |
|---|---|
| `TaiKhoanBLL.cs` | `Login`, `GetAll`, `GetThongTin`, `Insert`, `KiemTraTrungTaiKhoan`, `DoiMatKhau` (kiểm tra mật khẩu cũ, yêu cầu mật khẩu mới `>= 6` ký tự, không trùng mật khẩu cũ, khớp mật khẩu xác nhận). |
| `NhanVienBLL.cs` | `GetAll`, `Insert`, `Update`, `Delete` (kiểm tra tham số không rỗng và `manv >= 0`), `KiemTraTrungEmail`, `KiemTraEmailKhac`. |
| `DanhMucBLL.cs` | `GetAll`, `Insert`, `Update`, `Delete`, `KiemTraTrungTenDM`, `XoaDanhMuc` (đếm số món trong danh mục trước khi cho phép xóa; trả về số món nếu đang được sử dụng). |
| `QuanLyMenuBLL.cs` | `GetAll`, `Insert` (kiểm tra tên khác rỗng và `gia > 0`), `Update`, `Delete`, `Search`, `GetByDanhMuc`, `KiemTraTrungTenMon`. |
| `HoaDonBLL.cs` | `GetList`, `InsertHoaDon` (kiểm tra `maNV > 0`), `InsertCTHD`, `UpdateTongTien`. |
| `ChiTietHoaDonBLL.cs` | `Insert` (kiểm tra `soluong > 0`, tính `thanhtien = soluong * gia`), `GetListChiTiet`. |
| `DoanhThuBLL.cs` | `GetAll`, `GetByDate(from, to)` chuyển tiếp dữ liệu doanh thu đã thanh toán cho `XemDoanhThu`. |
| `LichSuThanhToanBLL.cs` | `GetAll`, `GetReport(fromDate, toDate)` cung cấp dữ liệu báo cáo lịch sử cho `LichSuThanhToan`. |

---

### 3.3. Tầng Truy cập dữ liệu (`DoAn/DAL/`)

| File / Lớp | Trách nhiệm & truy vấn SQL chính |
|---|---|
| `DBConnect.cs` | Khởi tạo `SqlConnection conn` tĩnh trỏ về `Server=Admin-PC\SQLEXPRESS;Database=QuanNuoc;Integrated Security=True;TrustServerCertificate=True;` và cung cấp `Open()`, `Close()`. |
| `TaiKhoanDAL.cs` | Truy vấn bảng `TaiKhoan` (`Login` lấy `VaiTro`, `CheckOldPassword`, `UpdatePassword`, `KiemTraTrungTaiKhoan`) và `JOIN NhanVien` trong `GetThongTin`. |
| `NhanVienDAL.cs` | `LEFT JOIN TaiKhoan` lấy danh sách nhân viên + tài khoản; dùng `SqlTransaction` khi `Insert` vào `NhanVien` (lấy `OUTPUT INSERTED.MaNV`) rồi `TaiKhoan`; cập nhật và xóa đồng bộ hai bảng; kiểm tra trùng email. |
| `DanhMucDAL.cs` | CRUD bảng `DanhMuc`, `DemSoMonAnTrongDanhMuc` trên `Mon`, `KiemTraTrungTenDM` không phân biệt hoa/thường và khoảng trắng. |
| `QuanLyMenuDAL.cs` | `JOIN DanhMuc` lấy danh sách món, tìm kiếm `LIKE` theo tên món hoặc tên danh mục, lọc món đang bán (`TrangThai = 1`), xóa liên đới `ChiTietHoaDon` trước khi xóa `Mon`, kiểm tra trùng tên món. |
| `HoaDonDAL.cs` | `GetList` (`MaHoaDon`, `NgayLap`); `InsertHoaDon` tự tính `SoThuTu` tăng dần theo ngày hiện tại (`CAST(NgayLap AS DATE) = CAST(GETDATE() AS DATE)`), đặt `TrangThai = N'Đã thanh toán'` và trả về `MaHoaDon`; `InsertCTHD`; `UpdateTongTien`. |
| `ChiTietHoaDonDAL.cs` | `Insert` chi tiết hóa đơn và `GetChiTietByMaHD` (`JOIN Mon` lấy `TenMon`, `Gia`). |
| `DoanhThuDAL.cs` | Truy vấn `NgayLap, TongTien` từ `HoaDon` với điều kiện `TrangThai = N'Đã thanh toán'` (tất cả hoặc `BETWEEN @from AND @to`). |
| `LichSuThanhToanDAL.cs` | `JOIN HoaDon`, `ChiTietHoaDon`, `Mon` lấy lịch sử món đã bán toàn bộ (`GetAll`) hoặc theo khoảng ngày (`GetReport`). |

---

### 3.4. Tầng Đối tượng dữ liệu (`DoAn/DTO/`)

| Lớp | Phạm vi | Thuộc tính chính |
|---|---|---|
| `NhanVienDTO` | `public` | `MaNV`, `TenNV`, `GioiTinh`, `DienThoai`, `ChucVu` |
| `TaiKhoanDTO` | `public` | `MaTK`, `TenDangNhap`, `MatKhau`, `VaiTro` |
| `DanhMucDTO` | `internal` | `MaDanhMuc`, `TenDanhMuc` |
| `MonDTO` | `public` | `MaMon`, `TenMon`, `Gia`, `MaDanhMuc`, `HinhAnh`, `TrangThai` |
| `HoaDonDTO` | `public` | `MaHoaDon`, `MaNV`, `NgayLap`, `TongTien`, `TrangThai`, `LoaiDon`, `SoThuTu` |
| `ChiTietHoaDonDTO` | `public` | `MaCTHD`, `MaHoaDon`, `MaMon`, `SoLuong`, `ThanhTien` |
| `GioHangDTO` | `public` | `MaMon`, `TenMon`, `Gia`, `SoLuong`, `ThanhTien` (`=> Gia * SoLuong`) |
| `DoanhThuDTO` | `public` | `MaHoaDon`, `NgayLap`, `TongTien` (dùng làm DataSource báo cáo) |
| `ChiTietViewDTO` | `public` | `MaHoaDon`, `NgayLap`, `TenMon`, `SoLuong`, `Gia`, `ThanhTien` (dùng làm DataSource báo cáo) |

---

## 4. Cơ sở dữ liệu (`QuanNuoc.sql`)

### Sơ đồ quan hệ bảng

```mermaid
erDiagram
    NhanVien ||--o{ TaiKhoan : "MaNV"
    NhanVien ||--o{ HoaDon : "MaNV"
    DanhMuc ||--o{ Mon : "MaDanhMuc"
    HoaDon ||--o{ ChiTietHoaDon : "MaHoaDon"
    Mon ||--o{ ChiTietHoaDon : "MaMon"
```

### Mô tả 6 bảng dữ liệu

| Bảng | Khóa chính | Cột chính | Khóa ngoại |
|---|---|---|---|
| `NhanVien` | `MaNV` (`IDENTITY`) | `TenNV`, `GioiTinh`, `DienThoai`, `Email`, `ChucVu` | — |
| `TaiKhoan` | `MaTK` (`IDENTITY`) | `TenDangNhap` (`UNIQUE`), `MatKhau`, `VaiTro`, `MaNV` | `FK_TaiKhoan_NhanVien` → `NhanVien(MaNV)` |
| `DanhMuc` | `MaDanhMuc` (`IDENTITY`) | `TenDanhMuc` | — |
| `Mon` | `MaMon` (`IDENTITY`) | `TenMon`, `Gia` (`DECIMAL(10,2)`), `MaDanhMuc`, `HinhAnh`, `TrangThai` (`DEFAULT 1`) | `FK_Mon_DanhMuc` → `DanhMuc(MaDanhMuc)` |
| `HoaDon` | `MaHoaDon` (`IDENTITY`) | `MaNV`, `NgayLap` (`DEFAULT GETDATE()`), `TongTien`, `TrangThai`, `LoaiDon`, `SoThuTu` | `FK_HoaDon_NhanVien` → `NhanVien(MaNV)` |
| `ChiTietHoaDon` | `MaCTHD` (`IDENTITY`) | `MaHoaDon`, `MaMon`, `Gia` (`DECIMAL(18,2)`), `SoLuong`, `ThanhTien` | `FK_CTHD_HoaDon` → `HoaDon(MaHoaDon)`, `FK_CTHD_Mon` → `Mon(MaMon)` |

---

## 5. Công nghệ & gói NuGet

- **Ngôn ngữ & Framework**: C#, Windows Forms, `.NET Framework 4.7.2`
- **IDE**: Visual Studio 2022 (`Format Version 12.00`, `VisualStudioVersion = 17.14`)
- **CSDL**: Microsoft SQL Server
- **Gói NuGet** (khai báo tại `DoAn/DoAn/packages.config`):
  - `Guna.UI2.WinForms` (`2.0.4.7`)
  - `ThemeController.ForGunaUI2` (`1.0.0`)
  - `Microsoft.ReportingServices.ReportViewerControl.Winforms` (`150.1652.0`)
  - `Microsoft.SqlServer.Types` (`14.0.314.76`)
  - `Newtonsoft.Json` (`13.0.3`)

---

## 6. Hướng dẫn cài đặt và chạy

### Yêu cầu môi trường
- Hệ điều hành Windows
- Visual Studio (khuyến nghị VS 2022) với workload **.NET desktop development** (`.NET Framework 4.7.2`)
- Microsoft SQL Server (ví dụ SQL Server Express) và SQL Server Management Studio (SSMS)

### Các bước thực hiện

1. **Clone repository**
   ```bash
   git clone https://github.com/NguyenKhoa206/QuanLyQuanNuoc.git
   cd QuanLyQuanNuoc
   ```

2. **Khởi tạo cơ sở dữ liệu**
   - Mở `QuanNuoc.sql` trong SSMS và nhấn **Execute** để tạo database `QuanNuoc`, 6 bảng, các khóa ngoại và dữ liệu mẫu.

3. **Cập nhật chuỗi kết nối SQL Server**
   - Mở `DoAn/DAL/DBConnect.cs` (dòng 13) và đổi `Server=Admin-PC\SQLEXPRESS` thành tên SQL Server instance trên máy của bạn:
     ```csharp
     public static SqlConnection conn = new SqlConnection(
         @"Server=TEN_MAY_CUA_BAN\SQLEXPRESS;Database=QuanNuoc;Integrated Security=True;TrustServerCertificate=True;");
     ```

4. **Khôi phục NuGet & chạy ứng dụng**
   - Mở `DoAn/DoAn.sln` bằng Visual Studio.
   - Chuột phải vào Solution chọn **Restore NuGet Packages** (thư mục `packages/` được `.gitignore` loại trừ khỏi Git).
   - Đặt project `DoAn` làm **Startup Project**, sau đó nhấn **F5** để build và chạy.

---

## 7. Tài khoản đăng nhập mẫu (`QuanNuoc.sql`)

| Tên đăng nhập | Mật khẩu | Vai trò |
|---|---|---|
| `Teo` | `123456` | `Admin` |
| `KietLac` | `123456` | `NhanVien` |
| `Huy` | `123456` | `NhanVien` |
| `Dat` | `123456` | `NhanVien` |
| `Than` | `123456` | `NhanVien` |
| `Vu` | `123456` | `NhanVien` |

---

## 8. Lưu ý kỹ thuật khi vận hành

- **Dữ liệu menu ban đầu:** `QuanNuoc.sql` chỉ seed sẵn 6 nhân viên, 6 tài khoản và 3 danh mục (`Cà phê`, `Trà sữa`, `Nước ép`); bảng `Mon` ban đầu trống — cần đăng nhập tài khoản `Admin` (`Teo`) để thêm món tại màn hình **Quản lý menu**.
- **Ảnh sản phẩm (`Images/`):** Khi thêm/sửa món, ảnh được copy vào `Application.StartupPath\Images\` (nằm trong `bin/Debug/Images/` vốn bị `.gitignore` bỏ qua). Trên máy mới clone code, cần chọn lại ảnh món trong **Quản lý menu**.
- **Báo cáo `.rdlc`:** `BaoCaoDoanhThu.rdlc` và `BaoCaoLichSu.rdlc` được cấu hình `CopyToOutputDirectory = PreserveNewest` để `ReportViewer` đọc theo đường dẫn tương đối `QuanLy\*.rdlc`.
- **Mã nhân viên lập hóa đơn:** Trong `DatNuoc.cs` (`btn_thanhToan_Click`), `maNV` hiện đang gán cố định `1` khi gọi `HoaDonBLL.InsertHoaDon(maNV, loaiDon)`.
- **Project ngoài solution:** `DoAn/WindowsFormsApp1` còn tồn tại trong repo nhưng không nằm trong `DoAn/DoAn.sln`.
