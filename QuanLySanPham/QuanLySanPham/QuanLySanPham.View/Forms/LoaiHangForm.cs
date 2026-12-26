using QuanLySanPham.Business;
using QuanLySanPham.DataAccess.Entities;

namespace QuanLySanPham.View.Forms
{
    public partial class LoaiHangForm : Form
    {
        private readonly ILoaiHangService _lhService;

        public LoaiHangForm(ILoaiHangService lhService)
        {
            InitializeComponent();
            _lhService = lhService;
        }

        private async void LoaiHangForm_Load(object sender, EventArgs e) => await TaiLaiAsync();

        private async Task TaiLaiAsync()
        {
            try
            {
                var ds = await _lhService.SearchAsync(txtTimKiem.Text);
                dgvLoaiHang.DataSource = ds;

                bool dangTim = txtTimKiem.Text.Trim() != "";
                lblSoLoai.Text = dangTim ? $"Tìm thấy: {ds.Count} loại" : $"Tổng số: {ds.Count} loại";

                // Lưới trống thì xóa ô nhập, tránh sửa/xóa nhầm loại không còn hiện trên lưới
                if (ds.Count == 0) XoaONhap();
            }
            catch (Exception ex) { TienIch.BaoLoi(ex); }
        }

        private async void btnTim_Click(object sender, EventArgs e) => await TaiLaiAsync();

        // Nhấn Enter trong ô tìm kiếm cũng tìm như bấm nút Tìm
        private async void txtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;               // chặn tiếng "bíp" của Windows
            await TaiLaiAsync();
        }

        private async void btnTatCa_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            await TaiLaiAsync();
        }

        // Chọn dòng trên lưới: đổ dữ liệu xuống các ô nhập
        private void dgvLoaiHang_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvLoaiHang.CurrentRow?.DataBoundItem is not LoaiHang lh) return;
            txtMaLoai.Text = lh.MaLoai.ToString();
            txtTenLoai.Text = lh.TenLoai;
            txtMoTa.Text = lh.MoTa;
            errorProvider1.Clear();
        }

        private LoaiHang DocForm() => new LoaiHang
        {
            MaLoai = int.TryParse(txtMaLoai.Text, out int ma) ? ma : 0,
            TenLoai = txtTenLoai.Text,
            MoTa = txtMoTa.Text.Trim()
        };

        private bool KiemTraNhap()
        {
            errorProvider1.Clear();
            if (txtTenLoai.Text.Trim() == "")
            {
                errorProvider1.SetError(txtTenLoai, "Nhập tên loại");
                txtTenLoai.Focus();
                return false;
            }
            return true;
        }

        private async void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraNhap()) return;
            try
            {
                var lh = DocForm();
                lh.MaLoai = 0;                       // mã tự tăng do DB cấp
                await _lhService.AddAsync(lh);
                txtTimKiem.Clear();                  // bỏ lọc để thấy loại vừa thêm
                await TaiLaiAsync();
                MessageBox.Show("Đã thêm loại hàng.", "Thông báo");
            }
            catch (Exception ex) { TienIch.BaoLoi(ex); }
        }

        private async void btnSua_Click(object sender, EventArgs e)
        {
            if (!KiemTraNhap()) return;
            try
            {
                await _lhService.UpdateAsync(DocForm());
                await TaiLaiAsync();
                MessageBox.Show("Đã cập nhật loại hàng.", "Thông báo");
            }
            catch (Exception ex) { TienIch.BaoLoi(ex); }
        }

        private async void btnXoa_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaLoai.Text, out int ma)) { MessageBox.Show("Hãy chọn loại hàng cần xóa."); return; }
            if (!TienIch.XacNhan($"Xóa loại hàng \"{txtTenLoai.Text}\"?")) return;
            try
            {
                await _lhService.DeleteAsync(ma);
                btnLamMoi_Click(sender, e);
                await TaiLaiAsync();
            }
            catch (Exception ex) { TienIch.BaoLoi(ex); }
        }

        private void XoaONhap()
        {
            txtMaLoai.Clear();
            txtTenLoai.Clear();
            txtMoTa.Clear();
            errorProvider1.Clear();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            XoaONhap();
            txtTenLoai.Focus();
        }

        private void btnDong_Click(object sender, EventArgs e) => Close();
    }
}
