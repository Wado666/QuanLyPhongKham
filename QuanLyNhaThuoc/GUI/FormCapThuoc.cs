using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyNhaThuoc.BLL;

namespace QuanLyNhaThuoc.GUI
{
    // Use case CapThuoc (khớp Activity Diagram CapThuoc):
    // chọn đơn -> hiển thị chi tiết -> kiểm tra tồn kho -> [đủ] xác nhận -> trừ tồn kho -> "Đã cấp" -> thông báo.
    // Giao diện nằm trong FormCapThuoc.Designer.cs (mở Design view để chỉnh).
    public partial class FormCapThuoc : Form
    {
        readonly NguoiDung nd;   // dược sĩ đang đăng nhập, là người lập hóa đơn

        public FormCapThuoc(NguoiDung nguoiDung)
        {
            InitializeComponent();
            UiTheme.ApDung(this);
            nd = nguoiDung;
            TaiDon(null);
        }

        // Nạp danh sách đơn; chọn lại đơn maChon nếu còn trong danh sách
        void TaiDon(string maChon)
        {
            var t = new DataTable();
            t.Columns.Add("Mã đơn"); t.Columns.Add("Bệnh nhân"); t.Columns.Add("Ngày kê"); t.Columns.Add("Trạng thái");
            foreach (var d in KhoDonThuoc.LayDon(chkChoCap.Checked))
                t.Rows.Add(d.MaDon, d.TenBN, d.NgayKe.ToString("dd/MM/yyyy"), d.TrangThai);
            dgvDon.DataSource = t;

            if (maChon != null)
                foreach (DataGridViewRow r in dgvDon.Rows)
                    if (Convert.ToString(r.Cells[0].Value) == maChon)
                    {
                        r.Selected = true;
                        dgvDon.CurrentCell = r.Cells[1];
                        break;
                    }
            if (dgvDon.Rows.Count == 0) XoaChiTiet();
        }

        void XoaChiTiet()
        {
            lblThongTin.Text = "";
            dgvChiTiet.DataSource = null;
            lblKetQua.ForeColor = Color.Gray;
            lblKetQua.Text = "Không có đơn thuốc nào để hiển thị.";
            btnCap.Enabled = false;
        }

        DonThuoc DonDangChon()
        {
            if (dgvDon.SelectedRows.Count == 0) return null;
            return KhoDonThuoc.Lay(Convert.ToString(dgvDon.SelectedRows[0].Cells[0].Value));
        }

        // Hiển thị chi tiết đơn + kiểm tra tồn kho từng dòng thuốc
        private void dgvDon_SelectionChanged(object sender, EventArgs e)
        {
            var don = DonDangChon();
            if (don == null) return;

            lblThongTin.Text = "Mã đơn: " + don.MaDon + "     Phiếu khám: " + don.MaPK + "     Trạng thái: " + don.TrangThai
                             + "\nBệnh nhân: " + don.TenBN + "     Bác sĩ: " + don.BacSi + "     Ngày kê: " + don.NgayKe.ToString("dd/MM/yyyy");

            bool daCap = don.TrangThai == DonThuoc.DaCap;
            var t = new DataTable();
            t.Columns.Add("Thuốc"); t.Columns.Add("ĐVT"); t.Columns.Add("SL cần"); t.Columns.Add("Tồn kho");
            t.Columns.Add("Liều dùng"); t.Columns.Add("Tình trạng");
            foreach (var c in don.ChiTiet)
            {
                int ton = KhoDonThuoc.TonKho(c.MaThuoc);
                string tinhTrang = daCap ? "Đã cấp" : (ton >= c.SoLuong ? "Đủ" : "Thiếu " + (c.SoLuong - ton));
                t.Rows.Add(c.TenThuoc, c.DonVi, c.SoLuong, ton, c.LieuDung, tinhTrang);
            }
            dgvChiTiet.DataSource = t;

            if (daCap)
            {
                lblKetQua.ForeColor = Color.Gray;
                lblKetQua.Text = "Đơn này đã được cấp thuốc.";
                btnCap.Enabled = false;
                return;
            }

            btnCap.Enabled = true;
            var thieu = KhoDonThuoc.DongThieu(don);
            if (thieu.Count == 0)
            {
                lblKetQua.ForeColor = Color.DarkGreen;
                lblKetQua.Text = "Đủ tồn kho cho tất cả thuốc trong đơn - có thể cấp.";
            }
            else
            {
                var ten = new System.Collections.Generic.List<string>();
                foreach (var c in thieu) ten.Add(c.TenThuoc);
                lblKetQua.ForeColor = Color.Firebrick;
                lblKetQua.Text = "Không đủ tồn kho: " + string.Join(", ", ten.ToArray()) + ".";
            }
        }

        private void dgvChiTiet_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgvChiTiet.Columns[e.ColumnIndex].HeaderText != "Tình trạng") return;
            string v = Convert.ToString(e.Value);
            if (v.StartsWith("Thiếu")) e.CellStyle.ForeColor = Color.Firebrick;
            else if (v == "Đủ") e.CellStyle.ForeColor = Color.DarkGreen;
        }

        private void chkChoCap_CheckedChanged(object sender, EventArgs e)
        {
            var don = DonDangChon();
            TaiDon(don != null ? don.MaDon : null);
        }

        private void btnCap_Click(object sender, EventArgs e)
        {
            var don = DonDangChon();
            if (don == null) return;

            // Nhánh [không đủ tồn kho]: báo lỗi và quay lại chọn đơn
            var thieu = KhoDonThuoc.DongThieu(don);
            if (thieu.Count > 0)
            {
                string msg = "Không thể cấp thuốc cho đơn " + don.MaDon + " vì thiếu hàng:\n";
                foreach (var c in thieu)
                    msg += "\n- " + c.TenThuoc + ": cần " + c.SoLuong + ", tồn " + KhoDonThuoc.TonKho(c.MaThuoc);
                MessageBox.Show(msg, "Không đủ tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Nhánh [đủ tồn kho]: xác nhận -> trừ tồn kho -> chuyển "Đã cấp" -> thông báo
            var hoi = MessageBox.Show("Xác nhận cấp thuốc cho đơn " + don.MaDon + " (bệnh nhân " + don.TenBN + ")?",
                                      "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (hoi != DialogResult.Yes) return;

            string maHD; decimal tong;
            string loi = KhoDonThuoc.CapThuoc(don.MaDon, nd.TenDangNhap, out maHD, out tong);
            if (loi != null)
            {
                MessageBox.Show(loi, "Không thể cấp thuốc", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MessageBox.Show("Đã cấp thuốc cho đơn " + don.MaDon + ".\nTồn kho đã được trừ, đơn chuyển sang \"Đã cấp\".\nĐã lập hóa đơn " + maHD + " - tổng tiền " + tong.ToString("N0", new System.Globalization.CultureInfo("vi-VN")) + " VNĐ.",
                            "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            TaiDon(don.MaDon);
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
