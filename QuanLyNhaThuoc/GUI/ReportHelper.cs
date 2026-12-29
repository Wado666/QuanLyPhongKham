using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using QuanLyNhaThuoc.BLL;

namespace QuanLyNhaThuoc.GUI
{
    public static class ReportHelper
    {
        public const string TenPhongKham = "PHÒNG KHÁM & NHÀ THUỐC ĐA KHOA";

        public static string TenNguoiLap()
        {
            if (PhienDangNhap.HienTai == null) return "Không xác định";
            return PhienDangNhap.HienTai.HoTen + " (" + PhienDangNhap.HienTai.VaiTro + ")";
        }

        public static void XuatExcelCsv(Form owner, string tenFileMacDinh, string tieuDe, string moTaBoLoc, DataGridView dgv, string dongTongKet)
        {
            var cotHien = LayCotHien(dgv);
            if (cotHien.Count == 0)
            {
                MessageBox.Show(owner, "Không có dữ liệu để xuất.", "Xuất báo cáo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var sfd = new SaveFileDialog
            {
                Filter = "CSV (mở bằng Excel)|*.csv",
                FileName = tenFileMacDinh + "_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".csv"
            })
            {
                if (sfd.ShowDialog(owner) != DialogResult.OK) return;
                try
                {
                    var sb = new StringBuilder();
                    sb.AppendLine(Esc(TenPhongKham));
                    sb.AppendLine(Esc(tieuDe));
                    if (!string.IsNullOrWhiteSpace(moTaBoLoc)) sb.AppendLine(Esc(moTaBoLoc));
                    sb.AppendLine(Esc("Ngày xuất: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm") + " | Người lập: " + TenNguoiLap()));
                    sb.AppendLine();

                    for (int i = 0; i < cotHien.Count; i++)
                        sb.Append(i > 0 ? "," : "").Append(Esc(cotHien[i].HeaderText));
                    sb.AppendLine();

                    foreach (DataGridViewRow r in dgv.Rows)
                    {
                        if (r.IsNewRow) continue;
                        for (int i = 0; i < cotHien.Count; i++)
                            sb.Append(i > 0 ? "," : "").Append(Esc(Convert.ToString(r.Cells[cotHien[i].Index].Value)));
                        sb.AppendLine();
                    }

                    if (!string.IsNullOrWhiteSpace(dongTongKet))
                    {
                        sb.AppendLine();
                        sb.AppendLine(Esc(dongTongKet));
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                    MessageBox.Show(owner, "Đã xuất báo cáo:\n" + sfd.FileName, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (IOException ex)
                {
                    MessageBox.Show(owner, "Không thể ghi file (có thể file đang mở):\n" + ex.Message, "Lỗi xuất file", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (UnauthorizedAccessException ex)
                {
                    MessageBox.Show(owner, "Không có quyền ghi tại đường dẫn đã chọn:\n" + ex.Message, "Lỗi xuất file", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public static void XemVaIn(Form owner, string tieuDe, string moTaBoLoc, DataGridView dgv, string dongTongKet)
        {
            var cotHien = LayCotHien(dgv);
            if (cotHien.Count == 0)
            {
                MessageBox.Show(owner, "Không có dữ liệu để in.", "In báo cáo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int rowIndex = 0;
            int pageNum = 0;
            string ngayXuat = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            string nguoiLap = TenNguoiLap();

            using (var doc = new PrintDocument())
            {
                doc.DocumentName = tieuDe;
                doc.BeginPrint += (s, e) => { rowIndex = 0; pageNum = 0; };
                doc.PrintPage += (s, e) =>
                {
                    pageNum++;
                    Graphics g = e.Graphics;
                    Rectangle area = e.MarginBounds;
                    int y = area.Top;

                    using (var fClinic = new Font("Segoe UI", 11F, FontStyle.Bold))
                    using (var fTitle = new Font("Segoe UI", 14F, FontStyle.Bold))
                    using (var fSub = new Font("Segoe UI", 9.5F, FontStyle.Regular))
                    using (var fBold = new Font("Segoe UI", 9.5F, FontStyle.Bold))
                    using (var fFooter = new Font("Segoe UI", 8.5F, FontStyle.Italic))
                    using (var pen = new Pen(Color.Gray))
                    using (var brHead = new SolidBrush(Color.FromArgb(230, 238, 248)))
                    {
                        var sfCenter = new StringFormat { Alignment = StringAlignment.Center };
                        var sfLeft = new StringFormat { Alignment = StringAlignment.Near, Trimming = StringTrimming.EllipsisCharacter };

                        g.DrawString(TenPhongKham, fClinic, Brushes.Navy, new RectangleF(area.Left, y, area.Width, 22), sfCenter);
                        y += 24;
                        g.DrawString(tieuDe.ToUpperInvariant(), fTitle, Brushes.Black, new RectangleF(area.Left, y, area.Width, 28), sfCenter);
                        y += 30;

                        if (!string.IsNullOrWhiteSpace(moTaBoLoc))
                        {
                            g.DrawString(moTaBoLoc, fSub, Brushes.DimGray, new RectangleF(area.Left, y, area.Width, 20), sfCenter);
                            y += 22;
                        }

                        g.DrawString("Ngày xuất: " + ngayXuat, fSub, Brushes.DimGray, area.Left, y);
                        y += 24;

                        int colWidth = Math.Max(60, area.Width / cotHien.Count);
                        int rowH = 26;
                        int footerReserve = 50;

                        g.FillRectangle(brHead, area.Left, y, area.Width, rowH);
                        for (int i = 0; i < cotHien.Count; i++)
                        {
                            var rect = new Rectangle(area.Left + i * colWidth, y, colWidth, rowH);
                            g.DrawRectangle(pen, rect);
                            g.DrawString(cotHien[i].HeaderText, fBold, Brushes.Black, new RectangleF(rect.X + 4, rect.Y + 4, rect.Width - 8, rect.Height - 6), sfLeft);
                        }
                        y += rowH;

                        while (rowIndex < dgv.Rows.Count)
                        {
                            DataGridViewRow r = dgv.Rows[rowIndex];
                            if (r.IsNewRow) { rowIndex++; continue; }

                            if (y + rowH > area.Bottom - footerReserve)
                            {
                                VeChanTrang(g, area, fFooter, nguoiLap, pageNum);
                                e.HasMorePages = true;
                                return;
                            }

                            for (int i = 0; i < cotHien.Count; i++)
                            {
                                var rect = new Rectangle(area.Left + i * colWidth, y, colWidth, rowH);
                                g.DrawRectangle(pen, rect);
                                string val = Convert.ToString(r.Cells[cotHien[i].Index].Value);
                                g.DrawString(val, fSub, Brushes.Black, new RectangleF(rect.X + 4, rect.Y + 4, rect.Width - 8, rect.Height - 6), sfLeft);
                            }
                            y += rowH;
                            rowIndex++;
                        }

                        if (!string.IsNullOrWhiteSpace(dongTongKet))
                        {
                            y += 10;
                            if (y + 24 > area.Bottom - 26)
                            {
                                VeChanTrang(g, area, fFooter, nguoiLap, pageNum);
                                e.HasMorePages = true;
                                return;
                            }
                            g.DrawString(dongTongKet, fBold, Brushes.Black, new RectangleF(area.Left, y, area.Width, 24), sfLeft);
                        }

                        VeChanTrang(g, area, fFooter, nguoiLap, pageNum);
                        e.HasMorePages = false;
                    }
                };

                using (var dlg = new PrintPreviewDialog { Document = doc, Width = 1000, Height = 700, StartPosition = FormStartPosition.CenterParent })
                {
                    dlg.ShowDialog(owner);
                }
            }
        }

        static void VeChanTrang(Graphics g, Rectangle area, Font fFooter, string nguoiLap, int pageNum)
        {
            int y = area.Bottom - 20;
            g.DrawLine(Pens.LightGray, area.Left, y - 4, area.Right, y - 4);
            g.DrawString("Người lập: " + nguoiLap, fFooter, Brushes.DimGray, area.Left, y);
            var sfRight = new StringFormat { Alignment = StringAlignment.Far };
            g.DrawString("Trang " + pageNum, fFooter, Brushes.DimGray, new RectangleF(area.Left, y, area.Width, 20), sfRight);
        }

        static List<DataGridViewColumn> LayCotHien(DataGridView dgv)
        {
            var ds = new List<DataGridViewColumn>();
            foreach (DataGridViewColumn c in dgv.Columns)
                if (c.Visible) ds.Add(c);
            return ds;
        }

        static string Esc(string s)
        {
            if (s == null) return "";
            if (s.Contains(",") || s.Contains("\"") || s.Contains("\n"))
                return "\"" + s.Replace("\"", "\"\"") + "\"";
            return s;
        }
    }
}
