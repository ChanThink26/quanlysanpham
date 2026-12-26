using QuanLySanPham.Business;

namespace QuanLySanPham.View.Forms
{
    public partial class DangNhapForm : Form
    {
        private readonly ITaiKhoanService _tkService;

        public DangNhapForm(ITaiKhoanService tkService)
        {
            InitializeComponent();
            _tkService = tkService;
        }

        private async void btnDangNhap_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            string tenDN = txtTenDN.Text.Trim();
            string matKhau = txtMatKhau.Text;

            if (tenDN == "") { errorProvider1.SetError(txtTenDN, "Chưa nhập tên đăng nhập"); txtTenDN.Focus(); return; }
            if (matKhau == "") { errorProvider1.SetError(txtMatKhau, "Chưa nhập mật khẩu"); txtMatKhau.Focus(); return; }

            btnDangNhap.Enabled = false;          // tránh bấm nhiều lần trong lúc chờ DB
            try
            {
                var tk = await _tkService.DangNhapAsync(tenDN, matKhau);
                if (tk == null)
                {
                    MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu.", "Đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMatKhau.SelectAll();
                    txtMatKhau.Focus();
                    return;
                }
                Session.TaiKhoanHienTai = tk;
                DialogResult = DialogResult.OK;   // đóng hộp thoại, MainForm nhận kết quả OK
            }
            catch (Exception ex) { TienIch.BaoLoi(ex); }
            finally { btnDangNhap.Enabled = true; }
        }

        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked;
        }
    }
}
