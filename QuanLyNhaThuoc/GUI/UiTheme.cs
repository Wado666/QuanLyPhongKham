using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyNhaThuoc.GUI
{
    public static class UiTheme
    {
        public static readonly Color Primary = Color.FromArgb(15, 76, 129);
        public static readonly Color PrimaryDark = Color.FromArgb(10, 54, 92);
        public static readonly Color AccentGreen = Color.FromArgb(22, 163, 74);
        public static readonly Color DangerRed = Color.FromArgb(220, 38, 38);
        public static readonly Color WarningAmber = Color.FromArgb(217, 119, 6);
        public static readonly Color BgLight = Color.FromArgb(244, 247, 251);
        public static readonly Color CardWhite = Color.White;
        public static readonly Color TextDark = Color.FromArgb(30, 41, 59);
        public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);
        public static readonly Color BorderSubtle = Color.FromArgb(226, 232, 240);
        public static readonly Color RowAlt = Color.FromArgb(248, 250, 252);
        public static readonly Color SelectBg = Color.FromArgb(219, 234, 254);

        public static void ApDung(Form form)
        {
            if (form == null) return;
            form.BackColor = BgLight;
            form.ForeColor = TextDark;
            try { form.Icon = RibbonIcons.AppIcon(); } catch { }
            ApDungControl(form);
        }

        static void ApDungControl(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                var dgv = c as DataGridView;
                if (dgv != null)
                {
                    StyleGrid(dgv);
                    continue;
                }

                var btn = c as Button;
                if (btn != null)
                {
                    StyleButton(btn);
                    continue;
                }

                var grp = c as GroupBox;
                if (grp != null)
                {
                    grp.ForeColor = Primary;
                    grp.BackColor = CardWhite;
                    grp.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
                    foreach (Control child in grp.Controls)
                    {
                        if (!(child is Button) && !(child is DataGridView) && child.Font.Bold && !(child is GroupBox))
                            continue;
                        if (child is Label || child is TextBox || child is ComboBox || child is DateTimePicker || child is NumericUpDown)
                        {
                            child.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular);
                            child.ForeColor = TextDark;
                        }
                    }
                    ApDungControl(grp);
                    continue;
                }

                if (c is Panel && c.BackColor == SystemColors.Control)
                {
                    c.BackColor = CardWhite;
                }

                if (c.HasChildren)
                {
                    ApDungControl(c);
                }
            }
        }

        public static void StyleGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = CardWhite;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = BorderSubtle;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Primary;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 4, 6, 4);
            dgv.ColumnHeadersHeight = 36;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgv.DefaultCellStyle.BackColor = CardWhite;
            dgv.DefaultCellStyle.ForeColor = TextDark;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            dgv.DefaultCellStyle.SelectionBackColor = SelectBg;
            dgv.DefaultCellStyle.SelectionForeColor = TextDark;
            dgv.DefaultCellStyle.Padding = new Padding(6, 2, 6, 2);

            dgv.AlternatingRowsDefaultCellStyle.BackColor = RowAlt;
            dgv.RowTemplate.Height = 30;
            dgv.RowHeadersVisible = false;
        }

        public static void StyleButton(Button btn)
        {
            string t = (btn.Text ?? "").ToLowerInvariant();
            btn.FlatStyle = FlatStyle.Flat;
            btn.Cursor = Cursors.Hand;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn.FlatAppearance.BorderSize = 0;

            if (t.Contains("xóa") || t.Contains("hủy"))
            {
                btn.BackColor = DangerRed;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(185, 28, 28);
            }
            else if (t.Contains("lưu") || t.Contains("thêm") || t.Contains("xác nhận") || t.Contains("thanh toán") || t.Contains("nhập kho") || t.Contains("đăng nhập"))
            {
                btn.BackColor = AccentGreen;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            }
            else if (t.Contains("đóng") || t.Contains("thoát") || t.Contains("làm mới") || t.Contains("hiện tất cả"))
            {
                btn.BackColor = Color.FromArgb(226, 232, 240);
                btn.ForeColor = TextDark;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(203, 213, 225);
            }
            else
            {
                btn.BackColor = Primary;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.MouseOverBackColor = PrimaryDark;
            }
        }
    }
}
