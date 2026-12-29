namespace QuanLyNhaThuoc.GUI
{
    partial class FormChinh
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
            this.ribbonControl1 = new DevComponents.DotNetBar.RibbonControl();
            this.ribbonPanelHeThong = new DevComponents.DotNetBar.RibbonPanel();
            this.barQuanTri = new DevComponents.DotNetBar.RibbonBar();
            this.btnQuanLyTaiKhoan = new DevComponents.DotNetBar.ButtonItem();
            this.btnPhanQuyen = new DevComponents.DotNetBar.ButtonItem();
            this.btnSaoLuu = new DevComponents.DotNetBar.ButtonItem();
            this.btnPhucHoi = new DevComponents.DotNetBar.ButtonItem();
            this.barDanhMucHT = new DevComponents.DotNetBar.RibbonBar();
            this.btnNhomThuoc = new DevComponents.DotNetBar.ButtonItem();
            this.btnDonViTinh = new DevComponents.DotNetBar.ButtonItem();
            this.btnBangGiaKham = new DevComponents.DotNetBar.ButtonItem();
            this.barTaiKhoan = new DevComponents.DotNetBar.RibbonBar();
            this.btnDoiMatKhau = new DevComponents.DotNetBar.ButtonItem();
            this.btnDangXuat = new DevComponents.DotNetBar.ButtonItem();
            this.ribbonPanelBenhNhan = new DevComponents.DotNetBar.RibbonPanel();
            this.barBenhNhan = new DevComponents.DotNetBar.RibbonBar();
            this.btnThemBenhNhan = new DevComponents.DotNetBar.ButtonItem();
            this.btnTimBenhNhan = new DevComponents.DotNetBar.ButtonItem();
            this.barTiepNhan = new DevComponents.DotNetBar.RibbonBar();
            this.btnLapPhieuKham = new DevComponents.DotNetBar.ButtonItem();
            this.btnDanhSachCho = new DevComponents.DotNetBar.ButtonItem();
            this.btnThuPhiKham = new DevComponents.DotNetBar.ButtonItem();
            this.barKhamBenh = new DevComponents.DotNetBar.RibbonBar();
            this.btnKeDon = new DevComponents.DotNetBar.ButtonItem();
            this.btnInDonThuoc = new DevComponents.DotNetBar.ButtonItem();
            this.ribbonPanelKho = new DevComponents.DotNetBar.RibbonPanel();
            this.barDanhMucKho = new DevComponents.DotNetBar.RibbonBar();
            this.btnThuoc = new DevComponents.DotNetBar.ButtonItem();
            this.btnNhaCungCap = new DevComponents.DotNetBar.ButtonItem();
            this.barKho = new DevComponents.DotNetBar.RibbonBar();
            this.btnNhapKho = new DevComponents.DotNetBar.ButtonItem();
            this.btnTonKho = new DevComponents.DotNetBar.ButtonItem();
            this.ribbonPanelBanThuoc = new DevComponents.DotNetBar.RibbonPanel();
            this.barBanHang = new DevComponents.DotNetBar.RibbonBar();
            this.btnBanTheoDon = new DevComponents.DotNetBar.ButtonItem();
            this.btnBanLe = new DevComponents.DotNetBar.ButtonItem();
            this.btnHoaDon = new DevComponents.DotNetBar.ButtonItem();
            this.ribbonPanelBaoCao = new DevComponents.DotNetBar.RibbonPanel();
            this.barThongKe = new DevComponents.DotNetBar.RibbonBar();
            this.btnXemBaoCao = new DevComponents.DotNetBar.ButtonItem();
            this.btnReportLuotKham = new DevComponents.DotNetBar.ButtonItem();
            this.btnReportThuocBanChay = new DevComponents.DotNetBar.ButtonItem();
            this.btnReportTonKho = new DevComponents.DotNetBar.ButtonItem();
            this.btnReportDoanhThu = new DevComponents.DotNetBar.ButtonItem();
            this.tabHeThong = new DevComponents.DotNetBar.RibbonTabItem();
            this.tabBenhNhan = new DevComponents.DotNetBar.RibbonTabItem();
            this.tabKho = new DevComponents.DotNetBar.RibbonTabItem();
            this.tabBanThuoc = new DevComponents.DotNetBar.RibbonTabItem();
            this.tabBaoCao = new DevComponents.DotNetBar.RibbonTabItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblNguoiDung = new System.Windows.Forms.ToolStripStatusLabel();
            this.ribbonControl1.SuspendLayout();
            this.ribbonPanelHeThong.SuspendLayout();
            this.ribbonPanelBenhNhan.SuspendLayout();
            this.ribbonPanelKho.SuspendLayout();
            this.ribbonPanelBanThuoc.SuspendLayout();
            this.ribbonPanelBaoCao.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // ribbonControl1
            // 
            this.ribbonControl1.CaptionVisible = true;
            this.ribbonControl1.Controls.Add(this.ribbonPanelBaoCao);
            this.ribbonControl1.Controls.Add(this.ribbonPanelBanThuoc);
            this.ribbonControl1.Controls.Add(this.ribbonPanelKho);
            this.ribbonControl1.Controls.Add(this.ribbonPanelBenhNhan);
            this.ribbonControl1.Controls.Add(this.ribbonPanelHeThong);
            this.ribbonControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.ribbonControl1.Expanded = true;
            this.ribbonControl1.Items.AddRange(new DevComponents.DotNetBar.BaseItem[] {
                this.tabHeThong,
                this.tabBenhNhan,
                this.tabKho,
                this.tabBanThuoc,
                this.tabBaoCao});
            this.ribbonControl1.Location = new System.Drawing.Point(0, 0);
            this.ribbonControl1.Name = "ribbonControl1";
            this.ribbonControl1.Size = new System.Drawing.Size(1000, 155);
            this.ribbonControl1.TabIndex = 0;
            // 
            // ribbonPanelHeThong
            // 
            this.ribbonPanelHeThong.Controls.Add(this.barTaiKhoan);
            this.ribbonPanelHeThong.Controls.Add(this.barDanhMucHT);
            this.ribbonPanelHeThong.Controls.Add(this.barQuanTri);
            this.ribbonPanelHeThong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ribbonPanelHeThong.Location = new System.Drawing.Point(0, 56);
            this.ribbonPanelHeThong.Name = "ribbonPanelHeThong";
            this.ribbonPanelHeThong.Size = new System.Drawing.Size(1000, 99);
            this.ribbonPanelHeThong.TabIndex = 1;
            // 
            // barQuanTri
            // 
            this.barQuanTri.Dock = System.Windows.Forms.DockStyle.Left;
            this.barQuanTri.Items.AddRange(new DevComponents.DotNetBar.BaseItem[] {
                this.btnQuanLyTaiKhoan,
                this.btnPhanQuyen,
                this.btnSaoLuu,
                this.btnPhucHoi});
            this.barQuanTri.Location = new System.Drawing.Point(0, 0);
            this.barQuanTri.Name = "barQuanTri";
            this.barQuanTri.Size = new System.Drawing.Size(400, 96);
            this.barQuanTri.TabIndex = 0;
            this.barQuanTri.Text = "Quản trị";
            // 
            // btnQuanLyTaiKhoan
            // 
            this.btnQuanLyTaiKhoan.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top;
            this.btnQuanLyTaiKhoan.Name = "btnQuanLyTaiKhoan";
            this.btnQuanLyTaiKhoan.Tag = "Quản lý tài khoản";
            this.btnQuanLyTaiKhoan.Text = "Quản lý tài khoản";
            this.btnQuanLyTaiKhoan.Click += new System.EventHandler(this.Demo_Click);
            // 
            // btnPhanQuyen
            // 
            this.btnPhanQuyen.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top;
            this.btnPhanQuyen.Name = "btnPhanQuyen";
            this.btnPhanQuyen.Tag = "Phân quyền";
            this.btnPhanQuyen.Text = "Phân quyền";
            this.btnPhanQuyen.Click += new System.EventHandler(this.Demo_Click);
            // 
            // btnSaoLuu
            // 
            this.btnSaoLuu.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top;
            this.btnSaoLuu.Name = "btnSaoLuu";
            this.btnSaoLuu.Tag = "Sao lưu";
            this.btnSaoLuu.Text = "Sao lưu";
            this.btnSaoLuu.Click += new System.EventHandler(this.Demo_Click);
            // 
            // btnPhucHoi
            // 
            this.btnPhucHoi.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top;
            this.btnPhucHoi.Name = "btnPhucHoi";
            this.btnPhucHoi.Tag = "Phục hồi";
            this.btnPhucHoi.Text = "Phục hồi";
            this.btnPhucHoi.Click += new System.EventHandler(this.Demo_Click);
            // 
            // barDanhMucHT
            // 
            this.barDanhMucHT.Dock = System.Windows.Forms.DockStyle.Left;
            this.barDanhMucHT.Items.AddRange(new DevComponents.DotNetBar.BaseItem[] {
                this.btnNhomThuoc,
                this.btnDonViTinh,
                this.btnBangGiaKham});
            this.barDanhMucHT.Location = new System.Drawing.Point(0, 0);
            this.barDanhMucHT.Name = "barDanhMucHT";
            this.barDanhMucHT.Size = new System.Drawing.Size(305, 96);
            this.barDanhMucHT.TabIndex = 0;
            this.barDanhMucHT.Text = "Danh mục";
            // 
            // btnNhomThuoc
            // 
            this.btnNhomThuoc.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top;
            this.btnNhomThuoc.Name = "btnNhomThuoc";
            this.btnNhomThuoc.Tag = "Danh mục nhóm thuốc";
            this.btnNhomThuoc.Text = "Nhóm thuốc";
            this.btnNhomThuoc.Click += new System.EventHandler(this.Demo_Click);
            // 
            // btnDonViTinh
            // 
            this.btnDonViTinh.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top;
            this.btnDonViTinh.Name = "btnDonViTinh";
            this.btnDonViTinh.Tag = "Danh mục đơn vị tính";
            this.btnDonViTinh.Text = "Đơn vị tính";
            this.btnDonViTinh.Click += new System.EventHandler(this.Demo_Click);
            // 
            // btnBangGiaKham
            // 
            this.btnBangGiaKham.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top;
            this.btnBangGiaKham.Name = "btnBangGiaKham";
            this.btnBangGiaKham.Tag = "Bảng giá dịch vụ khám";
            this.btnBangGiaKham.Text = "Bảng giá khám";
            this.btnBangGiaKham.Click += new System.EventHandler(this.Demo_Click);
            // 
            // barTaiKhoan
            // 
            this.barTaiKhoan.Dock = System.Windows.Forms.DockStyle.Left;
            this.barTaiKhoan.Items.AddRange(new DevComponents.DotNetBar.BaseItem[] {
                this.btnDoiMatKhau,
                this.btnDangXuat});
            this.barTaiKhoan.Location = new System.Drawing.Point(0, 0);
            this.barTaiKhoan.Name = "barTaiKhoan";
            this.barTaiKhoan.Size = new System.Drawing.Size(210, 96);
            this.barTaiKhoan.TabIndex = 0;
            this.barTaiKhoan.Text = "Tài khoản";
            // 
            // btnDoiMatKhau
            // 
            this.btnDoiMatKhau.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top;
            this.btnDoiMatKhau.Name = "btnDoiMatKhau";
            this.btnDoiMatKhau.Tag = "Đổi mật khẩu";
            this.btnDoiMatKhau.Text = "Đổi mật khẩu";
            this.btnDoiMatKhau.Click += new System.EventHandler(this.Demo_Click);
            // 
            // btnDangXuat
            // 
            this.btnDangXuat.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top;
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.Text = "Đăng xuất";
            this.btnDangXuat.Click += new System.EventHandler(this.btnDangXuat_Click);
            // 
            // ribbonPanelBenhNhan
            // 
            this.ribbonPanelBenhNhan.Controls.Add(this.barKhamBenh);
            this.ribbonPanelBenhNhan.Controls.Add(this.barTiepNhan);
            this.ribbonPanelBenhNhan.Controls.Add(this.barBenhNhan);
            this.ribbonPanelBenhNhan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ribbonPanelBenhNhan.Location = new System.Drawing.Point(0, 56);
            this.ribbonPanelBenhNhan.Name = "ribbonPanelBenhNhan";
            this.ribbonPanelBenhNhan.Size = new System.Drawing.Size(1000, 99);
            this.ribbonPanelBenhNhan.TabIndex = 2;
            this.ribbonPanelBenhNhan.Visible = false;
            // 
            // barBenhNhan
            // 
            this.barBenhNhan.Dock = System.Windows.Forms.DockStyle.Left;
            this.barBenhNhan.Items.AddRange(new DevComponents.DotNetBar.BaseItem[] {
                this.btnThemBenhNhan,
                this.btnTimBenhNhan});
            this.barBenhNhan.Location = new System.Drawing.Point(0, 0);
            this.barBenhNhan.Name = "barBenhNhan";
            this.barBenhNhan.Size = new System.Drawing.Size(210, 96);
            this.barBenhNhan.TabIndex = 0;
            this.barBenhNhan.Text = "Bệnh nhân";
            // 
            // btnThemBenhNhan
            // 
            this.btnThemBenhNhan.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top;
            this.btnThemBenhNhan.Name = "btnThemBenhNhan";
            this.btnThemBenhNhan.Tag = "Thêm bệnh nhân";
            this.btnThemBenhNhan.Text = "Thêm bệnh nhân";
            this.btnThemBenhNhan.Click += new System.EventHandler(this.btnQuanLyBenhNhan_Click);
            // 
            // btnTimBenhNhan
            // 
            this.btnTimBenhNhan.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top;
            this.btnTimBenhNhan.Name = "btnTimBenhNhan";
            this.btnTimBenhNhan.Tag = "Tìm kiếm bệnh nhân";
            this.btnTimBenhNhan.Text = "Tìm kiếm";
            this.btnTimBenhNhan.Click += new System.EventHandler(this.btnQuanLyBenhNhan_Click);
            // 
            // barTiepNhan
            // 
            this.barTiepNhan.Dock = System.Windows.Forms.DockStyle.Left;
            this.barTiepNhan.Items.AddRange(new DevComponents.DotNetBar.BaseItem[] {
                this.btnLapPhieuKham,
                this.btnDanhSachCho,
                this.btnThuPhiKham});
            this.barTiepNhan.Location = new System.Drawing.Point(0, 0);
            this.barTiepNhan.Name = "barTiepNhan";
            this.barTiepNhan.Size = new System.Drawing.Size(305, 96);
            this.barTiepNhan.TabIndex = 0;
            this.barTiepNhan.Text = "Tiếp nhận";
            // 
            // btnLapPhieuKham
            // 
            this.btnLapPhieuKham.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top;
            this.btnLapPhieuKham.Name = "btnLapPhieuKham";
            this.btnLapPhieuKham.Tag = "Lập phiếu khám";
            this.btnLapPhieuKham.Text = "Lập phiếu khám";
            this.btnLapPhieuKham.Click += new System.EventHandler(this.btnLapPhieuKham_Click);
            // 
            // btnDanhSachCho
            // 
            this.btnDanhSachCho.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top;
            this.btnDanhSachCho.Name = "btnDanhSachCho";
            this.btnDanhSachCho.Tag = "Danh sách chờ khám";
            this.btnDanhSachCho.Text = "Danh sách chờ";
            this.btnDanhSachCho.Click += new System.EventHandler(this.btnDanhSachCho_Click);
            // 
            // btnThuPhiKham
            // 
            this.btnThuPhiKham.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top;
            this.btnThuPhiKham.Name = "btnThuPhiKham";
            this.btnThuPhiKham.Tag = "Thu phí khám";
            this.btnThuPhiKham.Text = "Thu phí khám";
            this.btnThuPhiKham.Click += new System.EventHandler(this.btnThuPhiKham_Click);
            // 
            // barKhamBenh
            // 
            this.barKhamBenh.Dock = System.Windows.Forms.DockStyle.Left;
            this.barKhamBenh.Items.AddRange(new DevComponents.DotNetBar.BaseItem[] {
                this.btnKeDon,
                this.btnInDonThuoc});
            this.barKhamBenh.Location = new System.Drawing.Point(0, 0);
            this.barKhamBenh.Name = "barKhamBenh";
            this.barKhamBenh.Size = new System.Drawing.Size(210, 96);
            this.barKhamBenh.TabIndex = 0;
            this.barKhamBenh.Text = "Khám bệnh";
            // 
            // btnKeDon
            // 
            this.btnKeDon.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top;
            this.btnKeDon.Name = "btnKeDon";
            this.btnKeDon.Tag = "Kê đơn";
            this.btnKeDon.Text = "Kê đơn";
            this.btnKeDon.Click += new System.EventHandler(this.btnKeDon_Click);
            // 
            // btnInDonThuoc
            // 
            this.btnInDonThuoc.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top;
            this.btnInDonThuoc.Name = "btnInDonThuoc";
            this.btnInDonThuoc.Tag = "In đơn thuốc";
            this.btnInDonThuoc.Text = "In đơn thuốc";
            this.btnInDonThuoc.Click += new System.EventHandler(this.btnInDonThuoc_Click);
            // 
            // ribbonPanelKho
            // 
            this.ribbonPanelKho.Controls.Add(this.barKho);
            this.ribbonPanelKho.Controls.Add(this.barDanhMucKho);
            this.ribbonPanelKho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ribbonPanelKho.Location = new System.Drawing.Point(0, 56);
            this.ribbonPanelKho.Name = "ribbonPanelKho";
            this.ribbonPanelKho.Size = new System.Drawing.Size(1000, 99);
            this.ribbonPanelKho.TabIndex = 3;
            this.ribbonPanelKho.Visible = false;
            // 
            // barDanhMucKho
            // 
            this.barDanhMucKho.Dock = System.Windows.Forms.DockStyle.Left;
            this.barDanhMucKho.Items.AddRange(new DevComponents.DotNetBar.BaseItem[] {
                this.btnThuoc,
                this.btnNhaCungCap});
            this.barDanhMucKho.Location = new System.Drawing.Point(0, 0);
            this.barDanhMucKho.Name = "barDanhMucKho";
            this.barDanhMucKho.Size = new System.Drawing.Size(210, 96);
            this.barDanhMucKho.TabIndex = 0;
            this.barDanhMucKho.Text = "Danh mục";
            // 
            // btnThuoc
            // 
            this.btnThuoc.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top;
            this.btnThuoc.Name = "btnThuoc";
            this.btnThuoc.Tag = "Danh mục thuốc";
            this.btnThuoc.Text = "Thuốc";
            this.btnThuoc.Click += new System.EventHandler(this.btnThuoc_Click);
            // 
            // btnNhaCungCap
            // 
            this.btnNhaCungCap.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top;
            this.btnNhaCungCap.Name = "btnNhaCungCap";
            this.btnNhaCungCap.Tag = "Nhà cung cấp";
            this.btnNhaCungCap.Text = "Nhà cung cấp";
            this.btnNhaCungCap.Click += new System.EventHandler(this.btnNhaCungCap_Click);
            // 
            // barKho
            // 
            this.barKho.Dock = System.Windows.Forms.DockStyle.Left;
            this.barKho.Items.AddRange(new DevComponents.DotNetBar.BaseItem[] {
                this.btnNhapKho,
                this.btnTonKho});
            this.barKho.Location = new System.Drawing.Point(0, 0);
            this.barKho.Name = "barKho";
            this.barKho.Size = new System.Drawing.Size(210, 96);
            this.barKho.TabIndex = 0;
            this.barKho.Text = "Kho";
            // 
            // btnNhapKho
            // 
            this.btnNhapKho.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top;
            this.btnNhapKho.Name = "btnNhapKho";
            this.btnNhapKho.Tag = "Phiếu nhập kho";
            this.btnNhapKho.Text = "Nhập kho";
            this.btnNhapKho.Click += new System.EventHandler(this.btnNhapKho_Click);
            // 
            // btnTonKho
            // 
            this.btnTonKho.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top;
            this.btnTonKho.Name = "btnTonKho";
            this.btnTonKho.Tag = "Tồn kho";
            this.btnTonKho.Text = "Tồn kho";
            this.btnTonKho.Click += new System.EventHandler(this.btnReportTonKho_Click);
            // 
            // ribbonPanelBanThuoc
            // 
            this.ribbonPanelBanThuoc.Controls.Add(this.barBanHang);
            this.ribbonPanelBanThuoc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ribbonPanelBanThuoc.Location = new System.Drawing.Point(0, 56);
            this.ribbonPanelBanThuoc.Name = "ribbonPanelBanThuoc";
            this.ribbonPanelBanThuoc.Size = new System.Drawing.Size(1000, 99);
            this.ribbonPanelBanThuoc.TabIndex = 4;
            this.ribbonPanelBanThuoc.Visible = false;
            // 
            // barBanHang
            // 
            this.barBanHang.Dock = System.Windows.Forms.DockStyle.Left;
            this.barBanHang.Items.AddRange(new DevComponents.DotNetBar.BaseItem[] {
                this.btnBanTheoDon,
                this.btnBanLe,
                this.btnHoaDon});
            this.barBanHang.Location = new System.Drawing.Point(0, 0);
            this.barBanHang.Name = "barBanHang";
            this.barBanHang.Size = new System.Drawing.Size(305, 96);
            this.barBanHang.TabIndex = 0;
            this.barBanHang.Text = "Bán hàng";
            // 
            // btnBanTheoDon
            // 
            this.btnBanTheoDon.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top;
            this.btnBanTheoDon.Name = "btnBanTheoDon";
            this.btnBanTheoDon.Tag = "Bán theo đơn";
            this.btnBanTheoDon.Text = "Bán theo đơn";
            this.btnBanTheoDon.Click += new System.EventHandler(this.btnCapThuoc_Click);
            // 
            // btnBanLe
            // 
            this.btnBanLe.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top;
            this.btnBanLe.Name = "btnBanLe";
            this.btnBanLe.Tag = "Bán lẻ";
            this.btnBanLe.Text = "Bán lẻ";
            this.btnBanLe.Click += new System.EventHandler(this.btnBanLe_Click);
            // 
            // btnHoaDon
            // 
            this.btnHoaDon.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top;
            this.btnHoaDon.Name = "btnHoaDon";
            this.btnHoaDon.Tag = "Hóa đơn";
            this.btnHoaDon.Text = "Hóa đơn";
            this.btnHoaDon.Click += new System.EventHandler(this.btnHoaDon_Click);
            // 
            // ribbonPanelBaoCao
            // 
            this.ribbonPanelBaoCao.Controls.Add(this.barThongKe);
            this.ribbonPanelBaoCao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ribbonPanelBaoCao.Location = new System.Drawing.Point(0, 56);
            this.ribbonPanelBaoCao.Name = "ribbonPanelBaoCao";
            this.ribbonPanelBaoCao.Size = new System.Drawing.Size(1000, 99);
            this.ribbonPanelBaoCao.TabIndex = 5;
            this.ribbonPanelBaoCao.Visible = false;
            // 
            // barThongKe
            // 
            this.barThongKe.Dock = System.Windows.Forms.DockStyle.Left;
            this.barThongKe.Items.AddRange(new DevComponents.DotNetBar.BaseItem[] {
                this.btnXemBaoCao,
                this.btnReportLuotKham,
                this.btnReportThuocBanChay,
                this.btnReportTonKho,
                this.btnReportDoanhThu});
            this.barThongKe.Location = new System.Drawing.Point(0, 0);
            this.barThongKe.Name = "barThongKe";
            this.barThongKe.Size = new System.Drawing.Size(560, 96);
            this.barThongKe.TabIndex = 0;
            this.barThongKe.Text = "Thống kê";
            // 
            // btnXemBaoCao
            // 
            this.btnXemBaoCao.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top;
            this.btnXemBaoCao.Name = "btnXemBaoCao";
            this.btnXemBaoCao.Text = "Báo cáo tổng hợp";
            this.btnXemBaoCao.Click += new System.EventHandler(this.btnXemBaoCao_Click);
            // 
            // btnReportLuotKham
            // 
            this.btnReportLuotKham.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top;
            this.btnReportLuotKham.Name = "btnReportLuotKham";
            this.btnReportLuotKham.Text = "BC Lượt khám";
            this.btnReportLuotKham.Click += new System.EventHandler(this.btnReportLuotKham_Click);
            // 
            // btnReportThuocBanChay
            // 
            this.btnReportThuocBanChay.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top;
            this.btnReportThuocBanChay.Name = "btnReportThuocBanChay";
            this.btnReportThuocBanChay.Text = "BC Thuốc bán chạy";
            this.btnReportThuocBanChay.Click += new System.EventHandler(this.btnReportThuocBanChay_Click);
            // 
            // btnReportTonKho
            // 
            this.btnReportTonKho.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top;
            this.btnReportTonKho.Name = "btnReportTonKho";
            this.btnReportTonKho.Text = "BC Tồn kho";
            this.btnReportTonKho.Click += new System.EventHandler(this.btnReportTonKho_Click);
            // 
            // btnReportDoanhThu
            // 
            this.btnReportDoanhThu.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top;
            this.btnReportDoanhThu.Name = "btnReportDoanhThu";
            this.btnReportDoanhThu.Text = "BC Doanh thu";
            this.btnReportDoanhThu.Click += new System.EventHandler(this.btnReportDoanhThu_Click);
            // 
            // tabHeThong
            // 
            this.tabHeThong.Checked = true;
            this.tabHeThong.Name = "tabHeThong";
            this.tabHeThong.Panel = this.ribbonPanelHeThong;
            this.tabHeThong.Text = "Hệ thống";
            // 
            // tabBenhNhan
            // 
            this.tabBenhNhan.Name = "tabBenhNhan";
            this.tabBenhNhan.Panel = this.ribbonPanelBenhNhan;
            this.tabBenhNhan.Text = "Bệnh nhân & Khám bệnh";
            // 
            // tabKho
            // 
            this.tabKho.Name = "tabKho";
            this.tabKho.Panel = this.ribbonPanelKho;
            this.tabKho.Text = "Thuốc & Kho";
            // 
            // tabBanThuoc
            // 
            this.tabBanThuoc.Name = "tabBanThuoc";
            this.tabBanThuoc.Panel = this.ribbonPanelBanThuoc;
            this.tabBanThuoc.Text = "Bán thuốc";
            // 
            // tabBaoCao
            // 
            this.tabBaoCao.Name = "tabBaoCao";
            this.tabBaoCao.Panel = this.ribbonPanelBaoCao;
            this.tabBaoCao.Text = "Báo cáo";
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.lblNguoiDung});
            this.statusStrip1.Location = new System.Drawing.Point(0, 578);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1000, 22);
            this.statusStrip1.TabIndex = 1;
            // 
            // lblNguoiDung
            // 
            this.lblNguoiDung.Name = "lblNguoiDung";
            this.lblNguoiDung.Size = new System.Drawing.Size(0, 17);
            // 
            // FormChinh
            // 
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.ribbonControl1);
            this.Name = "FormChinh";
            this.Text = "Quản lý phòng khám & nhà thuốc";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.ribbonControl1.ResumeLayout(false);
            this.ribbonControl1.PerformLayout();
            this.ribbonPanelHeThong.ResumeLayout(false);
            this.ribbonPanelBenhNhan.ResumeLayout(false);
            this.ribbonPanelKho.ResumeLayout(false);
            this.ribbonPanelBanThuoc.ResumeLayout(false);
            this.ribbonPanelBaoCao.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevComponents.DotNetBar.RibbonControl ribbonControl1;
        private DevComponents.DotNetBar.RibbonPanel ribbonPanelHeThong;
        private DevComponents.DotNetBar.RibbonBar barQuanTri;
        private DevComponents.DotNetBar.ButtonItem btnQuanLyTaiKhoan;
        private DevComponents.DotNetBar.ButtonItem btnPhanQuyen;
        private DevComponents.DotNetBar.ButtonItem btnSaoLuu;
        private DevComponents.DotNetBar.ButtonItem btnPhucHoi;
        private DevComponents.DotNetBar.RibbonBar barDanhMucHT;
        private DevComponents.DotNetBar.ButtonItem btnNhomThuoc;
        private DevComponents.DotNetBar.ButtonItem btnDonViTinh;
        private DevComponents.DotNetBar.ButtonItem btnBangGiaKham;
        private DevComponents.DotNetBar.RibbonBar barTaiKhoan;
        private DevComponents.DotNetBar.ButtonItem btnDoiMatKhau;
        private DevComponents.DotNetBar.ButtonItem btnDangXuat;
        private DevComponents.DotNetBar.RibbonPanel ribbonPanelBenhNhan;
        private DevComponents.DotNetBar.RibbonBar barBenhNhan;
        private DevComponents.DotNetBar.ButtonItem btnThemBenhNhan;
        private DevComponents.DotNetBar.ButtonItem btnTimBenhNhan;
        private DevComponents.DotNetBar.RibbonBar barTiepNhan;
        private DevComponents.DotNetBar.ButtonItem btnLapPhieuKham;
        private DevComponents.DotNetBar.ButtonItem btnDanhSachCho;
        private DevComponents.DotNetBar.ButtonItem btnThuPhiKham;
        private DevComponents.DotNetBar.RibbonBar barKhamBenh;
        private DevComponents.DotNetBar.ButtonItem btnKeDon;
        private DevComponents.DotNetBar.ButtonItem btnInDonThuoc;
        private DevComponents.DotNetBar.RibbonPanel ribbonPanelKho;
        private DevComponents.DotNetBar.RibbonBar barDanhMucKho;
        private DevComponents.DotNetBar.ButtonItem btnThuoc;
        private DevComponents.DotNetBar.ButtonItem btnNhaCungCap;
        private DevComponents.DotNetBar.RibbonBar barKho;
        private DevComponents.DotNetBar.ButtonItem btnNhapKho;
        private DevComponents.DotNetBar.ButtonItem btnTonKho;
        private DevComponents.DotNetBar.RibbonPanel ribbonPanelBanThuoc;
        private DevComponents.DotNetBar.RibbonBar barBanHang;
        private DevComponents.DotNetBar.ButtonItem btnBanTheoDon;
        private DevComponents.DotNetBar.ButtonItem btnBanLe;
        private DevComponents.DotNetBar.ButtonItem btnHoaDon;
        private DevComponents.DotNetBar.RibbonPanel ribbonPanelBaoCao;
        private DevComponents.DotNetBar.RibbonBar barThongKe;
        private DevComponents.DotNetBar.ButtonItem btnXemBaoCao;
        private DevComponents.DotNetBar.ButtonItem btnReportLuotKham;
        private DevComponents.DotNetBar.ButtonItem btnReportThuocBanChay;
        private DevComponents.DotNetBar.ButtonItem btnReportTonKho;
        private DevComponents.DotNetBar.ButtonItem btnReportDoanhThu;
        private DevComponents.DotNetBar.RibbonTabItem tabHeThong;
        private DevComponents.DotNetBar.RibbonTabItem tabBenhNhan;
        private DevComponents.DotNetBar.RibbonTabItem tabKho;
        private DevComponents.DotNetBar.RibbonTabItem tabBanThuoc;
        private DevComponents.DotNetBar.RibbonTabItem tabBaoCao;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblNguoiDung;
    }
}
