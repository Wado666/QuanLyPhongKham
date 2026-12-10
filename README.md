# Hệ thống quản lý phòng khám và nhà thuốc

Đồ án môn **Phân tích thiết kế hướng đối tượng** - Khoa CNTT, HUTECH.

## Thành viên nhóm

| STT | Họ tên | MSSV | Phụ trách |
|-----|--------|------|-----------|
| 1   | (điền) | (điền) | (điền) |
| 2   | (điền) | (điền) | (điền) |

## Công nghệ

- C# WinForms, .NET Framework 4.8 (giao diện Ribbon DotNetBar)
- Microsoft SQL Server (bản Express cũng chạy được)
- Astah Professional (vẽ ERD, use case, class)

## Cấu trúc thư mục

```
Docs/        Lab01, Lab02, kịch bản use case (Word), ERD (.asta)
Database/    QuanLyPhongKham.sql (tạo CSDL, bảng, dữ liệu mẫu, view tồn kho)
QuanLyNhaThuoc/   Source code C# (GUI, BLL, DAL)
```

## Cách chạy

1. Mở `Database/QuanLyPhongKham.sql` bằng SSMS, bấm **F5**. Script tự tạo CSDL `QuanLyPhongKham`.
   Chạy lại bao nhiêu lần cũng được, mỗi lần dữ liệu về trạng thái ban đầu.
2. Mở `QuanLyNhaThuoc/App.config`, sửa `Data Source` cho đúng tên SQL Server của máy bạn
   (ví dụ `.\SQLEXPRESS`, `(localdb)\MSSQLLocalDB` hoặc `TENMAY\SQLEXPRESS`).
3. Mở solution bằng Visual Studio, build (Ctrl+Shift+B) rồi chạy (Ctrl+F5).

## Tài khoản demo

Mật khẩu của cả 4 tài khoản là `123456`.

| Tài khoản | Vai trò |
|-----------|---------|
| admin     | Quản trị viên |
| letan     | Lễ tân |
| bacsi     | Bác sĩ |
| duocsi    | Dược sĩ |

## Chức năng đã nối CSDL

- **Đăng nhập**: so khớp mã băm SHA-256 trong bảng `NguoiDung`, phân quyền theo vai trò.
- **Quản lý bệnh nhân**: thêm, tìm không dấu, mã BN tự sinh, chặn trùng số điện thoại.
- **Cấp thuốc theo đơn** (tab Bán thuốc, nút "Bán theo đơn"): chạy trong một giao dịch,
  trừ tồn kho theo lô (hết hạn sớm trừ trước), chuyển đơn sang "Đã cấp" và lập hóa đơn.
  Lỗi giữa chừng thì hoàn tác toàn bộ. Đơn DT002 cố ý thiếu Amoxicillin để demo nhánh không đủ tồn kho.
- **Báo cáo**: doanh thu, thuốc bán chạy, tồn kho hiện tại.

Các nút còn lại trên Ribbon hiện là giao diện demo.

## Tài liệu

Các bài thực hành và kịch bản use case nằm trong thư mục `Docs/`.
