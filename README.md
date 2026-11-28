# Quản Lý Quán Nước

Ứng dụng desktop quản lý bán hàng và vận hành quán nước được xây dựng trên nền tảng **C# Windows Forms** (`.NET Framework 4.7.2`) kết hợp **Microsoft SQL Server**, thiết kế theo kiến trúc **3 lớp** (`GUI` – `BLL` – `DAL` cùng tầng `DTO`).

---

## Mục lục

- [1. Các chức năng của dự án](#1-các-chức-năng-của-dự-án)
- [2. Công nghệ sử dụng chi tiết](#2-công-nghệ-sử-dụng-chi-tiết)
- [3. Cấu trúc thư mục chi tiết](#3-cấu-trúc-thư-mục-chi-tiết)
- [4. Cơ sở dữ liệu (`QuanNuoc.sql`)](#4-cơ-sở-dữ-liệu-quannuocsql)
- [5. Cách chạy dự án](#5-cách-chạy-dự-án)
- [6. Tài khoản mẫu & Lưu ý khi vận hành](#6-tài-khoản-mẫu--lưu-ý-khi-vận-hành)

---

## 1. Các chức năng của dự án

Hệ thống xác thực người dùng qua màn hình đăng nhập (`FormDangNhap`) và phân quyền điều hướng thành **2 phân hệ** theo cột `VaiTro` (`Admin` và `NhanVien`):

### 1.1. Đăng nhập & Phân quyền (`FormDangNhap`)
- Kiểm tra tên đăng nhập và mật khẩu đối chiếu với bảng `TaiKhoan` trong SQL Server.
- Chặn nhập ký tự khoảng trắng (`Space`) ở ô tài khoản và mật khẩu.
- Lưu tên tài khoản đang đăng nhập vào `Session.User` để dùng cho màn hình hồ sơ/đổi mật khẩu.
- Tự động mở giao diện tương ứng:
  - `VaiTro == "Admin"` → mở `FormQuanLy`.
  - Vai trò khác (`NhanVien`) → mở `FormNhanVien`.

### 1.2. Phân hệ Quản lý (`Admin` – `FormQuanLy`)
1. **Quản lý thực đơn & danh mục (`QuanLyMenu`)**
   - **Quản lý Món (Tab 1):**
     - Thêm, sửa, xóa món đồ uống/thức ăn (`TenMon`, `Gia`, `MaDanhMuc`, `HinhAnh`, `TrangThai`).
     - Chọn trạng thái kinh doanh: `Đang bán` (`true`) hoặc `Ngừng bán` (`false`).
     - Tải ảnh từ máy tính: tự động copy vào thư mục `Images/` cạnh file chạy (`.exe`) với tên tệp `Guid`.
     - Tìm kiếm trực tiếp theo tên món hoặc tên danh mục; kiểm tra trùng tên món (không phân biệt hoa/thường và khoảng trắng thừa).
   - **Quản lý Danh mục (Tab 2):**
     - Thêm, sửa, xóa và tìm kiếm danh mục đồ uống.
     - Kiểm tra trùng tên danh mục.
     - Bảo vệ toàn vẹn dữ liệu: không cho phép xóa danh mục nếu danh mục đó đang chứa món.

2. **Quản lý nhân viên & tài khoản (`QuanLyNhanVien`)**
   - Hiển thị danh sách nhân viên kết hợp thông tin tài khoản (`TenDangNhap`, `MatKhau`, `VaiTro`).
   - Thêm, sửa, xóa đồng bộ giữa bảng `NhanVien` và `TaiKhoan` (thao tác thêm sử dụng `SqlTransaction` để đảm bảo cả hai bảng cùng thành công hoặc cùng rollback).
   - Tự động cập nhật danh sách chức vụ theo vai trò:
     - `Admin`: *Quản lý*, *Công tác viên*.
     - `Nhân viên` (`NhanVien`): *Thu ngân*, *Phục vụ*, *Pha chế*.
   - Kiểm tra dữ liệu đầu vào: mật khẩu tối thiểu `6` ký tự, số điện thoại đúng `10` chữ số, email đúng định dạng (`@` và `.`), chống trùng email và tên tài khoản; hỗ trợ bật/tắt ẩn mật khẩu.

3. **Xem doanh thu (`XemDoanhThu`)**
   - Thống kê các hóa đơn có trạng thái `Đã thanh toán`.
   - Hỗ trợ xem toàn bộ doanh thu hoặc lọc theo khoảng thời gian (`Từ ngày` – `Đến ngày`), kèm nút đặt lại bộ lọc về mặc định (từ ngày đầu tháng đến hôm nay).
   - Hiển thị báo cáo bằng **ReportViewer** qua mẫu `BaoCaoDoanhThu.rdlc` (`NgayLap`, `TongTien`).

4. **Lịch sử thanh toán (`LichSuThanhToan`)**
   - Tra cứu chi tiết từng món đã bán trong các hóa đơn theo khoảng ngày (mặc định từ ngày đầu tháng đến hôm nay).
   - Hiển thị báo cáo bằng **ReportViewer** qua mẫu `BaoCaoLichSu.rdlc` (`MaHoaDon`, `NgayLap`, `TenMon`, `SoLuong`, `Gia`, `ThanhTien`).

5. **Thông tin tài khoản (`ThongTinTaiKhoan`)**
   - Hiển thị thông tin cá nhân của người đang đăng nhập (`TenDangNhap`, `TenNV`, `DienThoai`, `Email`, `ChucVu`) ở chế độ chỉ đọc.
   - Đổi mật khẩu với đầy đủ kiểm tra: đúng mật khẩu cũ, mật khẩu mới `>= 6` ký tự, không trùng mật khẩu cũ và khớp mật khẩu xác nhận.

### 1.3. Phân hệ Nhân viên (`NhanVien` – `FormNhanVien`)
1. **Đặt nước / Bán hàng tại quầy (`DatNuoc`)**
   - Tự động tải danh sách danh mục thành các tab (`TabPage`) và hiển thị thẻ món đang bán (`TrangThai = 1`) gồm hình ảnh, tên món và giá bán.
   - Nhấn vào thẻ món để thêm vào giỏ hàng tạm (`DataTable gioHang`).
   - Điều chỉnh giỏ hàng trực tiếp trên lưới: tăng (`+`), giảm (`-`, tự xóa dòng nếu số lượng về `0`), xóa từng món (`X`) hoặc nhấn **Xóa tất cả**; tự động tính lại tổng tiền.
   - Nhấn **Thanh toán**: hiển thị hộp thoại hóa đơn tóm tắt để nhân viên xác nhận, sau đó lưu hóa đơn vào `HoaDon` (tự sinh `SoThuTu` tăng dần theo từng ngày, trạng thái `Đã thanh toán`, loại đơn `Tại quầy`) và từng dòng vào `ChiTietHoaDon`.

2. **Danh sách hóa đơn (`DanhSachHoaDon` & `FormChiTietHoaDon`)**
   - Hiển thị danh sách hóa đơn đã lập (`Mã hóa đơn`, `Ngày lập`).
   - Nhấn nút `chi tiết` ở từng dòng để mở `FormChiTietHoaDon` xem danh sách món, số lượng, đơn giá và thành tiền.

3. **Hồ sơ tài khoản (`HoSoTaiKhoan`)**
   - Xem hồ sơ nhân viên đang đăng nhập (chỉ đọc) và đổi mật khẩu cá nhân.

---

## 2. Công nghệ sử dụng chi tiết

| Hạng mục | Công nghệ / Thư viện | Phiên bản / Chi tiết trong dự án |
|---|---|---|
| **Ngôn ngữ lập trình** | C# | Mã nguồn cho WinForms Desktop trên .NET Framework |
| **Nền tảng (.NET)** | .NET Framework | `v4.7.2` (khai báo đồng bộ trong `App.config` và 4 file `.csproj`) |
| **Framework giao diện** | Windows Forms (WinForms) | Ứng dụng Desktop (`OutputType: WinExe` cho `DoAn`) |
| **Thư viện UI mở rộng** | `Guna.UI2.WinForms` | `2.0.4.7` (dùng `Guna2Button`, `Guna2GradientButton`, `Guna2TextBox`, `Guna2CirclePictureBox` ở `Dangnhap`, `FormQuanLy`, `FormNhanVien`) |
| **Hỗ trợ theme UI** | `ThemeController.ForGunaUI2` | `1.0.0` (khai báo trong `packages.config`) |
| **Hệ thống báo cáo** | `Microsoft.ReportingServices.ReportViewerControl.Winforms` | `150.1652.0` kết hợp mẫu báo cáo `.rdlc` (`BaoCaoDoanhThu.rdlc`, `BaoCaoLichSu.rdlc`) và `GenericObjectDataSource` |
| **Thư viện kiểu dữ liệu SQL** | `Microsoft.SqlServer.Types` | `14.0.314.76` kèm native DLL (`SqlServerSpatial140.dll`, `msvcr120.dll` bản `x86` & `x64` qua `SqlServerTypes/Loader.cs`) phục vụ ReportViewer |
| **Xử lý JSON** | `Newtonsoft.Json` | `13.0.3` (khai báo trong `packages.config`) |
| **Cơ sở dữ liệu** | Microsoft SQL Server | Database `QuanNuoc` khởi tạo bằng `QuanNuoc.sql` |
| **Kết nối & truy vấn DB** | ADO.NET (`System.Data.SqlClient`) | `SqlConnection`, `SqlCommand`, `SqlDataAdapter`, `SqlTransaction` |
| **Kiến trúc phần mềm** | 3-Layer Architecture (`GUI` – `BLL` – `DAL` + `DTO`) | Tách biệt giao diện, xử lý nghiệp vụ, truy xuất dữ liệu và đối tượng truyền dữ liệu |
| **IDE & Quản lý gói** | Visual Studio 2022 & NuGet | Solution `DoAn.sln` định dạng VS 2022 (`v17.14`), quản lý gói qua `packages.config` |

### Sơ đồ kiến trúc 3 lớp

```mermaid
flowchart TD
    UI["DoAn (GUI - WinForms / Guna.UI2 / ReportViewer)"] -->|"Gọi nghiệp vụ (*BLL)"| BLL["BLL (Business Logic Layer)"]
    BLL -->|"Gọi truy vấn (*DAL)"| DAL["DAL (Data Access Layer - ADO.NET)"]
    DAL -->|"T-SQL / SqlClient"| DB[("SQL Server: QuanNuoc")]
    UI -.->|"Project Reference & DataSource (.rdlc)"| DTO["DTO (Data Transfer Objects)"]
    BLL -.->|"Project Reference"| DTO
    DAL -.->|"Project Reference"| DTO
```

> **Đặc điểm triển khai thực tế:** Trong `.csproj`, `DoAn` có reference tới `BLL`, `DAL`, `DTO`, nhưng mã nguồn form UI đều gọi qua `BLL`. Dữ liệu trao đổi giữa `DAL ↔ BLL ↔ GUI` chủ yếu dùng `DataTable` và tham số rời; các lớp `DTO` (`DoanhThuDTO`, `ChiTietViewDTO`) được dùng làm `GenericObjectDataSource` cho ReportViewer.

---

## 3. Cấu trúc thư mục chi tiết

```text
DoAn/                                       # Thư mục gốc repository
├── .gitignore                              # Bỏ qua .vs/, bin/, obj/, packages/, *.user, *.nupkg...
├── QuanNuoc.sql                            # Script SQL tạo CSDL QuanNuoc, khóa ngoại và dữ liệu mẫu
├── README.md                               # Tài liệu hướng dẫn và mô tả dự án
└── DoAn/                                   # Thư mục chứa Visual Studio Solution
    ├── DoAn.sln                            # Solution chính (liên kết 4 project: DoAn, DTO, BLL, DAL)
    │
    ├── DoAn/                               # [Tầng GUI] Project khởi chạy chính (WinExe, .NET 4.7.2)
    │   ├── DoAn.csproj                     # Khai báo reference NuGet, project, Resources, .rdlc, SqlServerTypes
    │   ├── App.config                      # Cấu hình supportedRuntime .NETFramework v4.7.2
    │   ├── packages.config                 # Danh sách 5 gói NuGet sử dụng
    │   ├── Program.cs                      # Entry point chạy FormDangNhap
    │   ├── Session.cs                      # Lưu tên đăng nhập phiên hiện tại (Session.User)
    │   ├── Dangnhap.cs                     # Logic đăng nhập & phân quyền Admin / NhanVien
    │   ├── Dangnhap.Designer.cs            # Giao diện màn hình đăng nhập (Guna.UI2)
    │   ├── Dangnhap.resx
    │   │
    │   ├── QuanLy/                         # Các màn hình & báo cáo dành cho Quản lý (Admin)
    │   │   ├── FormQuanLy.cs / .Designer.cs / .resx          # Khung điều hướng chính của Admin
    │   │   ├── QuanLyMenu.cs / .Designer.cs / .resx          # CRUD món ăn & danh mục, tìm kiếm, upload ảnh
    │   │   ├── QuanLyNhanVien.cs / .Designer.cs / .resx      # CRUD nhân viên & tài khoản đăng nhập
    │   │   ├── XemDoanhThu.cs / .Designer.cs / .resx         # Thống kê doanh thu hóa đơn đã thanh toán
    │   │   ├── LichSuThanhToan.cs / .Designer.cs / .resx     # Tra cứu lịch sử bán hàng theo khoảng ngày
    │   │   ├── ThongTinTaiKhoan.cs / .Designer.cs / .resx    # Xem thông tin & đổi mật khẩu Admin
    │   │   ├── BaoCaoDoanhThu.rdlc                           # Mẫu báo cáo ReportViewer doanh thu
    │   │   └── BaoCaoLichSu.rdlc                             # Mẫu báo cáo ReportViewer lịch sử thanh toán
    │   │
    │   ├── NhanVien/                       # Các màn hình dành cho Nhân viên bán hàng
    │   │   ├── FormNhanVien.cs / .Designer.cs / .resx        # Khung điều hướng chính của Nhân viên
    │   │   ├── DatNuoc.cs / .Designer.cs / .resx             # Màn hình order theo tab danh mục & giỏ hàng
    │   │   ├── DanhSachHoaDon.cs / .Designer.cs / .resx      # Danh sách hóa đơn đã lập
    │   │   ├── FormChiTietHoaDon.cs / .Designer.cs / .resx   # Cửa sổ xem chi tiết từng món trong hóa đơn
    │   │   └── HoSoTaiKhoan.cs / .Designer.cs / .resx        # Xem thông tin & đổi mật khẩu Nhân viên
    │   │
    │   ├── Properties/                     # Cấu hình assembly, resources, settings & Report DataSources
    │   │   ├── AssemblyInfo.cs
    │   │   ├── Resources.resx / Resources.Designer.cs
    │   │   ├── Settings.settings / Settings.Designer.cs
    │   │   └── DataSources/
    │   │       ├── DTO.ChiTietViewDTO.datasource
    │   │       ├── DTO.DoanhThuDTO.datasource
    │   │       └── DTO.DoanhThuDTO1.datasource
    │   │
    │   ├── Resources/                      # 12 file ảnh tài nguyên UI (.jpg, .png, .gif, .jfif)
    │   └── SqlServerTypes/                 # Nạp DLL không gian SQL Server cho ReportViewer
    │       ├── Loader.cs                   # Hàm LoadNativeAssemblies(rootApplicationPath)
    │       ├── readme.htm
    │       ├── x64/ (SqlServerSpatial140.dll, msvcr120.dll)
    │       └── x86/ (SqlServerSpatial140.dll, msvcr120.dll)
    │
    ├── BLL/                                # [Tầng Nghiệp vụ] Class Library (.NET 4.7.2)
    │   ├── BLL.csproj
    │   ├── Properties/AssemblyInfo.cs
    │   ├── TaiKhoanBLL.cs                  # Nghiệp vụ đăng nhập, hồ sơ, kiểm tra trùng TK & đổi mật khẩu
    │   ├── NhanVienBLL.cs                  # Nghiệp vụ quản lý nhân viên & kiểm tra trùng email
    │   ├── DanhMucBLL.cs                   # Nghiệp vụ danh mục & kiểm tra ràng buộc món trước khi xóa
    │   ├── QuanLyMenuBLL.cs                # Nghiệp vụ CRUD món, tìm kiếm & kiểm tra trùng tên món
    │   ├── HoaDonBLL.cs                    # Nghiệp vụ tạo hóa đơn, thêm chi tiết & cập nhật tổng tiền
    │   ├── ChiTietHoaDonBLL.cs             # Nghiệp vụ tính thành tiền & lấy chi tiết hóa đơn
    │   ├── DoanhThuBLL.cs                  # Nghiệp vụ lấy dữ liệu doanh thu toàn bộ / theo ngày
    │   └── LichSuThanhToanBLL.cs           # Nghiệp vụ lấy lịch sử thanh toán toàn bộ / theo ngày
    │
    ├── DAL/                                # [Tầng Truy cập dữ liệu] Class Library (.NET 4.7.2)
    │   ├── DAL.csproj
    │   ├── Properties/AssemblyInfo.cs
    │   ├── DBConnect.cs                    # Quản lý SqlConnection dùng chung & Open()/Close()
    │   ├── TaiKhoanDAL.cs                  # Truy vấn đăng nhập, mật khẩu & thông tin tài khoản
    │   ├── NhanVienDAL.cs                  # CRUD NhanVien + TaiKhoan (dùng SqlTransaction khi Insert)
    │   ├── DanhMucDAL.cs                   # CRUD DanhMuc & đếm số món thuộc danh mục
    │   ├── QuanLyMenuDAL.cs                # CRUD Mon, tìm kiếm LIKE & lọc món đang bán (TrangThai = 1)
    │   ├── HoaDonDAL.cs                    # Tạo HoaDon (tự tăng SoThuTu theo ngày), cập nhật TongTien
    │   ├── ChiTietHoaDonDAL.cs             # Thêm & truy vấn chi tiết hóa đơn (JOIN bảng Mon)
    │   ├── DoanhThuDAL.cs                  # Truy vấn HoaDon đã thanh toán phục vụ thống kê
    │   └── LichSuThanhToanDAL.cs           # JOIN HoaDon - ChiTietHoaDon - Mon xuất lịch sử bán hàng
    │
    ├── DTO/                                # [Tầng Đối tượng] Class Library (.NET 4.7.2)
    │   ├── DTO.csproj
    │   ├── Properties/AssemblyInfo.cs
    │   ├── NhanVienDTO.cs                  # MaNV, TenNV, GioiTinh, DienThoai, ChucVu
    │   ├── TaiKhoanDTO.cs                  # MaTK, TenDangNhap, MatKhau, VaiTro
    │   ├── DanhMucDTO.cs                   # (internal) MaDanhMuc, TenDanhMuc
    │   ├── MonDTO.cs                       # MaMon, TenMon, Gia, MaDanhMuc, HinhAnh, TrangThai
    │   ├── HoaDonDTO.cs                    # MaHoaDon, MaNV, NgayLap, TongTien, TrangThai, LoaiDon, SoThuTu
    │   ├── ChiTietHoaDonDTO.cs             # MaCTHD, MaHoaDon, MaMon, SoLuong, ThanhTien
    │   ├── GioHangDTO.cs                   # MaMon, TenMon, Gia, SoLuong, ThanhTien
    │   ├── DoanhThuDTO.cs                  # MaHoaDon, NgayLap, TongTien
    │   └── ChiTietViewDTO.cs               # MaHoaDon, NgayLap, TenMon, SoLuong, Gia, ThanhTien
    │
    └── WindowsFormsApp1/                   # Project WinForms mẫu còn sót lại (không thuộc DoAn.sln)
```

---

## 4. Cơ sở dữ liệu (`QuanNuoc.sql`)

```mermaid
erDiagram
    NhanVien ||--o{ TaiKhoan : "MaNV"
    NhanVien ||--o{ HoaDon : "MaNV"
    DanhMuc ||--o{ Mon : "MaDanhMuc"
    HoaDon ||--o{ ChiTietHoaDon : "MaHoaDon"
    Mon ||--o{ ChiTietHoaDon : "MaMon"
```

| Bảng | Khóa chính | Các cột dữ liệu | Khóa ngoại |
|---|---|---|---|
| `NhanVien` | `MaNV` (`IDENTITY`) | `TenNV`, `GioiTinh`, `DienThoai`, `Email`, `ChucVu` | — |
| `TaiKhoan` | `MaTK` (`IDENTITY`) | `TenDangNhap` (`UNIQUE`), `MatKhau`, `VaiTro`, `MaNV` | `FK_TaiKhoan_NhanVien` → `NhanVien(MaNV)` |
| `DanhMuc` | `MaDanhMuc` (`IDENTITY`) | `TenDanhMuc` | — |
| `Mon` | `MaMon` (`IDENTITY`) | `TenMon`, `Gia` (`DECIMAL(10,2)`), `MaDanhMuc`, `HinhAnh`, `TrangThai` (`BIT`, mặc định `1`) | `FK_Mon_DanhMuc` → `DanhMuc(MaDanhMuc)` |
| `HoaDon` | `MaHoaDon` (`IDENTITY`) | `MaNV`, `NgayLap` (`DEFAULT GETDATE()`), `TongTien`, `TrangThai`, `LoaiDon`, `SoThuTu` | `FK_HoaDon_NhanVien` → `NhanVien(MaNV)` |
| `ChiTietHoaDon` | `MaCTHD` (`IDENTITY`) | `MaHoaDon`, `MaMon`, `Gia` (`DECIMAL(18,2)`), `SoLuong`, `ThanhTien` | `FK_CTHD_HoaDon` → `HoaDon(MaHoaDon)`, `FK_CTHD_Mon` → `Mon(MaMon)` |

---

## 5. Cách chạy dự án

### 5.1. Yêu cầu cài đặt
- **Hệ điều hành:** Windows 10 / 11
- **IDE:** Visual Studio 2022 (hoặc phiên bản có cài workload **.NET desktop development** và **.NET Framework 4.7.2 targeting pack**)
- **CSDL:** Microsoft SQL Server (ví dụ SQL Server Express) và **SQL Server Management Studio (SSMS)**

### 5.2. Các bước cài đặt & khởi chạy

#### Bước 1: Clone mã nguồn
```bash
git clone https://github.com/NguyenKhoa206/QuanLyQuanNuoc.git
cd QuanLyQuanNuoc
```

#### Bước 2: Khởi tạo cơ sở dữ liệu
1. Mở **SSMS** và kết nối tới SQL Server trên máy của bạn (ghi nhớ tên **Server name**, ví dụ `DESKTOP-XYZ\SQLEXPRESS` hoặc `localhost\SQLEXPRESS`).
2. Mở file `QuanNuoc.sql` trong thư mục gốc của repo.
3. Nhấn **Execute** (`F5`) để tạo database `QuanNuoc`, toàn bộ 6 bảng, khóa ngoại và dữ liệu mẫu.

#### Bước 3: Cấu hình chuỗi kết nối SQL Server
Mở file `DoAn/DAL/DBConnect.cs` (dòng 13) và sửa giá trị `Server=...` thành tên SQL Server trên máy bạn:

- **Nếu đăng nhập SQL Server bằng Windows Authentication (mặc định):**
  ```csharp
  public static SqlConnection conn = new SqlConnection(
      @"Server=TEN_MAY_CUA_BAN\SQLEXPRESS;Database=QuanNuoc;Integrated Security=True;TrustServerCertificate=True;");
  ```
- **Nếu đăng nhập bằng tài khoản SQL Server (`sa`):**
  ```csharp
  public static SqlConnection conn = new SqlConnection(
      @"Server=TEN_MAY_CUA_BAN\SQLEXPRESS;Database=QuanNuoc;User ID=sa;Password=MAT_KHAU_CUA_BAN;TrustServerCertificate=True;");
  ```
*(Giá trị gốc trong repo đang là `Server=Admin-PC\SQLEXPRESS`.)*

#### Bước 4: Mở Solution & Khôi phục gói NuGet
1. Mở file `DoAn/DoAn.sln` bằng **Visual Studio**.
2. Trong cửa sổ **Solution Explorer**, chuột phải vào Solution `DoAn` → chọn **Restore NuGet Packages** (do thư mục `packages/` được `.gitignore` loại trừ khỏi Git nên cần khôi phục trước khi build để tải `Guna.UI2.WinForms`, `ReportViewer`, `Microsoft.SqlServer.Types`, `Newtonsoft.Json`...).
   - *Nếu trình thiết kế hoặc build vẫn báo thiếu DLL, mở **Tools → NuGet Package Manager → Package Manager Console** và chạy:*
     ```powershell
     Update-Package -reinstall
     ```
3. Kiểm tra project `DoAn` đang được đặt làm **Startup Project** (tên project `DoAn` được in đậm; nếu chưa, chuột phải vào project `DoAn` → chọn **Set as Startup Project**).

#### Bước 5: Build & Chạy ứng dụng
- Chọn cấu hình `Debug` | `Any CPU` (hoặc `Release`).
- Nhấn **Build → Rebuild Solution** (`Ctrl+Shift+B`) để đảm bảo 4 project `DTO`, `DAL`, `BLL`, `DoAn` biên dịch thành công.
- Nhấn **F5** (hoặc nút **Start**) để chạy chương trình.

---

## 6. Tài khoản mẫu & Lưu ý khi vận hành

### Tài khoản đăng nhập sẵn trong `QuanNuoc.sql`

| Tên đăng nhập | Mật khẩu | Vai trò | Màn hình sau đăng nhập |
|---|---|---|---|
| `Teo` | `123456` | `Admin` | `FormQuanLy` |
| `KietLac` | `123456` | `NhanVien` | `FormNhanVien` |
| `Huy` | `123456` | `NhanVien` | `FormNhanVien` |
| `Dat` | `123456` | `NhanVien` | `FormNhanVien` |
| `Than` | `123456` | `NhanVien` | `FormNhanVien` |
| `Vu` | `123456` | `NhanVien` | `FormNhanVien` |

### Lưu ý kỹ thuật
- **Dữ liệu thực đơn ban đầu:** `QuanNuoc.sql` tạo sẵn 6 nhân viên, 6 tài khoản và 3 danh mục (`Cà phê`, `Trà sữa`, `Nước ép`), chưa có sẵn dữ liệu trong bảng `Mon`. Hãy đăng nhập bằng tài khoản `Teo` (`Admin`) vào mục **Quản lý menu** để thêm món trước khi test đặt nước.
- **Thư mục ảnh món (`Images/`):** Khi tải ảnh món ở **Quản lý menu**, ứng dụng lưu ảnh vào `Application.StartupPath\Images\` (thường là `DoAn\DoAn\bin\Debug\Images\`). Do `bin/` không được đưa lên Git, máy mới clone về cần chọn lại ảnh món trong **Quản lý menu**.
- **Báo cáo `.rdlc`:** `BaoCaoDoanhThu.rdlc` và `BaoCaoLichSu.rdlc` được cấu hình `CopyToOutputDirectory = PreserveNewest` để `ReportViewer` nạp đúng đường dẫn `QuanLy\*.rdlc` khi chạy.
- **Mã nhân viên lập hóa đơn:** Trong `DoAn/DoAn/NhanVien/DatNuoc.cs` (`btn_thanhToan_Click`), `maNV` hiện đang gán cố định giá trị `1` khi tạo hóa đơn.
- **Project `WindowsFormsApp1`:** Thư mục `DoAn/WindowsFormsApp1` nằm trong repo nhưng không liên kết với `DoAn/DoAn.sln`, có thể bỏ qua khi build/chạy.
