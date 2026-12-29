using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using QuanLyNhaThuoc.BLL;

namespace QuanLyNhaThuoc.GUI
{
    public partial class FormBaoCao : Form
    {
        public FormBaoCao()
        {
            InitializeComponent();   // giao diện nằm trong FormBaoCao.Designer.cs
            UiTheme.ApDung(this);

            cboBaoCao.Items.AddRange(KhoBaoCao.DanhSachBaoCao);
            cboBaoCao.SelectedIndex = 0;
        }

        private void cboBaoCao_SelectedIndexChanged(object sender, EventArgs e)
        {
            dgvBaoCao.DataSource = KhoBaoCao.Lay((string)cboBaoCao.SelectedItem);
            if (dgvBaoCao.Columns.Contains("Cảnh báo"))
                foreach (DataGridViewRow r in dgvBaoCao.Rows)
                    if (Convert.ToString(r.Cells["Cảnh báo"].Value) != "")
                        r.Cells["Cảnh báo"].Style.ForeColor = Color.Firebrick;
        }

        private void BtnXuat_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog { Filter = "CSV (mở bằng Excel)|*.csv", FileName = ((string)cboBaoCao.SelectedItem).Replace(" ", "_") + ".csv" })
            {
                if (sfd.ShowDialog() != DialogResult.OK) return;
                var sb = new StringBuilder();
                for (int i = 0; i < dgvBaoCao.Columns.Count; i++)
                    sb.Append(i > 0 ? "," : "").Append(Esc(dgvBaoCao.Columns[i].HeaderText));
                sb.AppendLine();
                foreach (DataGridViewRow r in dgvBaoCao.Rows)
                {
                    for (int i = 0; i < dgvBaoCao.Columns.Count; i++)
                        sb.Append(i > 0 ? "," : "").Append(Esc(Convert.ToString(r.Cells[i].Value)));
                    sb.AppendLine();
                }
                // UTF-8 có BOM để Excel hiển thị đúng tiếng Việt
                File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                MessageBox.Show("Đã xuất file:\n" + sfd.FileName, "Xuất báo cáo");
            }
        }

        static string Esc(string s)
        {
            if (s == null) return "";
            if (s.Contains(",") || s.Contains("\"") || s.Contains("\n")) return "\"" + s.Replace("\"", "\"\"") + "\"";
            return s;
        }
    }
}
