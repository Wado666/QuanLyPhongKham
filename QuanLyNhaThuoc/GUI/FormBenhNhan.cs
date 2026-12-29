using System;
using System.Data;
using System.Windows.Forms;
using QuanLyNhaThuoc.BLL;

namespace QuanLyNhaThuoc.GUI
{
    // Use case QuanLyBenhNhan: Thêm / Sửa / Tìm / Xem lịch sử khám.
    // Giao diện nằm trong FormBenhNhan.Designer.cs (mở Design view để chỉnh).
    public partial class FormBenhNhan : Form
    {
        bool cheDoMoi = true;     // true: đang nhập bệnh nhân mới; false: đang xem/sửa bệnh nhân đã chọn

        public FormBenhNhan()
        {
            InitializeComponent();
            UiTheme.ApDung(this);
            dtpNgaySinh.MaxDate = DateTime.Today;
            TaiDanhSach("", null);
            NhapMoi();
        }

        // Nạp danh sách theo từ khóa; chọn lại dòng có mã maChon (nếu có)
        void TaiDanhSach(string tuKhoa, string maChon)
        {
            var t = new DataTable();
            t.Columns.Add("Mã BN"); t.Columns.Add("Họ tên"); t.Columns.Add("Ngày sinh");
            t.Columns.Add("Giới tính"); t.Columns.Add("Địa chỉ"); t.Columns.Add("Số điện thoại");
            foreach (var bn in KhoBenhNhan.Tim(tuKhoa))
                t.Rows.Add(bn.MaBN, bn.HoTen, bn.NgaySinh.ToString("dd/MM/yyyy"), bn.GioiTinh, bn.DiaChi, bn.SDT);
            dgvBN.DataSource = t;

            if (maChon != null)
            {
                foreach (DataGridViewRow r in dgvBN.Rows)
                    if (Convert.ToString(r.Cells[0].Value) == maChon)
                    {
                        r.Selected = true;
                        dgvBN.CurrentCell = r.Cells[1];
                        return;
                    }
            }
            if (dgvBN.Rows.Count == 0) NhapMoi();
        }

        void NhapMoi()
        {
            cheDoMoi = true;
            dgvBN.ClearSelection();
            txtMa.Text = "(tự sinh)";
            txtTen.Clear(); txtDiaChi.Clear(); txtSdt.Clear();
            dtpNgaySinh.Value = DateTime.Today;
            cboGioiTinh.SelectedIndex = 0;
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            grpLichSu.Text = "Lịch sử khám";
            dgvLichSu.DataSource = null;
            txtTen.Focus();
        }

        void HienLichSu(BenhNhan bn)
        {
            var t = new DataTable();
            t.Columns.Add("Mã phiếu"); t.Columns.Add("Ngày khám"); t.Columns.Add("Bác sĩ");
            t.Columns.Add("Triệu chứng"); t.Columns.Add("Chẩn đoán"); t.Columns.Add("Trạng thái");
            foreach (var pk in KhoBenhNhan.LichSuKham(bn.MaBN))
                t.Rows.Add(pk.MaPK, pk.NgayKham.ToString("dd/MM/yyyy"), pk.BacSi, pk.TrieuChung, pk.ChanDoan, pk.TrangThai);
            dgvLichSu.DataSource = t;
            grpLichSu.Text = "Lịch sử khám của " + bn.HoTen + " (" + t.Rows.Count + " phiếu)";
        }

        BenhNhan DocForm()
        {
            return new BenhNhan
            {
                HoTen = txtTen.Text,
                NgaySinh = dtpNgaySinh.Value.Date,
                GioiTinh = Convert.ToString(cboGioiTinh.SelectedItem),
                DiaChi = txtDiaChi.Text.Trim(),
                SDT = txtSdt.Text.Trim()
            };
        }

        private void dgvBN_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBN.SelectedRows.Count == 0) return;
            var bn = KhoBenhNhan.Lay(Convert.ToString(dgvBN.SelectedRows[0].Cells[0].Value));
            if (bn == null) return;

            cheDoMoi = false;
            txtMa.Text = bn.MaBN;
            txtTen.Text = bn.HoTen;
            dtpNgaySinh.Value = bn.NgaySinh;
            cboGioiTinh.SelectedItem = bn.GioiTinh;
            txtDiaChi.Text = bn.DiaChi;
            txtSdt.Text = bn.SDT;
            btnThem.Enabled = false;
            btnSua.Enabled = true;
            HienLichSu(bn);
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            TaiDanhSach(txtTim.Text, null);
            if (dgvBN.Rows.Count == 0)
                MessageBox.Show("Không tìm thấy bệnh nhân phù hợp.", "Tìm kiếm", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void txtTim_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; btnTim_Click(sender, EventArgs.Empty); }
        }

        private void btnTatCa_Click(object sender, EventArgs e)
        {
            txtTim.Clear();
            TaiDanhSach("", null);
        }

        private void btnNhapMoi_Click(object sender, EventArgs e)
        {
            NhapMoi();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            var bn = DocForm();
            string loi = KhoBenhNhan.Them(bn);
            if (loi != null)
            {
                MessageBox.Show(loi, "Không thể thêm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            txtTim.Clear();
            TaiDanhSach("", bn.MaBN);
            MessageBox.Show("Đã thêm bệnh nhân " + bn.MaBN + " - " + bn.HoTen + ".", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (cheDoMoi) return;
            var bn = DocForm();
            bn.MaBN = txtMa.Text;
            string loi = KhoBenhNhan.Sua(bn);
            if (loi != null)
            {
                MessageBox.Show(loi, "Không thể sửa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            TaiDanhSach(txtTim.Text, bn.MaBN);
            MessageBox.Show("Đã cập nhật thông tin bệnh nhân " + bn.MaBN + ".", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
