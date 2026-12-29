# Bộ ca kiểm thử phần mềm QuanLyNhaThuoc (20 TC)

| Mã TC | Chức năng | Các bước | Dữ liệu đầu vào | Kết quả mong đợi |
|---|---|---|---|---|
| TC01 | Đăng nhập thành công | Mở `FormDangNhap`, nhập đúng TK/MK | `admin` / `123456` | Mở `FormChinh`, hiện đúng tên & vai trò |
| TC02 | Đăng nhập sai mật khẩu | Nhập sai MK | `bacsi` / `sai123` | Báo sai tên đăng nhập hoặc mật khẩu |
| TC03 | Đăng nhập không phân biệt sai vai trò | Đăng nhập `letan` | `letan` / `123456` | Ẩn tab Kho, Bán thuốc; chỉ bật đúng nút được phép |
| TC04 | Thêm bệnh nhân hợp lệ | Mở `FormBenhNhan`, nhập đủ, bấm Thêm | `Test An`, `0987654321` | Tự sinh mã `BNxxx`, lưu CSDL |
| TC05 | Chặn trùng SĐT | Thêm bệnh nhân trùng SĐT `BN001` | `0901234567` | Báo lỗi trùng SĐT |
| TC06 | Tìm bệnh nhân không dấu | Nhập từ khóa không dấu | `nguyen` | Trả về các bệnh nhân họ Nguyễn |
| TC07 | Chống SQL Injection | Nhập nháy đơn vào ô tìm kiếm BN/Thuốc | `' OR '1'='1` | Không lỗi SQL, không lộ dữ liệu |
| TC08 | Lập phiếu khám | Mở `FormPhieuKham`, chọn BN/BS/DV, bấm Lập | `BN001`, `bacsi`, `G001` | Sinh mã `PKxxx`, trạng thái `Đang khám` |
| TC09 | Thu phí 2 lần | Mở `FormThuPhiKham`, thu lại phiếu đã thu | `PK001` | Chặn thu trùng, báo đã thu phí |
| TC10 | Kê đơn & chuyển Hoàn tất | Bác sĩ mở `FormKeDon`, thêm thuốc, lưu | Phiếu chưa có đơn | Tạo `DTxxx`, phiếu chuyển `Hoàn tất` |
| TC11 | In đơn thuốc | Mở `FormInDonThuoc`, bấm Xem trước / In | `DT001` | Mở `PrintPreviewDialog` đúng header/chi tiết |
| TC12 | Xóa thuốc đang dùng | Mở `FormThuoc`, xóa `T001` | `T001` | Bắt lỗi FK 547, báo tiếng Việt, không sập |
| TC13 | Nhập kho hạn dùng sai | Mở `FormNhapKho`, chọn `HanDung <= NgayNhap` | `HanDung = NgayNhap` | Chặn lưu, báo hạn dùng phải lớn hơn ngày nhập |
| TC14 | Cấp đơn thiếu thuốc (`DT002`) | Mở `FormCapThuoc`, chọn `DT002`, xác nhận | `DT002` | Cảnh báo đỏ thiếu hàng, rollback giữ `Chờ cấp` |
| TC15 | Cấp đơn đủ thuốc (`DT001`) | Chọn `DT001`, xác nhận cấp | `DT001` | Trừ lô FEFO, lập hóa đơn mới, ghi `Audit Log` |
| TC16 | Cộng dồn giỏ hàng bán lẻ | Trong `FormBanLe`, thêm trùng 1 thuốc 2 lần | `T001` × 3 rồi × 5 | Gộp 1 dòng SL `8` |
| TC17 | Bán vượt tồn còn hạn | Trong `FormBanLe`, nhập SL > tồn | Amoxicillin × `100` | Chặn thêm vào giỏ, báo vượt tồn |
| TC18 | Hủy hóa đơn 2 lần | Hủy `HD001` lần 1 thành công, hủy lại lần 2 | `HD001` | Lần 1 đổi `Đã hủy`; lần 2 chặn hủy trùng |
| TC19 | Vai trò truy cập trái phép | Đăng nhập `duocsi`, thử mở `ReportDoanhThu` / `FormNhatKy` | Quyền không hợp lệ | UI ẩn/disable; BLL ném `UnauthorizedAccessException` |
| TC20 | Report khoảng ngày rỗng | Chọn khoảng ngày không có dữ liệu, Xem & Xuất | `01/01/2020` – `02/01/2020` | Không lỗi `DBNull`/chia 0; thẻ tổng `0` |
