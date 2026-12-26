using Microsoft.Extensions.DependencyInjection;

namespace QuanLySanPham.View.Forms
{
    public partial class MainForm : Form
    {
        // Dùng để lấy các form con từ DI container
        private readonly IServiceProvider _provider;

        public MainForm(IServiceProvider provider)
        {
            InitializeComponent();
            _provider = provider;
        }

        // Form vừa hiện lên: cập nhật menu rồi mở luôn hộp thoại đăng nhập
        private void MainForm_Shown(object sender, EventArgs e)
        {
            CapNhatMenu();
            mnuDangNhap.PerformClick();
        }

        // Bật/tắt menu theo trạng thái đăng nhập và quyền
        private void CapNhatMenu()
        {
            bool dn = Session.DaDangNhap;
            mnuDangNhap.Enabled = !dn;
            mnuDangXuat.Enabled = dn;
            mnuDanhMuc.Enabled = dn;
            mnuNghiepVu.Enabled = dn;
            mnuLoaiHang.Enabled = Session.LaAdmin;   // nhân viên không được sửa danh mục loại hàng
            mnuBaoCao.Enabled = Session.LaAdmin;     // chỉ Admin xem báo cáo
            lblTrangThai.Text = dn
                ? $"Đang đăng nhập: {Session.TaiKhoanHienTai.HoTen} ({Session.TaiKhoanHienTai.QuyenHan})"
                : "Chưa đăng nhập";
        }

        // Mở form con trong MDI; nếu form loại đó đã mở thì chỉ đưa lên trước
        private void MoForm<T>() where T : Form
        {
            var daMo = MdiChildren.OfType<T>().FirstOrDefault();
            if (daMo != null) { daMo.Activate(); return; }

            var f = _provider.GetRequiredService<T>();
            f.MdiParent = this;
            f.WindowState = FormWindowState.Maximized;
            f.Show();
        }

        private void mnuDangNhap_Click(object sender, EventArgs e)
        {
            using var f = _provider.GetRequiredService<DangNhapForm>();
            if (f.ShowDialog(this) == DialogResult.OK)
                CapNhatMenu();
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            if (!TienIch.XacNhan("Bạn muốn đăng xuất?")) return;
            foreach (var f in MdiChildren) f.Close();
            Session.TaiKhoanHienTai = null;
            CapNhatMenu();
        }

        private void mnuThoat_Click(object sender, EventArgs e) => Close();

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!TienIch.XacNhan("Thoát chương trình?")) e.Cancel = true;
        }

        private void mnuLoaiHang_Click(object sender, EventArgs e) => MoForm<LoaiHangForm>();
        private void mnuSanPham_Click(object sender, EventArgs e) => MoForm<SanPhamForm>();
        private void mnuPhieuNhap_Click(object sender, EventArgs e) => MoForm<PhieuNhapForm>();
        private void mnuThongKe_Click(object sender, EventArgs e) => MoForm<ThongKeForm>();
    }
}
