using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace QuanLyNhaThuoc.GUI
{
    public static class RibbonIcons
    {
        static Icon _appIcon;

        public static Bitmap LogoYTe(int size)
        {
            var bmp = new Bitmap(size, size);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                float pad = size * 0.06f;
                float d = size - pad * 2;
                using (var brBg = new SolidBrush(Color.White))
                    g.FillEllipse(brBg, pad, pad, d, d);

                using (var pRing = new Pen(Color.FromArgb(22, 163, 74), Math.Max(2f, size * 0.065f)))
                    g.DrawEllipse(pRing, pad + pRing.Width / 2f, pad + pRing.Width / 2f, d - pRing.Width, d - pRing.Width);

                float armW = size * 0.22f;
                float armL = size * 0.56f;
                float cx = size / 2f;
                float cy = size / 2f;

                using (var brCross = new SolidBrush(Color.FromArgb(22, 163, 74)))
                {
                    g.FillRectangle(brCross, cx - armW / 2f, cy - armL / 2f, armW, armL);
                    g.FillRectangle(brCross, cx - armL / 2f, cy - armW / 2f, armL, armW);
                }

                float dot = size * 0.11f;
                using (var brCenter = new SolidBrush(Color.FromArgb(15, 76, 129)))
                    g.FillEllipse(brCenter, cx - dot / 2f, cy - dot / 2f, dot, dot);
            }
            return bmp;
        }

        public static Icon AppIcon()
        {
            if (_appIcon == null)
            {
                using (var bmp = LogoYTe(32))
                {
                    IntPtr hIcon = bmp.GetHicon();
                    _appIcon = (Icon)Icon.FromHandle(hIcon).Clone();
                    DestroyIcon(hIcon);
                }
            }
            return _appIcon;
        }

        [System.Runtime.InteropServices.DllImport("user32.dll", CharSet = System.Runtime.InteropServices.CharSet.Auto)]
        static extern bool DestroyIcon(IntPtr handle);

        static Bitmap TaoNen(Color mauNen, Action<Graphics> ve)
        {
            var bmp = new Bitmap(32, 32);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                g.Clear(Color.Transparent);

                using (var br = new SolidBrush(mauNen))
                    g.FillEllipse(br, 1, 1, 30, 30);

                ve(g);
            }
            return bmp;
        }

        static Bitmap TaoChu(Color mauNen, string kyTu)
        {
            return TaoNen(mauNen, g =>
            {
                float coChu = kyTu.Length >= 2 ? 9F : 12.5F;
                using (var f = new Font("Segoe UI", coChu, FontStyle.Bold))
                using (var sf = new StringFormat(StringFormatFlags.NoWrap) { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                    g.DrawString(kyTu, f, Brushes.White, new RectangleF(1, 1, 30, 30), sf);
            });
        }

        public static Bitmap DoiMatKhau() { return TaoChu(Color.FromArgb(71, 85, 105), "MK"); }
        public static Bitmap DangXuat() { return TaoChu(Color.FromArgb(220, 38, 38), "↩"); }
        public static Bitmap TaiKhoan() { return TaoChu(Color.FromArgb(15, 76, 129), "TK"); }
        public static Bitmap PhanQuyen() { return TaoChu(Color.FromArgb(30, 64, 175), "PQ"); }
        public static Bitmap SaoLuu() { return TaoChu(Color.FromArgb(13, 148, 136), "↑"); }
        public static Bitmap PhucHoi() { return TaoChu(Color.FromArgb(5, 150, 105), "↓"); }
        public static Bitmap DanhMuc() { return TaoChu(Color.FromArgb(79, 70, 229), "DM"); }
        public static Bitmap BangGia() { return TaoChu(Color.FromArgb(217, 119, 6), "₫"); }

        public static Bitmap BenhNhan()
        {
            return TaoNen(Color.FromArgb(15, 76, 129), g =>
            {
                g.FillEllipse(Brushes.White, 11.5f, 7, 9, 9);
                g.FillPie(Brushes.White, 7, 16, 18, 15, 180, 180);
            });
        }

        public static Bitmap TimKiem()
        {
            return TaoNen(Color.FromArgb(2, 132, 199), g =>
            {
                using (var p = new Pen(Color.White, 2.4f))
                {
                    g.DrawEllipse(p, 8, 8, 11, 11);
                    g.DrawLine(p, 17.5f, 17.5f, 23, 23);
                }
            });
        }

        public static Bitmap PhieuKham()
        {
            return TaoNen(Color.FromArgb(13, 148, 136), g =>
            {
                using (var p = new Pen(Color.White, 3f))
                {
                    g.DrawLine(p, 16, 8, 16, 24);
                    g.DrawLine(p, 8, 16, 24, 16);
                }
            });
        }

        public static Bitmap DanhSach()
        {
            return TaoNen(Color.FromArgb(59, 130, 246), g =>
            {
                using (var p = new Pen(Color.White, 2.4f))
                {
                    g.DrawLine(p, 9, 10, 23, 10);
                    g.DrawLine(p, 9, 16, 23, 16);
                    g.DrawLine(p, 9, 22, 23, 22);
                }
            });
        }

        public static Bitmap ThuPhi() { return TaoChu(Color.FromArgb(22, 163, 74), "₫"); }
        public static Bitmap KeDon() { return TaoChu(Color.FromArgb(124, 58, 237), "Rx"); }
        public static Bitmap InAn() { return TaoChu(Color.FromArgb(71, 85, 105), "IN"); }

        public static Bitmap Thuoc()
        {
            return TaoNen(Color.FromArgb(234, 88, 12), g =>
            {
                g.FillRectangle(Brushes.White, 8, 13, 16, 6);
                g.FillEllipse(Brushes.White, 5, 13, 6, 6);
                g.FillEllipse(Brushes.White, 21, 13, 6, 6);
                using (var p = new Pen(Color.FromArgb(234, 88, 12), 1.8f))
                    g.DrawLine(p, 16, 13, 16, 19);
            });
        }

        public static Bitmap NhaCungCap() { return TaoChu(Color.FromArgb(8, 145, 178), "CC"); }
        public static Bitmap NhapKho() { return TaoChu(Color.FromArgb(22, 163, 74), "+"); }
        public static Bitmap TonKho() { return TaoChu(Color.FromArgb(217, 119, 6), "!"); }

        public static Bitmap BanHang() { return TaoChu(Color.FromArgb(22, 163, 74), "BH"); }
        public static Bitmap HoaDon() { return TaoChu(Color.FromArgb(15, 76, 129), "HD"); }

        public static Bitmap BieuDo(Color mau)
        {
            return TaoNen(mau, g =>
            {
                g.FillRectangle(Brushes.White, 8, 17, 3.5f, 7);
                g.FillRectangle(Brushes.White, 14.2f, 12, 3.5f, 12);
                g.FillRectangle(Brushes.White, 20.5f, 8, 3.5f, 16);
            });
        }
    }
}
