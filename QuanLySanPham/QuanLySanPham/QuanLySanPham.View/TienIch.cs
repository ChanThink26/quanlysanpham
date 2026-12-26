namespace QuanLySanPham.View
{
    public static class TienIch
    {
        // Lỗi nghiệp vụ (do Business ném ra) hiện đúng thông báo; lỗi khác (mất kết nối DB...) hiện chi tiết kỹ thuật
        public static void BaoLoi(Exception ex)
        {
            if (ex is ArgumentException || ex is InvalidOperationException)
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else
                MessageBox.Show("Lỗi khi làm việc với cơ sở dữ liệu.\nKiểm tra MySQL đã chạy và App.config đúng mật khẩu.\n\nChi tiết: "
                    + (ex.InnerException?.Message ?? ex.Message), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static bool XacNhan(string cauHoi) =>
            MessageBox.Show(cauHoi, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

        // Hiện số tiền/số lượng dạng 1,000,000 trên lưới
        public static void DinhDangSo(DataGridView dgv)
        {
            foreach (DataGridViewColumn c in dgv.Columns)
                if (c.ValueType == typeof(decimal) || c.ValueType == typeof(int))
                {
                    c.DefaultCellStyle.Format = "N0";
                    c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                else if (c.ValueType == typeof(DateTime))
                    c.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
        }
    }
}
