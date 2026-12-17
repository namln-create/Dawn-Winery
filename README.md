# DAWN – PHẦN MỀM QUẢN LÝ TỬU TRANG (C# WinForms · 3-Tier · SQL Server)

## MỤC 1: THÔNG TIN SINH VIÊN

| Thành viên | Họ và tên | Mã sinh viên | Lớp / Khóa | Phụ trách |
|---|---|---|---|---|
| Người A | Nguyễn Đức Anh | 24810320288 | D19QTANM1 | Đăng nhập, Tổng quan + Báo cáo, Nhân viên |
| Người B | La Nhật Nam | 24810320300 | D19QTANM1 | Đặt bàn, Gọi món – Thanh toán, Kho – Thực đơn |

- **Link Repository:** https://github.com/namln-create/Dawn-Winery

---

## MỤC 2: HÌNH ẢNH KẾT QUẢ CÁC MÀN HÌNH CHỨC NĂNG

> Ảnh chụp từ ứng dụng đang chạy, lưu trong thư mục `images/`.

### 1. Màn hình Chính / Tổng quan hệ thống

![Màn hình Tổng quan](images/01_main_screen.png)

### 2. Màn hình Quản lý Danh mục (CRUD – Thêm/Sửa/Xóa): Kho và thực đơn

![Màn hình Kho và thực đơn](images/02_crud_screen.png)

### 3. Màn hình Thực thi Nghiệp vụ chính: Gọi món và thanh toán

![Màn hình Gọi món và thanh toán](images/03_transaction_screen.png)

### 4. Màn hình Báo cáo – Thống kê

![Màn hình Báo cáo](images/04_report_screen.png)

### 5. Minh họa An toàn Dữ liệu: chống SQL Injection ở Đăng nhập

Nhập tên đăng nhập `admin' OR '1'='1' --` bị từ chối vì mọi truy vấn dùng `SqlParameter`. Cơ chế Transaction Rollback khi thanh toán được mô tả ở Mục 7.

![Đăng nhập bằng chuỗi SQL Injection bị từ chối](images/05_error_handling.png)

---

## MỤC 3: GIỚI THIỆU

**Dawn** là ứng dụng quản lý cho một tửu trang / nhà hàng rượu vang. Chức năng chính:
- Đăng nhập theo vai trò: Quản lý, Thu ngân, Phục vụ.
- Tổng quan doanh thu trong ngày, báo cáo theo khoảng thời gian.
- Đặt bàn theo sơ đồ bàn, nhận bàn, hủy lượt đặt.
- Gọi món theo bàn, lưu đơn tạm, thanh toán (có giảm giá và phương thức thanh toán).
- Quản lý kho và thực đơn (rượu, món nhắm, đồ uống), nhập kho.
- Quản lý nhân viên và tài khoản.

**Công nghệ:** C# .NET 10 WinForms · SQL Server · ADO.NET (`Microsoft.Data.SqlClient`) · kiến trúc 3 lớp (DTO – DAL – BUS – GUI).

---

## MỤC 4: CẤU TRÚC THƯ MỤC

```
Dawn-Winery/
├── Database/
│   └── ScriptDB.sql          # Tạo CSDL DawnWinery, bảng, ràng buộc và dữ liệu mẫu
├── DTO/                      # Data Transfer Object
├── DAL/                      # Data Access Layer – truy vấn ADO.NET (SqlParameter, SqlTransaction)
├── BUS/                      # Business Logic Layer – kiểm tra dữ liệu, quy tắc nghiệp vụ
├── GUI/                      # Form WinForms (Presentation Layer), App.config (chuỗi kết nối), Program.cs
├── images/                   # Ảnh chụp màn hình cho README (sẽ bổ sung)
├── README.md
└── DawnWinery.slnx           # Solution gồm 4 project: DTO, DAL, BUS, GUI
```

Quy tắc giữa các tầng:
- GUI chỉ gọi BUS để lấy và ghi dữ liệu (GUI chỉ dùng thêm kiểu `TransactionRollbackException` của DAL để hiển thị thông báo khi giao dịch bị Rollback).
- BUS gọi DAL.
- **Chỉ DAL chứa câu lệnh SQL.**
- Dữ liệu truyền giữa các tầng bằng DTO.

---

## MỤC 5: CÀI ĐẶT VÀ CHẠY

1. Mở SQL Server Management Studio và chạy file `Database/ScriptDB.sql` (script xóa và tạo lại CSDL `DawnWinery`). Hoặc chạy bằng dòng lệnh:
   ```
   sqlcmd -S . -E -C -f 65001 -i Database\ScriptDB.sql
   ```
2. Nếu SQL Server trên máy không phải instance mặc định, sửa `Data Source` trong `GUI/App.config`. Ví dụ: `.\SQLEXPRESS`.
3. Mở `DawnWinery.slnx` bằng Visual Studio 2026 (cần .NET 10 SDK).
4. Trong Solution Explorer, chuột phải project **GUI** → **Set as Startup Project**, rồi nhấn F5. Chỉ GUI là ứng dụng chạy được, ba project còn lại là thư viện.

**Tài khoản mẫu** (mật khẩu đều là `123456`, lưu trong CSDL dạng băm SHA-256):

| Tên đăng nhập | Vai trò | Nhân viên |
|---|---|---|
| admin | Quản lý | Nguyễn Văn An |
| bich.tn | Thu Ngân | Trần Thị Bích |
| trang.pt | Phục vụ | Phạm Thu Trang |

---

## MỤC 6: CƠ SỞ DỮ LIỆU

| Bảng | Nội dung |
|---|---|
| `NhanVien`, `TaiKhoan` | Nhân viên; tài khoản đăng nhập gắn với nhân viên (mật khẩu băm SHA-256) |
| `LoaiSanPham`, `SanPham` | Loại và nhóm sản phẩm (Rượu vang, Rượu mạnh, Món nhắm, Đồ uống khác); giá nhập, giá bán, tồn kho, ảnh, cờ ngừng bán |
| `PhieuNhap`, `ChiTietPhieuNhap` | Lịch sử nhập kho |
| `Ban`, `DatBan` | Bàn (Trống / Đã đặt / Đang dùng) và lượt đặt bàn (Đã đặt / Đã nhận / Đã hủy) |
| `HoaDon`, `ChiTietHoaDon` | Hóa đơn (Chờ thanh toán / Đã thanh toán), giảm giá %, phương thức thanh toán |

Dữ liệu mẫu gồm:
- 12 bàn;
- 19 sản phẩm;
- 3 lượt đặt bàn tối nay;
- 2 đơn đang chờ thanh toán;
- khoảng 150 hóa đơn trong 30 ngày gần nhất, dùng cho báo cáo.

---

## MỤC 7: AN TOÀN DỮ LIỆU

- **Chống SQL Injection:** mọi truy vấn trong DAL truyền giá trị bằng `SqlParameter`, không cộng chuỗi. Nhập `admin' OR '1'='1' --` vào ô đăng nhập vẫn bị từ chối.
- **Không lưu mật khẩu thô:** mật khẩu được băm SHA-256 trước khi so sánh hoặc lưu.
- **Transaction:** các thao tác gồm nhiều bước chạy trong một `SqlTransaction` (hàm `DataProvider.ChayTrongTransaction`). Lỗi ở bất kỳ bước nào sẽ **Rollback** toàn bộ.
  - **Thanh toán:** ghi hóa đơn → trừ tồn kho (chỉ khi còn đủ hàng) → chuyển "Đã thanh toán" → trả bàn. Nếu thiếu hàng, giao dịch bị Rollback: không có hóa đơn mới, tồn kho và bàn giữ nguyên.
  - **Nhập kho:** tạo phiếu nhập → chi tiết → cộng tồn kho.
  - **Đặt / nhận / hủy bàn:** ghi lượt đặt và cập nhật trạng thái bàn cùng lúc.
- **Ràng buộc ở CSDL:** `CHECK` (giá bán ≥ giá nhập, tồn kho ≥ 0, trạng thái hợp lệ…), khóa ngoại, và *filtered unique index* để mỗi bàn chỉ có một đơn chờ thanh toán.

---

## MỤC 8: TIẾN ĐỘ

| Phần | Người | Trạng thái |
|---|---|---|
| Cấu trúc 3-Tier, `ScriptDB.sql` | Chung | Đã có |
| DTO / DAL / BUS: Kho, Bàn, Đặt bàn, Hóa đơn | B | Đã có |
| Giao diện Kho, Nhập kho, Gọi món, Đặt bàn | B | Đã có |
| Đăng nhập, Tổng quan, Báo cáo, Nhân viên | A | Đã có |
| Ảnh chụp màn hình | Chung | Đã có |
