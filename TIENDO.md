# Tiến độ dự án QuanLyNhaThuoc — Nhóm 11 (Nhiệm vụ Tuần 6)

## 1. Thành viên nhóm (Lớp 24DCSA1)
- **SV1:** Nguyễn Minh Tùng (`24820100059`)
- **SV2:** Tạ Huy Vũ (`24820100062`)
- **SV3:** Đinh Phạm Quang Trí (`24820100056`)
- **SV4:** Huỳnh Lâm Đoàn (`24820101336`)

## 2. Hoàn thành đầy đủ: **12 Form nghiệp vụ + 4 Report độc lập + 4 Form khung/quản trị**

| Thành viên | Mảng phụ trách | 3 Form nghiệp vụ | 1 Report độc lập |
|---|---|---|---|
| **SV1 — Nguyễn Minh Tùng** | Tiếp nhận & Khám | `FormBenhNhan`, `FormPhieuKham`, `FormDanhSachCho` | `ReportLuotKham` |
| **SV2 — Tạ Huy Vũ** | Kê đơn & Thu phí | `FormKeDon`, `FormInDonThuoc`, `FormThuPhiKham` | `ReportThuocBanChay` |
| **SV3 — Đinh Phạm Quang Trí** | Kho thuốc | `FormThuoc`, `FormNhaCungCap`, `FormNhapKho` | `ReportTonKho` |
| **SV4 — Huỳnh Lâm Đoàn** | Bán thuốc & Hóa đơn | `FormCapThuoc`, `FormBanLe`, `FormHoaDon` | `ReportDoanhThu` |

### Form khung & quản trị (4 Form)
- `FormDangNhap` — giao diện 2 cột, Logo y tế, kiểm tra SHA-256.
- `FormChinh` — Ribbon `Office2013` + 28 icon vector (`RibbonIcons.cs`), banner nhà thuốc, Dashboard 4 KPI, bảng tồn kho trực tiếp, `NotifyIcon` + `Timer` cảnh báo góc màn hình.
- `FormBaoCao` — màn hình báo cáo tổng hợp cũ (giữ tương thích).
- `FormNhatKy` — nhật ký hoạt động (**Audit Log**), chỉ `Quản trị viên` được truy cập.

## 3. Lớp kiến trúc 3 tầng
- **DAL:** `DAL/Db.cs` (đọc chuỗi kết nối từ `App.config`, 100% `SqlParameter`).
- **BLL:** `PhanQuyen.cs`, `PhienDangNhap.cs`, `KhoNguoiDung.cs`, `KhoBenhNhan.cs`, `KhoDonThuoc.cs`, `KhoBaoCao.cs`, `KhoPhieuKham.cs`, `KhoKeDon.cs`, `KhoThuoc.cs`, `KhoHoaDon.cs`, `KhoNhatKy.cs`.
- **GUI:** 16 Form + 4 Report + `UiTheme.cs` + `RibbonIcons.cs` + `ReportHelper.cs`.

## 4. Tính năng nâng cao & Tài liệu đi kèm (tích hợp ý tưởng các nhóm)
- **Giao diện hiện đại:** `UiTheme.cs` đồng bộ màu y tế, nút phẳng, `DataGridView` chuẩn, `Icon` chữ thập y tế trên toàn bộ Form/Report (giữ nguyên `DevComponents.DotNetBar2` theo đề tài thuyết trình Nhóm 11).
- **Trừ lô FEFO & Hoàn kho:** `UPDLOCK, HOLDLOCK` trong `SqlTransaction`, bảng `XuatLo`, chặn hủy hóa đơn 2 lần, chặn thu phí 2 lần.
- **Bảo mật & Audit Log (Nhóm 7 & 8):** 100% `SqlParameter`, phân quyền 2 tầng (GUI + BLL), bảng `NhatKyHoatDong` ghi đăng nhập/thu phí/cấp thuốc/bán lẻ/hủy HĐ/nhập kho.
- **Cảnh báo thời gian thực (Nhóm 1 & 2):** `NotifyIcon` + `Timer` nhắc đơn chờ cấp & lô thuốc cảnh báo.
- **Hướng dẫn sử dụng (Nhóm 1):** `Docs/HuongDanSuDung.html` (mở trực tiếp từ nút trên Dashboard).
- **Kiểm thử (Nhóm 5):** `Docs/KIEMTHU.md` — 20 ca kiểm thử.
- **Đóng gói bộ cài (Nhóm 13):** `Setup/QuanLyNhaThuoc.iss` (Inno Setup).
- **CSDL:** `Database/QuanLyPhongKham.sql` + `Database/NangCap.sql` (chạy idempotent, an toàn).

## 5. Build
- `Debug`: `QuanLyNhaThuoc/bin/Debug/QuanLyNhaThuoc.exe`
- `Release`: `QuanLyNhaThuoc/bin/Release/QuanLyNhaThuoc.exe` (0 lỗi)
