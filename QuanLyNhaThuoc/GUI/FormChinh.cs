using System;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using QuanLyNhaThuoc.BLL;

namespace QuanLyNhaThuoc.GUI
{
    // Giao diện Ribbon nằm trong FormChinh.Designer.cs (mở Design view để chỉnh).
    // File này chỉ chứa phân quyền và xử lý sự kiện.
    public partial class FormChinh : RibbonForm
    {
        public bool DangXuat;
        readonly NguoiDung nd;
        NotifyIcon notifyIcon;
        Timer timerCanhBao;
        int lastDonCho = -1;
        int lastLoCanhBao = -1;

        public FormChinh(NguoiDung nguoiDung)
        {
            InitializeComponent();
            nd = nguoiDung;
            PhienDangNhap.HienTai = nd;
            lblNguoiDung.Text = "Người dùng: " + nd.HoTen + "  |  Vai trò: " + nd.VaiTro;

            bool coTabBaoCao = PhanQuyen.Co(nd.VaiTro, PhanQuyen.BaoCao)
                || PhanQuyen.Co(nd.VaiTro, PhanQuyen.BaoCaoLuotKham)
                || PhanQuyen.Co(nd.VaiTro, PhanQuyen.BaoCaoThuocBanChay)
                || PhanQuyen.Co(nd.VaiTro, PhanQuyen.BaoCaoTonKho)
                || PhanQuyen.Co(nd.VaiTro, PhanQuyen.BaoCaoDoanhThu);

            // Lớp 1 phân quyền: vai trò không có quyền thì bỏ hẳn tab
            if (!PhanQuyen.Co(nd.VaiTro, PhanQuyen.BenhNhan)) BoTab(tabBenhNhan, ribbonPanelBenhNhan);
            if (!PhanQuyen.Co(nd.VaiTro, PhanQuyen.Kho)) BoTab(tabKho, ribbonPanelKho);
            if (!PhanQuyen.Co(nd.VaiTro, PhanQuyen.BanThuoc)) BoTab(tabBanThuoc, ribbonPanelBanThuoc);
            if (!coTabBaoCao) BoTab(tabBaoCao, ribbonPanelBaoCao);

            // Lớp 2 phân quyền: nút vẫn hiện nhưng mờ nếu không có quyền
            bool qt = PhanQuyen.Co(nd.VaiTro, PhanQuyen.QuanTri);
            bool kd = PhanQuyen.Co(nd.VaiTro, PhanQuyen.KeDon);
            bool tp = PhanQuyen.Co(nd.VaiTro, PhanQuyen.ThuPhi);
            foreach (var b in new[] { btnQuanLyTaiKhoan, btnPhanQuyen, btnSaoLuu, btnPhucHoi,
                                      btnNhomThuoc, btnDonViTinh, btnBangGiaKham })
                b.Enabled = qt;
            btnThuPhiKham.Enabled = tp;
            btnKeDon.Enabled = kd;
            btnInDonThuoc.Enabled = kd;
            btnXemBaoCao.Enabled = PhanQuyen.Co(nd.VaiTro, PhanQuyen.BaoCao);
            btnReportLuotKham.Enabled = PhanQuyen.Co(nd.VaiTro, PhanQuyen.BaoCaoLuotKham);
            btnReportThuocBanChay.Enabled = PhanQuyen.Co(nd.VaiTro, PhanQuyen.BaoCaoThuocBanChay);
            btnReportTonKho.Enabled = PhanQuyen.Co(nd.VaiTro, PhanQuyen.BaoCaoTonKho);
            btnReportDoanhThu.Enabled = PhanQuyen.Co(nd.VaiTro, PhanQuyen.BaoCaoDoanhThu);

            // Mở sẵn tab đầu tiên để Ribbon hiện các nhóm nút ngay khi vào
            TrangTriRibbon();
            tabHeThong.Checked = true;
            ribbonControl1.RecalcLayout();
            XayDungDashboard();
        }

        void TrangTriRibbon()
        {
            ribbonControl1.Style = DevComponents.DotNetBar.eDotNetBarStyle.Office2013;
            ribbonControl1.Height = 162;
            ribbonControl1.BackColor = System.Drawing.Color.White;
            ribbonControl1.TitleText = "";

            var dsNut = new[]
            {
                new System.Tuple<ButtonItem, System.Drawing.Bitmap>(btnDoiMatKhau, RibbonIcons.DoiMatKhau()),
                new System.Tuple<ButtonItem, System.Drawing.Bitmap>(btnDangXuat, RibbonIcons.DangXuat()),
                new System.Tuple<ButtonItem, System.Drawing.Bitmap>(btnNhomThuoc, RibbonIcons.DanhMuc()),
                new System.Tuple<ButtonItem, System.Drawing.Bitmap>(btnDonViTinh, RibbonIcons.DanhMuc()),
                new System.Tuple<ButtonItem, System.Drawing.Bitmap>(btnBangGiaKham, RibbonIcons.BangGia()),
                new System.Tuple<ButtonItem, System.Drawing.Bitmap>(btnQuanLyTaiKhoan, RibbonIcons.TaiKhoan()),
                new System.Tuple<ButtonItem, System.Drawing.Bitmap>(btnPhanQuyen, RibbonIcons.PhanQuyen()),
                new System.Tuple<ButtonItem, System.Drawing.Bitmap>(btnSaoLuu, RibbonIcons.SaoLuu()),
                new System.Tuple<ButtonItem, System.Drawing.Bitmap>(btnPhucHoi, RibbonIcons.PhucHoi()),
                new System.Tuple<ButtonItem, System.Drawing.Bitmap>(btnThemBenhNhan, RibbonIcons.BenhNhan()),
                new System.Tuple<ButtonItem, System.Drawing.Bitmap>(btnTimBenhNhan, RibbonIcons.TimKiem()),
                new System.Tuple<ButtonItem, System.Drawing.Bitmap>(btnLapPhieuKham, RibbonIcons.PhieuKham()),
                new System.Tuple<ButtonItem, System.Drawing.Bitmap>(btnDanhSachCho, RibbonIcons.DanhSach()),
                new System.Tuple<ButtonItem, System.Drawing.Bitmap>(btnThuPhiKham, RibbonIcons.ThuPhi()),
                new System.Tuple<ButtonItem, System.Drawing.Bitmap>(btnKeDon, RibbonIcons.KeDon()),
                new System.Tuple<ButtonItem, System.Drawing.Bitmap>(btnInDonThuoc, RibbonIcons.InAn()),
                new System.Tuple<ButtonItem, System.Drawing.Bitmap>(btnThuoc, RibbonIcons.Thuoc()),
                new System.Tuple<ButtonItem, System.Drawing.Bitmap>(btnNhaCungCap, RibbonIcons.NhaCungCap()),
                new System.Tuple<ButtonItem, System.Drawing.Bitmap>(btnNhapKho, RibbonIcons.NhapKho()),
                new System.Tuple<ButtonItem, System.Drawing.Bitmap>(btnTonKho, RibbonIcons.TonKho()),
                new System.Tuple<ButtonItem, System.Drawing.Bitmap>(btnBanTheoDon, RibbonIcons.KeDon()),
                new System.Tuple<ButtonItem, System.Drawing.Bitmap>(btnBanLe, RibbonIcons.BanHang()),
                new System.Tuple<ButtonItem, System.Drawing.Bitmap>(btnHoaDon, RibbonIcons.HoaDon()),
                new System.Tuple<ButtonItem, System.Drawing.Bitmap>(btnXemBaoCao, RibbonIcons.BieuDo(System.Drawing.Color.FromArgb(71, 85, 105))),
                new System.Tuple<ButtonItem, System.Drawing.Bitmap>(btnReportLuotKham, RibbonIcons.BieuDo(System.Drawing.Color.FromArgb(15, 76, 129))),
                new System.Tuple<ButtonItem, System.Drawing.Bitmap>(btnReportThuocBanChay, RibbonIcons.BieuDo(System.Drawing.Color.FromArgb(217, 119, 6))),
                new System.Tuple<ButtonItem, System.Drawing.Bitmap>(btnReportTonKho, RibbonIcons.BieuDo(System.Drawing.Color.FromArgb(220, 38, 38))),
                new System.Tuple<ButtonItem, System.Drawing.Bitmap>(btnReportDoanhThu, RibbonIcons.BieuDo(System.Drawing.Color.FromArgb(22, 163, 74)))
            };

            foreach (var cap in dsNut)
            {
                cap.Item1.Image = cap.Item2;
                cap.Item1.ImagePosition = eImagePosition.Top;
                cap.Item1.ButtonStyle = eButtonStyle.ImageAndText;
            }
        }

        void ThemNhanPhaiRibbon()
        {
            var pnBrandRight = new Panel
            {
                Size = new System.Drawing.Size(560, 86),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new System.Drawing.Point(ClientSize.Width - 572, 62),
                BackColor = System.Drawing.Color.White
            };
            var divider = new Panel
            {
                Dock = DockStyle.Left,
                Width = 4,
                BackColor = UiTheme.AccentGreen
            };
            var pic = new PictureBox
            {
                Image = RibbonIcons.LogoYTe(50),
                SizeMode = PictureBoxSizeMode.Zoom,
                Size = new System.Drawing.Size(50, 50),
                Location = new System.Drawing.Point(20, 18),
                BackColor = System.Drawing.Color.Transparent
            };
            var lblTen = new Label
            {
                Text = "HỆ THỐNG PHÒNG KHÁM & NHÀ THUỐC ĐA KHOA",
                ForeColor = UiTheme.Primary,
                Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold),
                AutoSize = true,
                Location = new System.Drawing.Point(82, 18),
                UseMnemonic = false
            };
            var lblSlogan = new Label
            {
                Text = "An toàn  •  Chính xác  •  Tận tâm   |   FEFO & Cảnh báo hạn dùng tự động",
                ForeColor = UiTheme.AccentGreen,
                Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Italic),
                AutoSize = true,
                Location = new System.Drawing.Point(83, 40),
                UseMnemonic = false
            };
            var lblCa = new Label
            {
                Text = "Ca trực: " + nd.HoTen + " (" + nd.VaiTro + ")   •   Ngày " + DateTime.Today.ToString("dd/MM/yyyy"),
                ForeColor = UiTheme.TextMuted,
                Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular),
                AutoSize = true,
                Location = new System.Drawing.Point(83, 60),
                UseMnemonic = false
            };
            pnBrandRight.Controls.Add(divider);
            pnBrandRight.Controls.Add(pic);
            pnBrandRight.Controls.Add(lblTen);
            pnBrandRight.Controls.Add(lblSlogan);
            pnBrandRight.Controls.Add(lblCa);
            Controls.Add(pnBrandRight);
            pnBrandRight.BringToFront();

            Resize += (s, e) =>
            {
                pnBrandRight.Visible = ClientSize.Width >= 1060;
                pnBrandRight.Location = new System.Drawing.Point(ClientSize.Width - pnBrandRight.Width - 12, 62);
            };
        }

        void XayDungDashboard()
        {
            BackColor = UiTheme.BgLight;
            EnableGlass = false;
            try { Icon = RibbonIcons.AppIcon(); } catch { }
            ribbonControl1.Style = DevComponents.DotNetBar.eDotNetBarStyle.Office2013;
            statusStrip1.BackColor = System.Drawing.Color.White;
            lblNguoiDung.ForeColor = UiTheme.TextDark;
            lblNguoiDung.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);

            var pnMain = new Panel { Dock = DockStyle.Fill, BackColor = UiTheme.BgLight, Padding = new System.Windows.Forms.Padding(28, 20, 28, 20) };

            var pnBanner = new Panel { Dock = DockStyle.Top, Height = 96, BackColor = UiTheme.Primary, Padding = new System.Windows.Forms.Padding(24, 16, 24, 16) };
            var picLogo = new PictureBox
            {
                Image = RibbonIcons.LogoYTe(58),
                SizeMode = PictureBoxSizeMode.Zoom,
                Size = new System.Drawing.Size(58, 58),
                Location = new System.Drawing.Point(22, 19),
                BackColor = System.Drawing.Color.Transparent
            };
            var lblWelcome = new Label
            {
                Text = "Xin chào, " + nd.HoTen + "!",
                Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.White,
                AutoSize = true,
                Location = new System.Drawing.Point(94, 18),
                UseMnemonic = false
            };
            var lblSub = new Label
            {
                Text = "Vai trò: " + nd.VaiTro + "   •   Hôm nay: " + DateTime.Today.ToString("dd/MM/yyyy") + "   •   Hệ thống Quản lý Phòng khám & Nhà thuốc",
                Font = new System.Drawing.Font("Segoe UI", 10F),
                ForeColor = System.Drawing.Color.FromArgb(203, 224, 245),
                AutoSize = true,
                Location = new System.Drawing.Point(96, 56),
                UseMnemonic = false
            };
            var btnRefresh = new Button
            {
                Text = "Làm mới số liệu",
                Size = new System.Drawing.Size(150, 36),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new System.Drawing.Point(pnBanner.Width - 178, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = System.Drawing.Color.White,
                ForeColor = UiTheme.Primary,
                Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            pnBanner.Controls.Add(picLogo);
            pnBanner.Controls.Add(lblWelcome);
            pnBanner.Controls.Add(lblSub);
            pnBanner.Controls.Add(btnRefresh);

            var tbl = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 148,
                ColumnCount = 4,
                RowCount = 1,
                Padding = new System.Windows.Forms.Padding(0, 22, 0, 0),
                BackColor = UiTheme.BgLight
            };
            for (int i = 0; i < 4; i++)
                tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));

            Label lblBN = TaoTheKpi(tbl, 0, "TỔNG BỆNH NHÂN", "0", System.Drawing.Color.FromArgb(15, 76, 129));
            Label lblPK = TaoTheKpi(tbl, 1, "PHIẾU KHÁM HÔM NAY", "0", System.Drawing.Color.FromArgb(13, 148, 136));
            Label lblDT = TaoTheKpi(tbl, 2, "ĐƠN THUỐC CHỜ CẤP", "0", System.Drawing.Color.FromArgb(217, 119, 6));
            Label lblCB = TaoTheKpi(tbl, 3, "LÔ CẢNH BÁO (<10 / HẠN)", "0", System.Drawing.Color.FromArgb(220, 38, 38));

            var pnBottom = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new System.Windows.Forms.Padding(0, 20, 0, 0),
                BackColor = UiTheme.BgLight
            };
            pnBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            pnBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));

            var cardTon = new Panel { Dock = DockStyle.Fill, BackColor = System.Drawing.Color.White, Margin = new System.Windows.Forms.Padding(0, 0, 10, 0), Padding = new System.Windows.Forms.Padding(16, 12, 16, 14) };
            var lblTonTitle = new Label
            {
                Dock = DockStyle.Top,
                Height = 30,
                Text = "THEO DÕI TỒN KHO & HẠN DÙNG",
                ForeColor = UiTheme.Primary,
                Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold),
                UseMnemonic = false
            };
            var dgvQuick = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            UiTheme.StyleGrid(dgvQuick);
            cardTon.Controls.Add(dgvQuick);
            cardTon.Controls.Add(lblTonTitle);

            var cardInfo = new Panel { Dock = DockStyle.Fill, BackColor = System.Drawing.Color.White, Margin = new System.Windows.Forms.Padding(10, 0, 0, 0), Padding = new System.Windows.Forms.Padding(20, 14, 20, 16) };
            var lblInfoTitle = new Label
            {
                Dock = DockStyle.Top,
                Height = 32,
                Text = "THÔNG TIN HỆ THỐNG",
                ForeColor = UiTheme.Primary,
                Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold)
            };
            var lblInfoBody = new Label
            {
                Dock = DockStyle.Fill,
                Font = new System.Drawing.Font("Segoe UI", 9.75F),
                ForeColor = UiTheme.TextDark,
                UseMnemonic = false,
                Text =
                    "Đơn vị: Phòng khám & Nhà thuốc Đa khoa\r\n" +
                    "Phiên bản: 1.0 (WinForms .NET 4.8)\r\n\r\n" +
                    "Tài khoản đang dùng: " + nd.TenDangNhap + "\r\n" +
                    "Họ tên: " + nd.HoTen + "\r\n" +
                    "Vai trò: " + nd.VaiTro + "\r\n\r\n" +
                    "Quy tắc xuất kho: FEFO (hết hạn sớm xuất trước)\r\n" +
                    "Cảnh báo hạn dùng: <= 30 ngày\r\n" +
                    "Cảnh báo sắp hết hàng: < 10 đơn vị"
            };
            var btnNhatKy = new Button
            {
                Dock = DockStyle.Bottom,
                Height = 36,
                Text = "Xem nhật ký hoạt động (Audit Log)",
                Visible = PhanQuyen.Co(nd.VaiTro, PhanQuyen.QuanTri),
                FlatStyle = FlatStyle.Flat,
                BackColor = UiTheme.Primary,
                ForeColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnNhatKy.FlatAppearance.BorderSize = 0;
            btnNhatKy.Click += (s, e) => MoFormKhongTrung(() => new FormNhatKy());
            var btnHuongDan = new Button
            {
                Dock = DockStyle.Bottom,
                Height = 36,
                Text = "Hướng dẫn sử dụng",
                Visible = PhanQuyen.Co(nd.VaiTro, PhanQuyen.QuanTri),
                FlatStyle = FlatStyle.Flat,
                BackColor = UiTheme.AccentGreen,
                ForeColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnHuongDan.FlatAppearance.BorderSize = 0;
            btnHuongDan.Click += (s, e) =>
            {
                string path = System.IO.Path.Combine(Application.StartupPath, "Docs", "HuongDanSuDung.html");
                if (!System.IO.File.Exists(path))
                    path = System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.StartupPath, @"..\..\..\Docs\HuongDanSuDung.html"));
                if (System.IO.File.Exists(path))
                    System.Diagnostics.Process.Start(path);
                else
                    MessageBox.Show("Không tìm thấy file Hướng dẫn sử dụng (Docs/HuongDanSuDung.html).", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            var gap = new Panel { Dock = DockStyle.Bottom, Height = 6, BackColor = System.Drawing.Color.White, Visible = PhanQuyen.Co(nd.VaiTro, PhanQuyen.QuanTri) };
            cardInfo.Controls.Add(lblInfoBody);
            cardInfo.Controls.Add(btnHuongDan);
            cardInfo.Controls.Add(gap);
            cardInfo.Controls.Add(btnNhatKy);
            cardInfo.Controls.Add(lblInfoTitle);

            pnBottom.Controls.Add(cardTon, 0, 0);
            pnBottom.Controls.Add(cardInfo, 1, 0);

            Action taiSoLieu = () =>
            {
                try
                {
                    int bn, pk, dt, cb;
                    KhoBaoCao.LayTongQuan(out bn, out pk, out dt, out cb);
                    lblBN.Text = bn.ToString("N0");
                    lblPK.Text = pk.ToString("N0");
                    lblDT.Text = dt.ToString("N0");
                    lblCB.Text = cb.ToString("N0");
                    dgvQuick.DataSource = KhoBaoCao.Lay("Tồn kho hiện tại");
                }
                catch (System.Data.SqlClient.SqlException)
                {
                    lblBN.Text = lblPK.Text = lblDT.Text = lblCB.Text = "-";
                }
            };
            btnRefresh.Click += (s, e) => taiSoLieu();

            pnMain.Controls.Add(pnBottom);
            pnMain.Controls.Add(tbl);
            pnMain.Controls.Add(pnBanner);

            Controls.Add(pnMain);
            pnMain.BringToFront();
            ThemNhanPhaiRibbon();
            KhoiTaoCanhBaoKhayHeThong();
            Load += (s, e) => taiSoLieu();
        }

        void KhoiTaoCanhBaoKhayHeThong()
        {
            notifyIcon = new NotifyIcon
            {
                Icon = RibbonIcons.AppIcon(),
                Text = "Quản lý Phòng khám & Nhà thuốc",
                Visible = true
            };

            Action kiemTra = () =>
            {
                try
                {
                    int bn, pk, dt, cb;
                    KhoBaoCao.LayTongQuan(out bn, out pk, out dt, out cb);
                    if ((dt > 0 || cb > 0) && (dt != lastDonCho || cb != lastLoCanhBao))
                    {
                        lastDonCho = dt;
                        lastLoCanhBao = cb;
                        string msg = "Đơn thuốc chờ cấp: " + dt + "\nLô cảnh báo (<10 / sắp hết hạn): " + cb;
                        notifyIcon.ShowBalloonTip(5000, "Cảnh báo Phòng khám & Nhà thuốc", msg, ToolTipIcon.Info);
                    }
                }
                catch { }
            };

            timerCanhBao = new Timer { Interval = 60000 };
            timerCanhBao.Tick += (s, e) => kiemTra();
            Load += (s, e) =>
            {
                var tInit = new Timer { Interval = 1500 };
                tInit.Tick += (s2, e2) => { tInit.Stop(); tInit.Dispose(); kiemTra(); };
                tInit.Start();
                timerCanhBao.Start();
            };
            FormClosed += (s, e) =>
            {
                if (timerCanhBao != null) { timerCanhBao.Stop(); timerCanhBao.Dispose(); }
                if (notifyIcon != null) { notifyIcon.Visible = false; notifyIcon.Dispose(); }
            };
        }

        Label TaoTheKpi(TableLayoutPanel tbl, int col, string tieuDe, string giaTri, System.Drawing.Color mau)
        {
            var card = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new System.Windows.Forms.Padding(col == 0 ? 0 : 10, 0, col == 3 ? 0 : 10, 0),
                BackColor = System.Drawing.Color.White
            };
            var stripe = new Panel { Dock = DockStyle.Top, Height = 5, BackColor = mau };
            var lblTitle = new Label
            {
                Text = tieuDe,
                ForeColor = UiTheme.TextMuted,
                Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold),
                AutoSize = true,
                Location = new System.Drawing.Point(18, 22)
            };
            var lblVal = new Label
            {
                Text = giaTri,
                ForeColor = mau,
                Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold),
                AutoSize = true,
                Location = new System.Drawing.Point(16, 50)
            };
            card.Controls.Add(lblVal);
            card.Controls.Add(lblTitle);
            card.Controls.Add(stripe);
            tbl.Controls.Add(card, col, 0);
            return lblVal;
        }

        void BoTab(RibbonTabItem tab, RibbonPanel panel)
        {
            ribbonControl1.Items.Remove(tab);
            ribbonControl1.Controls.Remove(panel);
        }

        // Dùng chung cho các nút demo: tên chức năng lấy từ thuộc tính Tag của nút
        private void Demo_Click(object sender, EventArgs e)
        {
            var b = (ButtonItem)sender;
            string ten = (b.Tag as string) ?? b.Text;
            MessageBox.Show("Chức năng \"" + ten + "\" - demo giao diện.\nPhần xử lý do nhóm khác trình bày.", "Demo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            DangXuat = true;
            Close();
        }

        void MoFormKhongTrung<T>(Func<T> tao) where T : Form
        {
            foreach (Form f in Application.OpenForms)
            {
                if (f is T)
                {
                    if (f.WindowState == FormWindowState.Minimized) f.WindowState = FormWindowState.Normal;
                    f.Activate();
                    return;
                }
            }
            var moi = tao();
            moi.Show(this);
        }

        private void btnXemBaoCao_Click(object sender, EventArgs e)
        {
            using (var f = new FormBaoCao()) f.ShowDialog(this);
        }

        private void btnReportLuotKham_Click(object sender, EventArgs e)
        {
            MoFormKhongTrung(() => new ReportLuotKham());
        }

        private void btnReportThuocBanChay_Click(object sender, EventArgs e)
        {
            MoFormKhongTrung(() => new ReportThuocBanChay());
        }

        private void btnReportTonKho_Click(object sender, EventArgs e)
        {
            MoFormKhongTrung(() => new ReportTonKho());
        }

        private void btnReportDoanhThu_Click(object sender, EventArgs e)
        {
            MoFormKhongTrung(() => new ReportDoanhThu());
        }

        // Nút "Thêm bệnh nhân" và "Tìm kiếm" cùng mở màn hình Quản lý bệnh nhân
        private void btnQuanLyBenhNhan_Click(object sender, EventArgs e)
        {
            using (var f = new FormBenhNhan()) f.ShowDialog(this);
        }

        // Nút "Bán theo đơn" mở màn hình Cấp thuốc theo đơn
        private void btnCapThuoc_Click(object sender, EventArgs e)
        {
            using (var f = new FormCapThuoc(nd)) f.ShowDialog(this);
        }

        private void btnLapPhieuKham_Click(object sender, EventArgs e)
        {
            MoFormKhongTrung(() => new FormPhieuKham());
        }

        private void btnDanhSachCho_Click(object sender, EventArgs e)
        {
            MoFormKhongTrung(() => new FormDanhSachCho());
        }

        private void btnThuPhiKham_Click(object sender, EventArgs e)
        {
            MoFormKhongTrung(() => new FormThuPhiKham());
        }

        private void btnKeDon_Click(object sender, EventArgs e)
        {
            MoFormKhongTrung(() => new FormKeDon());
        }

        private void btnInDonThuoc_Click(object sender, EventArgs e)
        {
            MoFormKhongTrung(() => new FormInDonThuoc());
        }

        private void btnThuoc_Click(object sender, EventArgs e)
        {
            MoFormKhongTrung(() => new FormThuoc());
        }

        private void btnNhaCungCap_Click(object sender, EventArgs e)
        {
            MoFormKhongTrung(() => new FormNhaCungCap());
        }

        private void btnNhapKho_Click(object sender, EventArgs e)
        {
            MoFormKhongTrung(() => new FormNhapKho());
        }

        private void btnBanLe_Click(object sender, EventArgs e)
        {
            MoFormKhongTrung(() => new FormBanLe());
        }

        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            MoFormKhongTrung(() => new FormHoaDon());
        }
    }
}
