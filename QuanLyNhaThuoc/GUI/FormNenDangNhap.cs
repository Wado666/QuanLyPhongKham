using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QuanLyNhaThuoc.GUI
{
    public class FormNenDangNhap : Form
    {
        Bitmap _anhNen;

        public FormNenDangNhap()
        {
            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Maximized;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            DoubleBuffered = true;
            BackColor = Color.FromArgb(15, 38, 66);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            TaoAnhNenMo();
            Invalidate();
        }

        void TaoAnhNenMo()
        {
            int w = Math.Max(800, ClientSize.Width);
            int h = Math.Max(600, ClientSize.Height);

            using (var raw = new Bitmap(w / 4, h / 4))
            using (var g = Graphics.FromImage(raw))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                int sw = raw.Width;
                int sh = raw.Height;

                g.Clear(Color.FromArgb(230, 238, 248));

                using (var brRibbon = new SolidBrush(Color.White))
                    g.FillRectangle(brRibbon, 0, 0, sw, Math.Max(26, sh / 5));

                using (var brTab = new SolidBrush(Color.FromArgb(15, 76, 129)))
                    g.FillRectangle(brTab, 0, 0, sw, Math.Max(8, sh / 18));

                int pad = Math.Max(8, sw / 40);
                int bannerY = Math.Max(32, sh / 4);
                int bannerH = Math.Max(22, sh / 7);
                using (var brBanner = new SolidBrush(Color.FromArgb(15, 76, 129)))
                    g.FillRectangle(brBanner, pad, bannerY, sw - pad * 2, bannerH);

                int kpiY = bannerY + bannerH + pad / 2;
                int kpiH = Math.Max(24, sh / 6);
                int gap = Math.Max(4, sw / 80);
                int cardW = (sw - pad * 2 - gap * 3) / 4;
                Color[] mau =
                {
                    Color.FromArgb(15, 76, 129),
                    Color.FromArgb(13, 148, 136),
                    Color.FromArgb(217, 119, 6),
                    Color.FromArgb(220, 38, 38)
                };
                for (int i = 0; i < 4; i++)
                {
                    int x = pad + i * (cardW + gap);
                    using (var brCard = new SolidBrush(Color.White))
                        g.FillRectangle(brCard, x, kpiY, cardW, kpiH);
                    using (var brTop = new SolidBrush(mau[i]))
                        g.FillRectangle(brTop, x, kpiY, cardW, Math.Max(2, sh / 90));
                }

                int bottomY = kpiY + kpiH + pad / 2;
                int bottomH = Math.Max(40, sh - bottomY - pad);
                int leftW = (int)((sw - pad * 2 - gap) * 0.65f);
                using (var brCard = new SolidBrush(Color.White))
                {
                    g.FillRectangle(brCard, pad, bottomY, leftW, bottomH);
                    g.FillRectangle(brCard, pad + leftW + gap, bottomY, sw - pad * 2 - gap - leftW, bottomH);
                }
                using (var brHeader = new SolidBrush(Color.FromArgb(15, 76, 129)))
                    g.FillRectangle(brHeader, pad + 6, bottomY + 12, leftW - 12, Math.Max(6, sh / 30));

                var blurred = new Bitmap(w, h);
                using (var gb = Graphics.FromImage(blurred))
                {
                    gb.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    gb.DrawImage(raw, new Rectangle(0, 0, w, h));
                    using (var brOverlay = new SolidBrush(Color.FromArgb(145, 10, 30, 56)))
                        gb.FillRectangle(brOverlay, 0, 0, w, h);
                }

                if (_anhNen != null) _anhNen.Dispose();
                _anhNen = blurred;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (_anhNen != null)
                e.Graphics.DrawImageUnscaled(_anhNen, 0, 0);
            else
                e.Graphics.Clear(Color.FromArgb(15, 38, 66));
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _anhNen != null)
            {
                _anhNen.Dispose();
                _anhNen = null;
            }
            base.Dispose(disposing);
        }
    }
}
