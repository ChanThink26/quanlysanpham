using System.Drawing.Printing;
using System.Text;
using QuanLySanPham.Business;
using QuanLySanPham.Business.DTO;
using QuanLySanPham.DataAccess.Entities;

namespace QuanLySanPham.View.Forms
{
    public partial class ThongKeForm : Form
    {
        private readonly IThongKeService _tkService;
        private int _dongDangIn;   // dòng tiếp theo cần in (khi báo cáo dài hơn 1 trang)

        public ThongKeForm(IThongKeService tkService)
        {
            InitializeComponent();
            _tkService = tkService;
        }

        private void ThongKeForm_Load(object sender, EventArgs e)
        {
            cboLoaiThongKe.SelectedIndex = 0;   // gọi luôn cboLoaiThongKe_SelectedIndexChanged
        }

        // Thống kê theo loại không cần tham số
        private void cboLoaiThongKe_SelectedIndexChanged(object sender, EventArgs e)
        {
            nudThamSo.Enabled = cboLoaiThongKe.SelectedIndex != 0;
            lblThamSo.Text = cboLoaiThongKe.SelectedIndex == 2 ? "Lấy top:" : "Tồn kho dưới:";
        }

        private async void btnXem_Click(object sender, EventArgs e)
        {
            btnXem.Enabled = false;
            try
            {
                int thamSo = (int)nudThamSo.Value;
                switch (cboLoaiThongKe.SelectedIndex)
                {
                    case 0:
                        var ds = await _tkService.ThongKeTheoLoaiAsync();
                        dgvKetQua.DataSource = ds;
                        lblTongCong.Text = $"Tổng: {ds.Sum(x => x.SoSanPham)} sản phẩm, giá trị tồn {ds.Sum(x => x.TongGiaTri):N0} đ";
                        break;
                    case 1:
                        var sapHet = await _tkService.SapHetHangAsync(thamSo);
                        dgvKetQua.DataSource = sapHet;
                        lblTongCong.Text = $"Có {sapHet.Count} sản phẩm tồn kho dưới {thamSo}";
                        break;
                    case 2:
                        var top = await _tkService.TopGiaCaoAsync(thamSo);
                        dgvKetQua.DataSource = top;
                        lblTongCong.Text = $"Top {top.Count} sản phẩm giá cao nhất";
                        break;
                }
                TienIch.DinhDangSo(dgvKetQua);
            }
            catch (Exception ex) { TienIch.BaoLoi(ex); }
            finally { btnXem.Enabled = true; }
        }

        // ===== In báo cáo: vẽ tiêu đề + bảng từ dgvKetQua lên trang giấy =====

        private void btnIn_Click(object sender, EventArgs e)
        {
            if (dgvKetQua.Rows.Count == 0) { MessageBox.Show("Hãy bấm Xem để có dữ liệu trước khi in."); return; }
            printPreviewDialog1.WindowState = FormWindowState.Maximized;
            printPreviewDialog1.ShowDialog(this);
        }

        private void printDocument1_BeginPrint(object sender, PrintEventArgs e) => _dongDangIn = 0;

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            var g = e.Graphics;
            var vung = e.MarginBounds;
            using var fTieuDe = new Font("Segoe UI", 16, FontStyle.Bold);
            using var fDam = new Font("Segoe UI", 10, FontStyle.Bold);
            using var fThuong = new Font("Segoe UI", 10);
            float y = vung.Top;

            g.DrawString("BÁO CÁO: " + cboLoaiThongKe.Text.ToUpper(), fTieuDe, Brushes.Black, vung.Left, y);
            y += 35;
            g.DrawString($"Ngày in: {DateTime.Now:dd/MM/yyyy HH:mm}   Người in: {Session.TaiKhoanHienTai?.HoTen}", fThuong, Brushes.Black, vung.Left, y);
            y += 35;

            var cot = dgvKetQua.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).OrderBy(c => c.DisplayIndex).ToList();
            float rongCot = (float)vung.Width / cot.Count;
            float caoDong = fThuong.GetHeight(g) + 8;

            // Dòng tiêu đề cột
            for (int i = 0; i < cot.Count; i++)
            {
                var o = new RectangleF(vung.Left + i * rongCot, y, rongCot, caoDong);
                g.FillRectangle(Brushes.LightSteelBlue, o);
                g.DrawRectangle(Pens.Black, o.X, o.Y, o.Width, o.Height);
                g.DrawString(cot[i].HeaderText, fDam, Brushes.Black, o);
            }
            y += caoDong;

            // Các dòng dữ liệu, hết trang thì báo còn trang sau
            while (_dongDangIn < dgvKetQua.Rows.Count)
            {
                if (y + caoDong > vung.Bottom - 40) { e.HasMorePages = true; return; }
                var row = dgvKetQua.Rows[_dongDangIn];
                for (int i = 0; i < cot.Count; i++)
                {
                    var o = new RectangleF(vung.Left + i * rongCot, y, rongCot, caoDong);
                    g.DrawRectangle(Pens.Black, o.X, o.Y, o.Width, o.Height);
                    g.DrawString(row.Cells[cot[i].Index].FormattedValue?.ToString(), fThuong, Brushes.Black, o);
                }
                y += caoDong;
                _dongDangIn++;
            }

            g.DrawString(lblTongCong.Text, fDam, Brushes.Black, vung.Left, y + 10);
            e.HasMorePages = false;
        }

        // ===== Xuất CSV (mở được bằng Excel) =====

        private async void btnXuatCSV_Click(object sender, EventArgs e)
        {
            if (dgvKetQua.Rows.Count == 0) { MessageBox.Show("Hãy bấm Xem để có dữ liệu trước khi xuất."); return; }
            if (saveFileDialog1.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                var cot = dgvKetQua.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).OrderBy(c => c.DisplayIndex).ToList();
                // UTF8 có BOM để Excel đọc đúng tiếng Việt
                await using var w = new StreamWriter(saveFileDialog1.FileName, false, new UTF8Encoding(true));
                await w.WriteLineAsync(string.Join(",", cot.Select(c => Csv(c.HeaderText))));
                foreach (DataGridViewRow row in dgvKetQua.Rows)
                    await w.WriteLineAsync(string.Join(",", cot.Select(c => Csv(row.Cells[c.Index].Value?.ToString()))));
                MessageBox.Show("Đã xuất file: " + saveFileDialog1.FileName, "Thông báo");
            }
            catch (Exception ex) { MessageBox.Show("Không ghi được file: " + ex.Message, "Lỗi"); }
        }

        // Bọc giá trị trong dấu nháy kép để dấu phẩy bên trong không làm lệch cột
        private static string Csv(string s) => "\"" + (s ?? "").Replace("\"", "\"\"") + "\"";

        private void btnDong_Click(object sender, EventArgs e) => Close();
    }
}
