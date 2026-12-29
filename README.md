# Quản lý Phòng khám & Nhà thuốc (QuanLyNhaThuoc)

Đồ án môn **Lập trình trên môi trường Windows** — **Nhóm 11**.

QuanLyNhaThuoc là ứng dụng Windows Desktop (C# WinForms) dành cho nhân sự phòng khám tư nhân và nhà thuốc nội bộ. Từ lúc tiếp nhận bệnh nhân đến khi khám, kê đơn, thu phí, cấp thuốc theo lô, bán lẻ và xem báo cáo đều thao tác trên một ứng dụng duy nhất theo đúng vai trò.

| STT | Họ tên | MSSV | Mảng phụ trách (3 Form + 1 Report) |
|-----|--------|------|-------------------------------------|
| 1 | Nguyễn Minh Tùng | 24820100059 | Tiếp nhận & Khám (`FormBenhNhan`, `FormPhieuKham`, `FormDanhSachCho`, `ReportLuotKham`) |
| 2 | Tạ Huy Vũ | 24820100062 | Kê đơn & Thu phí (`FormKeDon`, `FormInDonThuoc`, `FormThuPhiKham`, `ReportThuocBanChay`) |
| 3 | Đinh Phạm Quang Trí | 24820100056 | Kho thuốc (`FormThuoc`, `FormNhaCungCap`, `FormNhapKho`, `ReportTonKho`) |
| 4 | Huỳnh Lâm Đoàn | 24820101336 | Bán thuốc & Hóa đơn (`FormCapThuoc`, `FormBanLe`, `FormHoaDon`, `ReportDoanhThu`) |

## Ảnh giao diện

| Đăng nhập (nền mờ phía sau) | Giao diện chính & Dashboard |
|:---------------------------:|:---------------------------:|
| ![Đăng nhập](Docs/anh/dang-nhap.jpg) | ![Tổng quan](Docs/anh/tong-quan.jpg) |

| Cấp thuốc theo đơn (FEFO) | Bán lẻ & Giỏ hàng |
|:-------------------------:|:-----------------:|
| ![Cấp thuốc](Docs/anh/cap-thuoc.jpg) | ![Bán lẻ](Docs/anh/ban-le.jpg) |

| Báo cáo doanh thu & Biểu đồ | Xem trước / In báo cáo |
|:---------------------------:|:----------------------:|
| ![Báo cáo doanh thu](Docs/anh/bao-cao-doanh-thu.jpg) | ![In báo cáo doanh thu](Docs/anh/in-bao-cao-doanh-thu.jpg) |

## App làm được gì

### Tiếp nhận & Khám bệnh
- **Quản lý bệnh nhân:** thêm, sửa, tìm kiếm không dấu (`nguyen` tìm ra `Nguyễn`), mã `BNxxx` tự sinh, chặn trùng số điện thoại, xem lịch sử khám ngay dưới lưới.
- **Lập phiếu khám & Danh sách chờ:** chọn bệnh nhân, bác sĩ, dịch vụ khám; lọc theo trạng thái (`Đang khám`, `Hoàn tất`, `Đã hủy`) hoặc theo ngày; cập nhật chẩn đoán và trạng thái phiếu.
- **Thu phí khám:** lễ tân chỉ thu được phiếu hợp lệ, có khóa giao dịch chống thu phí 2 lần.

### Kê đơn & In ấn
- **Kê đơn thuốc:** chỉ liệt kê phiếu khám chưa có đơn, tự cộng dồn nếu chọn trùng thuốc, lưu đơn và tự chuyển phiếu khám sang `Hoàn tất` trong cùng một giao dịch.
- **Xem & In đơn thuốc:** xem chi tiết liều dùng từng đơn và mở `PrintPreviewDialog` để in trực tiếp hoặc lưu PDF.

### Kho thuốc & Bán hàng
- **Danh mục thuốc & Nhà cung cấp:** thêm, sửa, xóa (bắt lỗi khóa ngoại `547` khi dữ liệu đang được sử dụng), tìm kiếm an toàn không dính SQL Injection.
- **Nhập kho theo lô:** kiểm tra hạn dùng phải lớn hơn ngày nhập, số lượng dương, ghi nhật ký nhập kho.
- **Cấp thuốc theo đơn (FEFO):** kiểm tra tồn kho **chỉ tính lô còn hạn**, trừ tồn ưu tiên lô hết hạn sớm (`ORDER BY HanDung, MaLo`) có khóa dòng `UPDLOCK, HOLDLOCK` trong `SqlTransaction`. Đơn `DT002` cố ý thiếu Amoxicillin để minh họa nhánh chặn xuất âm kho.
- **Bán lẻ & Quản lý hóa đơn:** giỏ hàng tự cộng dồn, chặn bán vượt tồn còn hạn, lưu vết xuất lô vào bảng `XuatLo`, hủy hóa đơn chống hủy 2 lần và hoàn kho về đúng lô đã xuất.

### Báo cáo độc lập (4 Report)
- **`ReportLuotKham`:** lọc Từ ngày – Đến ngày, tổng lượt, số lượt `Hoàn tất`, tỷ lệ hoàn tất và biểu đồ cột.
- **`ReportThuocBanChay`:** Top 10 thuốc bán chạy (số lượng & doanh thu), loại trừ hóa đơn đã hủy, biểu đồ cột.
- **`ReportTonKho`:** đọc từ view `vw_TonKho`, lọc `Tất cả` / `Đã hết hạn` / `Sắp hết hạn` (`<= 30 ngày`) / `Sắp hết hàng` (`< 10`), tô màu cảnh báo từng dòng.
- **`ReportDoanhThu`:** chế độ `Theo ngày` / `Theo tháng`, 3 chỉ số tổng quan (Tổng doanh thu, Số hóa đơn, TB/hóa đơn — an toàn chia cho 0), loại trừ hóa đơn đã hủy, biểu đồ cột.
- Cả 4 Report đều hỗ trợ **Xem trước / In** (`PrintDocument`, tự phân trang `e.HasMorePages`), **Xuất Excel (CSV UTF-8 có BOM)**, phần đầu/chân hiển thị tên phòng khám, ngày giờ xuất và người lập.

### Tổng quan & Vận hành
- **Dashboard `FormChinh`:** thanh Ribbon `Office2013` kèm 28 icon vector (`RibbonIcons.cs`), Logo chữ thập y tế, 4 thẻ KPI trực tiếp (*Tổng bệnh nhân*, *Phiếu khám hôm nay*, *Đơn thuốc chờ cấp*, *Lô cảnh báo*) và bảng theo dõi tồn kho.
- **Cảnh báo thời gian thực:** `NotifyIcon` (khay hệ thống) + `Timer` tự nhắc khi có đơn chờ cấp hoặc lô sắp hết hạn / sắp hết hàng.
- **Nhật ký hoạt động (`FormNhatKy`):** tự động ghi lại đăng nhập, thu phí, cấp thuốc, bán lẻ, hủy hóa đơn và nhập kho.
- **Hướng dẫn sử dụng:** tài liệu `Docs/HuongDanSuDung.html` mở trực tiếp từ Dashboard (chỉ hiện với `Quản trị viên`).

## Phân quyền

| Chức năng | Quản trị viên | Lễ tân | Bác sĩ | Dược sĩ |
|-----------|:-------------:|:------:|:------:|:-------:|
| Bệnh nhân, Phiếu khám, DS chờ | — | Có | Có | — |
| Thu phí khám | — | Có | — | — |
| Kê đơn, In đơn thuốc | — | — | Có | — |
| Thuốc, Nhà cung cấp, Nhập kho | — | — | — | Có |
| Cấp thuốc theo đơn, Bán lẻ, Hủy hóa đơn | — | — | — | Có |
| `ReportLuotKham` | Có | Có | Có | — |
| `ReportThuocBanChay`, `ReportTonKho` | Có | — | — | Có |
| `ReportDoanhThu`, `FormBaoCao` | Có | — | — | — |
| Nhật ký hoạt động (`FormNhatKy`), Hướng dẫn cài đặt | Có | — | — | — |

Quyền được kiểm tra **2 tầng**: ẩn/mờ tab và nút trên giao diện (`FormChinh` + `Load` của từng Form/Report) và chặn trực tiếp ở lớp nghiệp vụ bằng `PhienDangNhap.KiemTraQuyen(...)`.

## Công nghệ

| Phần | Sử dụng |
|------|---------|
| Ngôn ngữ & Nền tảng | C# 7.3, WinForms, .NET Framework 4.8 |
| Giao diện | `DevComponents.DotNetBar2` (Ribbon `Office2013`), `UiTheme.cs`, `RibbonIcons.cs` |
| Biểu đồ | `System.Windows.Forms.DataVisualization.Charting` |
| Truy cập dữ liệu | ADO.NET (`System.Data.SqlClient`), 100% `SqlParameter` |
| Cơ sở dữ liệu | Microsoft SQL Server (`QuanLyPhongKham`) |
| Xác thực mật khẩu | PBKDF2 SHA-256 (100.000 vòng) + Salt ngẫu nhiên (tương thích ngược SHA-256 cũ) |
| In & Xuất file | `PrintDocument` + `PrintPreviewDialog`, CSV UTF-8 có BOM |
| Đóng gói | `Dist/QuanLyNhaThuoc_v1.0.zip`, script Inno Setup `Setup/QuanLyNhaThuoc.iss` |

## Cách hoạt động

```text
GUI (Form*.cs / Report*.cs)  ->  BLL (Kho*.cs / PhienDangNhap.cs / PhanQuyen.cs)  ->  DAL (Db.cs)  ->  SQL Server
```

- Không viết câu lệnh SQL trực tiếp trong Form; toàn bộ đi qua `BLL/Kho*.cs` và `DAL/Db.cs`.
- Mọi tham số lọc/tìm kiếm bắt buộc truyền qua `SqlParameter` để chặn SQL Injection.
- Các thao tác nhạy cảm (cấp thuốc, bán lẻ, hủy hóa đơn, thu phí, kê đơn) chạy trọn trong `SqlTransaction` kèm `UPDLOCK, HOLDLOCK`.
- Xử lý an toàn dữ liệu rỗng, `DBNull` và phép chia cho 0 trên toàn bộ báo cáo.
- `Form*.Designer.cs` được giữ tách biệt, không chạy truy vấn SQL trong constructor để luôn mở được bằng Visual Studio Designer.

## Các bảng dữ liệu

| Bảng / View | Lưu gì |
|-------------|--------|
| `NguoiDung` | Tài khoản đăng nhập, `MatKhauHash` (PBKDF2), họ tên, vai trò, `TrangThai` |
| `BenhNhan` | Hồ sơ bệnh nhân (`SDT` duy nhất) |
| `BangGiaKham` | Danh mục dịch vụ & giá khám |
| `NhomThuoc`, `DonViTinh` | Nhóm thuốc và đơn vị tính |
| `NhaCungCap` | Thông tin nhà cung cấp thuốc |
| `Thuoc` | Danh mục thuốc, hàm lượng, giá bán |
| `LoThuoc` | Lô thuốc, ngày nhập, hạn dùng, số lượng tồn |
| `PhieuKham` | Phiếu khám bệnh, chẩn đoán, trạng thái, `DaThuPhi` |
| `DonThuoc`, `ChiTietDonThuoc` | Đơn thuốc và chi tiết thuốc/liều dùng |
| `HoaDon`, `ChiTietHoaDon` | Hóa đơn bán thuốc (`Theo đơn` / `Bán lẻ`), `TrangThai` (`Hoàn tất` / `Đã hủy`) |
| `XuatLo` | Vết xuất thuốc theo từng lô để hoàn kho chính xác khi hủy hóa đơn |
| `NhatKyHoatDong` | Nhật ký thao tác quan trọng (Audit Log) |
| `vw_TonKho` *(View)* | Tổng hợp tồn kho & cảnh báo hạn dùng / sắp hết hàng |

## Cài đặt và chạy

### Cách 1: Chạy ngay bản đóng gói (khuyên dùng)
1. Tải file `Dist/QuanLyNhaThuoc_v1.0.zip` từ repo (hoặc mục **Releases**).
2. Giải nén và mở `QuanLyNhaThuoc.exe`.
3. Khi khởi động, `Db.KiemTra()` sẽ **tự động dò SQL Server** (`App.config` → `.\SQLEXPRESS` → `(localdb)\MSSQLLocalDB` → `localhost` → `.`) và **tự chạy** `Database/QuanLyPhongKham.sql` + `Database/NangCap.sql` nếu máy chưa có CSDL.

### Cách 2: Mở bằng Visual Studio 2022
1. Cài workload **.NET desktop development** và **.NET Framework 4.8 Targeting Pack**.
2. Mở `QuanLyNhaThuoc/QuanLyNhaThuoc.csproj`.
3. Nếu cần chạy SQL thủ công, mở SSMS chạy `Database/QuanLyPhongKham.sql` rồi `Database/NangCap.sql`.
4. Bấm **Ctrl+Shift+B** để build, rồi **F5** để chạy.

## Tài khoản demo

Mật khẩu của cả 4 tài khoản là **`123456`** *(lần đăng nhập đầu tiên sẽ tự nâng cấp `MatKhauHash` từ SHA-256 cũ lên PBKDF2 SHA-256 + Salt)*.

| Tài khoản | Vai trò |
|-----------|---------|
| `admin` | Quản trị viên |
| `letan` | Lễ tân |
| `bacsi` | Bác sĩ |
| `duocsi` | Dược sĩ |

## Kiểm thử

Danh sách **20 ca kiểm thử** (gồm các tình huống biên như cấp đơn thiếu thuốc `DT002`, bán vượt tồn, thuốc hết hạn, hủy hóa đơn 2 lần, thu phí 2 lần, xóa danh mục đang dùng, SQL Injection `' OR '1'='1`, khoảng ngày rỗng) nằm tại [Docs/KIEMTHU.md](Docs/KIEMTHU.md).

## Cấu trúc thư mục

```text
Database/         QuanLyPhongKham.sql (khởi tạo CSDL & dữ liệu mẫu), NangCap.sql (bổ sung cột/bảng mới)
Design/           PhongKham_ERD.asta
Dist/             QuanLyNhaThuoc_v1.0.zip (bản Release đóng gói sẵn)
Docs/             HuongDanSuDung.html, KIEMTHU.md
QuanLyNhaThuoc/   Source code C# (DAL/, BLL/, GUI/, libs/)
Setup/            QuanLyNhaThuoc.iss (script đóng gói Inno Setup)
TIENDO.md         Tóm tắt tiến độ & phân công Tuần 6
```

## Giới hạn hiện tại

- Ứng dụng chạy trên **.NET Framework 4.8** và **ADO.NET** (do phụ thuộc thư viện `DevComponents.DotNetBar2.dll` bản cũ, chưa nâng cấp trực tiếp lên **.NET 8 / EF Core**).
- Máy người dùng vẫn cần có sẵn một phiên bản **SQL Server** (Express hoặc LocalDB) đang chạy.
- Các nút quản trị phụ trên Ribbon (`Quản lý tài khoản`, `Phân quyền`, `Sao lưu`, `Phục hồi`, `Nhóm thuốc`, `Đơn vị tính`, `Bảng giá khám`, `Đổi mật khẩu`) hiện đang để dạng minh họa giao diện.
- Xuất Excel hiện dùng định dạng **CSV UTF-8 có BOM** (mở tiếng Việt chuẩn trên Excel mà không cần cài thêm thư viện ngoài / không vướng license).
- Chưa có chức năng tự sao lưu định kỳ tự động lên đám mây.
