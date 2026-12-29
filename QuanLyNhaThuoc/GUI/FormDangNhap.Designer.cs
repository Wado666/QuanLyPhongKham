namespace QuanLyNhaThuoc.GUI
{
    partial class FormDangNhap
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnBrand = new System.Windows.Forms.Panel();
            this.lblBrandTitle = new System.Windows.Forms.Label();
            this.lblBrandSub = new System.Windows.Forms.Label();
            this.lblBrandNote = new System.Windows.Forms.Label();
            this.pnForm = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblMoTa = new System.Windows.Forms.Label();
            this.lblTenDangNhap = new System.Windows.Forms.Label();
            this.txtTen = new System.Windows.Forms.TextBox();
            this.lblMatKhau = new System.Windows.Forms.Label();
            this.txtMk = new System.Windows.Forms.TextBox();
            this.chkHien = new System.Windows.Forms.CheckBox();
            this.btnDangNhap = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.pnBrand.SuspendLayout();
            this.pnForm.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnBrand
            // 
            this.pnBrand.BackColor = System.Drawing.Color.FromArgb(15, 76, 129);
            this.pnBrand.Controls.Add(this.lblBrandTitle);
            this.pnBrand.Controls.Add(this.lblBrandSub);
            this.pnBrand.Controls.Add(this.lblBrandNote);
            this.pnBrand.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnBrand.Location = new System.Drawing.Point(0, 0);
            this.pnBrand.Name = "pnBrand";
            this.pnBrand.Size = new System.Drawing.Size(260, 340);
            this.pnBrand.TabIndex = 0;
            // 
            // lblBrandTitle
            // 
            this.lblBrandTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblBrandTitle.ForeColor = System.Drawing.Color.White;
            this.lblBrandTitle.Location = new System.Drawing.Point(22, 92);
            this.lblBrandTitle.Name = "lblBrandTitle";
            this.lblBrandTitle.Size = new System.Drawing.Size(222, 70);
            this.lblBrandTitle.Text = "PHÒNG KHÁM\r\n& NHÀ THUỐC";
            this.lblBrandTitle.UseMnemonic = false;
            // 
            // lblBrandSub
            // 
            this.lblBrandSub.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(203, 224, 245);
            this.lblBrandSub.Location = new System.Drawing.Point(22, 174);
            this.lblBrandSub.Name = "lblBrandSub";
            this.lblBrandSub.Size = new System.Drawing.Size(222, 54);
            this.lblBrandSub.Text = "Hệ thống quản lý tiếp nhận,\r\nkhám bệnh, kho thuốc & báo cáo.";
            this.lblBrandSub.UseMnemonic = false;
            // 
            // lblBrandNote
            // 
            this.lblBrandNote.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblBrandNote.ForeColor = System.Drawing.Color.FromArgb(170, 200, 230);
            this.lblBrandNote.Location = new System.Drawing.Point(24, 294);
            this.lblBrandNote.Name = "lblBrandNote";
            this.lblBrandNote.Size = new System.Drawing.Size(212, 24);
            this.lblBrandNote.Text = "Nhóm đồ án Lập trình Windows";
            // 
            // pnForm
            // 
            this.pnForm.BackColor = System.Drawing.Color.White;
            this.pnForm.Controls.Add(this.lblTieuDe);
            this.pnForm.Controls.Add(this.lblMoTa);
            this.pnForm.Controls.Add(this.lblTenDangNhap);
            this.pnForm.Controls.Add(this.txtTen);
            this.pnForm.Controls.Add(this.lblMatKhau);
            this.pnForm.Controls.Add(this.txtMk);
            this.pnForm.Controls.Add(this.chkHien);
            this.pnForm.Controls.Add(this.btnDangNhap);
            this.pnForm.Controls.Add(this.btnThoat);
            this.pnForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnForm.Location = new System.Drawing.Point(260, 0);
            this.pnForm.Name = "pnForm";
            this.pnForm.Size = new System.Drawing.Size(380, 340);
            this.pnForm.TabIndex = 1;
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(15, 76, 129);
            this.lblTieuDe.Location = new System.Drawing.Point(36, 36);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Text = "ĐĂNG NHẬP";
            // 
            // lblMoTa
            // 
            this.lblMoTa.AutoSize = true;
            this.lblMoTa.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblMoTa.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblMoTa.Location = new System.Drawing.Point(38, 70);
            this.lblMoTa.Name = "lblMoTa";
            this.lblMoTa.Text = "Nhập tài khoản để truy cập hệ thống";
            // 
            // lblTenDangNhap
            // 
            this.lblTenDangNhap.AutoSize = true;
            this.lblTenDangNhap.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTenDangNhap.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblTenDangNhap.Location = new System.Drawing.Point(38, 108);
            this.lblTenDangNhap.Name = "lblTenDangNhap";
            this.lblTenDangNhap.Text = "Tên đăng nhập";
            // 
            // txtTen
            // 
            this.txtTen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTen.Location = new System.Drawing.Point(38, 132);
            this.txtTen.Name = "txtTen";
            this.txtTen.Size = new System.Drawing.Size(304, 26);
            this.txtTen.TabIndex = 0;
            // 
            // lblMatKhau
            // 
            this.lblMatKhau.AutoSize = true;
            this.lblMatKhau.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblMatKhau.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblMatKhau.Location = new System.Drawing.Point(38, 172);
            this.lblMatKhau.Name = "lblMatKhau";
            this.lblMatKhau.Text = "Mật khẩu";
            // 
            // txtMk
            // 
            this.txtMk.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMk.Location = new System.Drawing.Point(38, 196);
            this.txtMk.Name = "txtMk";
            this.txtMk.Size = new System.Drawing.Size(304, 26);
            this.txtMk.TabIndex = 1;
            this.txtMk.UseSystemPasswordChar = true;
            // 
            // chkHien
            // 
            this.chkHien.AutoSize = true;
            this.chkHien.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkHien.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.chkHien.Location = new System.Drawing.Point(38, 230);
            this.chkHien.Name = "chkHien";
            this.chkHien.TabIndex = 2;
            this.chkHien.Text = "Hiện mật khẩu";
            this.chkHien.UseVisualStyleBackColor = true;
            this.chkHien.CheckedChanged += new System.EventHandler(this.chkHien_CheckedChanged);
            // 
            // btnDangNhap
            // 
            this.btnDangNhap.BackColor = System.Drawing.Color.FromArgb(15, 76, 129);
            this.btnDangNhap.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDangNhap.FlatAppearance.BorderSize = 0;
            this.btnDangNhap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDangNhap.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDangNhap.ForeColor = System.Drawing.Color.White;
            this.btnDangNhap.Location = new System.Drawing.Point(38, 270);
            this.btnDangNhap.Name = "btnDangNhap";
            this.btnDangNhap.Size = new System.Drawing.Size(188, 40);
            this.btnDangNhap.TabIndex = 3;
            this.btnDangNhap.Text = "Đăng nhập";
            this.btnDangNhap.UseVisualStyleBackColor = false;
            this.btnDangNhap.Click += new System.EventHandler(this.BtnDn_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnThoat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThoat.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnThoat.FlatAppearance.BorderSize = 0;
            this.btnThoat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThoat.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnThoat.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnThoat.Location = new System.Drawing.Point(238, 270);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(104, 40);
            this.btnThoat.TabIndex = 4;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = false;
            // 
            // FormDangNhap
            // 
            this.AcceptButton = this.btnDangNhap;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.CancelButton = this.btnThoat;
            this.ClientSize = new System.Drawing.Size(640, 340);
            this.Controls.Add(this.pnForm);
            this.Controls.Add(this.pnBrand);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "FormDangNhap";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đăng nhập - Quản lý phòng khám & nhà thuốc";
            this.pnBrand.ResumeLayout(false);
            this.pnForm.ResumeLayout(false);
            this.pnForm.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnBrand;
        private System.Windows.Forms.Label lblBrandTitle;
        private System.Windows.Forms.Label lblBrandSub;
        private System.Windows.Forms.Label lblBrandNote;
        private System.Windows.Forms.Panel pnForm;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblMoTa;
        private System.Windows.Forms.Label lblTenDangNhap;
        private System.Windows.Forms.TextBox txtTen;
        private System.Windows.Forms.Label lblMatKhau;
        private System.Windows.Forms.TextBox txtMk;
        private System.Windows.Forms.CheckBox chkHien;
        private System.Windows.Forms.Button btnDangNhap;
        private System.Windows.Forms.Button btnThoat;
    }
}
