using QuanLySanPham.Business;
using QuanLySanPham.DataAccess.Entities;

namespace QuanLySanPham.View.Forms
{
    public partial class PhieuNhapForm : Form
    {
        private readonly IPhieuNhapService _pnService;
        private readonly ISanPhamService _spService;

        // Các dòng của phiếu đang lập (chưa lưu)
        private readonly List<ChiTietPhieuNhap> _dongMoi = new();

        public PhieuNhapForm(IPhieuNhapService pnService, ISanPhamService spService)
        {
            InitializeComponent();
            _pnService = pnService;
            _spService = spService;
        }

        private async void PhieuNhapForm_Load(object sender, EventArgs e)
        {
            btnXoaPhieu.Enabled = Session.LaAdmin;
            try
            {
                cboSanPham.DisplayMember = nameof(SanPham.TenSP);
                cboSanPham.ValueMember = nameof(SanPham.MaSP);
                cboSanPham.DataSource = await _spService.GetAllAsync();
                cboSanPham_SelectionChangeCommitted(sender, e);

                // Đổi ngày sẽ kích hoạt dtpNgay_ValueChanged để tải phiếu; nếu ngày không đổi thì tự tải
                if (dtpNgay.Value != DateTime.Today) dtpNgay.Value = DateTime.Today;
                else await TaiPhieuAsync();
            }
            catch (Exception ex) { TienIch.BaoLoi(ex); }
            HienDongMoi();
        }

        // ===== Phần xem phiếu đã lưu =====

        private async Task TaiPhieuAsync()
        {
            try
            {
                dgvPhieuNhap.DataSource = await _pnService.GetByNgayAsync(dtpNgay.Value);
                TienIch.DinhDangSo(dgvPhieuNhap);
                if (dgvPhieuNhap.Rows.Count == 0) dgvChiTiet.DataSource = null;
            }
            catch (Exception ex) { TienIch.BaoLoi(ex); }
        }

        private async void dtpNgay_ValueChanged(object sender, EventArgs e) => await TaiPhieuAsync();

        private async void dgvPhieuNhap_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPhieuNhap.CurrentRow?.DataBoundItem is not PhieuNhap pn) return;
            try
            {
                dgvChiTiet.DataSource = await _pnService.GetChiTietAsync(pn.MaPN);
                TienIch.DinhDangSo(dgvChiTiet);
            }
            catch (Exception ex) { TienIch.BaoLoi(ex); }
        }

        private async void btnXoaPhieu_Click(object sender, EventArgs e)
        {
            if (dgvPhieuNhap.CurrentRow?.DataBoundItem is not PhieuNhap pn) { MessageBox.Show("Hãy chọn phiếu cần xóa."); return; }
            if (!TienIch.XacNhan($"Xóa phiếu số {pn.MaPN}? Tồn kho sẽ bị trừ lại.")) return;
            try
            {
                await _pnService.XoaPhieuAsync(pn.MaPN);
                await TaiPhieuAsync();
                await TaiLaiSanPhamAsync();
            }
            catch (Exception ex) { TienIch.BaoLoi(ex); }
        }

        // ===== Phần lập phiếu mới =====

        // Chọn sản phẩm: gợi ý giá nhập bằng đơn giá hiện tại
        private void cboSanPham_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cboSanPham.SelectedItem is SanPham sp)
                nudGiaNhap.Value = Math.Min(sp.DonGia, nudGiaNhap.Maximum);
        }

        private void btnThemDong_Click(object sender, EventArgs e)
        {
            if (cboSanPham.SelectedItem is not SanPham sp) { MessageBox.Show("Hãy chọn sản phẩm."); return; }

            var dong = _dongMoi.FirstOrDefault(d => d.MaSP == sp.MaSP);
            if (dong != null)
                dong.SoLuong += (int)nudSoLuong.Value;   // đã có thì cộng dồn số lượng
            else
                _dongMoi.Add(new ChiTietPhieuNhap
                {
                    MaSP = sp.MaSP,
                    SanPham = sp,                          // chỉ để hiện tên trên lưới
                    SoLuong = (int)nudSoLuong.Value,
                    DonGiaNhap = nudGiaNhap.Value
                });
            HienDongMoi();
        }

        private void btnXoaDong_Click(object sender, EventArgs e)
        {
            if (dgvDongMoi.CurrentRow?.DataBoundItem is ChiTietPhieuNhap dong)
            {
                _dongMoi.Remove(dong);
                HienDongMoi();
            }
        }

        private void HienDongMoi()
        {
            dgvDongMoi.DataSource = null;          // gán lại để lưới vẽ lại danh sách
            dgvDongMoi.DataSource = _dongMoi.ToList();
            TienIch.DinhDangSo(dgvDongMoi);
            lblTongTien.Text = $"Tổng tiền: {_dongMoi.Sum(d => d.ThanhTien):N0} đ";
        }

        private async void btnLuuPhieu_Click(object sender, EventArgs e)
        {
            var pn = new PhieuNhap
            {
                NgayNhap = DateTime.Now,
                TenDN = Session.TaiKhoanHienTai?.TenDN,
                GhiChu = txtGhiChu.Text.Trim(),
                ChiTiets = _dongMoi.ToList()
            };

            btnLuuPhieu.Enabled = false;
            try
            {
                int maPN = await _pnService.LapPhieuAsync(pn);
                MessageBox.Show($"Đã lưu phiếu nhập số {maPN}. Tồn kho đã được cộng thêm.", "Thông báo");

                _dongMoi.Clear();
                txtGhiChu.Clear();
                HienDongMoi();
                if (dtpNgay.Value.Date != DateTime.Today) dtpNgay.Value = DateTime.Today;
                else await TaiPhieuAsync();
                await TaiLaiSanPhamAsync();
            }
            catch (Exception ex) { TienIch.BaoLoi(ex); }
            finally { btnLuuPhieu.Enabled = true; }
        }

        // Nạp lại danh sách sản phẩm (tồn kho vừa thay đổi)
        private async Task TaiLaiSanPhamAsync()
        {
            var maDangChon = cboSanPham.SelectedValue;
            cboSanPham.DataSource = await _spService.GetAllAsync();
            if (maDangChon != null) cboSanPham.SelectedValue = maDangChon;
        }

        private void btnDong_Click(object sender, EventArgs e) => Close();
    }
}
