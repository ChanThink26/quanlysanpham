using QuanLySanPham.Business;
using QuanLySanPham.DataAccess.Entities;

namespace QuanLySanPham.View.Forms
{
    public partial class SanPhamForm : Form
    {
        private readonly ISanPhamService _spService;
        private readonly ILoaiHangService _lhService;

        public SanPhamForm(ISanPhamService spService, ILoaiHangService lhService)
        {
            InitializeComponent();
            _spService = spService;
            _lhService = lhService;
        }

        private async void SanPhamForm_Load(object sender, EventArgs e)
        {
            // Phân quyền: nhân viên chỉ được xem và tìm kiếm
            btnThem.Enabled = btnSua.Enabled = btnXoa.Enabled = Session.LaAdmin;

            try
            {
                var dsLoai = await _lhService.GetAllAsync();

                // ComboBox lọc: thêm dòng "Tất cả" (MaLoai = 0) ở đầu
                var dsLoc = new List<LoaiHang> { new LoaiHang { MaLoai = 0, TenLoai = "-- Tất cả --" } };
                dsLoc.AddRange(dsLoai);
                cboLocLoai.DisplayMember = nameof(LoaiHang.TenLoai);
                cboLocLoai.ValueMember = nameof(LoaiHang.MaLoai);
                cboLocLoai.DataSource = dsLoc;

                // ComboBox nhập liệu: chỉ các loại thật
                cboLoaiHang.DisplayMember = nameof(LoaiHang.TenLoai);
                cboLoaiHang.ValueMember = nameof(LoaiHang.MaLoai);
                cboLoaiHang.DataSource = dsLoai;

                await TaiLaiAsync();
            }
            catch (Exception ex) { TienIch.BaoLoi(ex); }
        }

        private async Task TaiLaiAsync()
        {
            try
            {
                int maLoai = (int)(cboLocLoai.SelectedValue ?? 0);
                dgvSanPham.DataSource = await _spService.SearchAsync(txtTimKiem.Text, maLoai == 0 ? null : maLoai);
                TienIch.DinhDangSo(dgvSanPham);
            }
            catch (Exception ex) { TienIch.BaoLoi(ex); }
        }

        private async void cboLocLoai_SelectionChangeCommitted(object sender, EventArgs e) => await TaiLaiAsync();
        private async void btnTim_Click(object sender, EventArgs e) => await TaiLaiAsync();

        private void dgvSanPham_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSanPham.CurrentRow?.DataBoundItem is not SanPham sp) return;
            txtMaSP.Text = sp.MaSP;
            txtMaSP.ReadOnly = true;                 // không cho đổi khóa chính khi sửa
            txtTenSP.Text = sp.TenSP;
            cboLoaiHang.SelectedValue = sp.MaLoai;
            nudDonGia.Value = Math.Min(sp.DonGia, nudDonGia.Maximum);
            nudSoLuong.Value = Math.Min(sp.SoLuong, nudSoLuong.Maximum);
            cboDonVi.Text = sp.DonVi;
            errorProvider1.Clear();
        }

        private SanPham DocForm() => new SanPham
        {
            MaSP = txtMaSP.Text,
            TenSP = txtTenSP.Text,
            MaLoai = (int)(cboLoaiHang.SelectedValue ?? 0),
            DonGia = nudDonGia.Value,
            SoLuong = (int)nudSoLuong.Value,
            DonVi = cboDonVi.Text.Trim()
        };

        private bool KiemTraNhap()
        {
            errorProvider1.Clear();
            bool ok = true;
            if (txtMaSP.Text.Trim() == "") { errorProvider1.SetError(txtMaSP, "Nhập mã sản phẩm"); ok = false; }
            if (txtTenSP.Text.Trim() == "") { errorProvider1.SetError(txtTenSP, "Nhập tên sản phẩm"); ok = false; }
            if (cboLoaiHang.SelectedValue == null) { errorProvider1.SetError(cboLoaiHang, "Chọn loại hàng"); ok = false; }
            if (nudDonGia.Value <= 0) { errorProvider1.SetError(nudDonGia, "Đơn giá phải lớn hơn 0"); ok = false; }
            return ok;
        }

        private async void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraNhap()) return;
            try
            {
                await _spService.AddAsync(DocForm());
                await TaiLaiAsync();
                MessageBox.Show("Đã thêm sản phẩm.", "Thông báo");
            }
            catch (Exception ex) { TienIch.BaoLoi(ex); }
        }

        private async void btnSua_Click(object sender, EventArgs e)
        {
            if (!KiemTraNhap()) return;
            try
            {
                await _spService.UpdateAsync(DocForm());
                await TaiLaiAsync();
                MessageBox.Show("Đã cập nhật sản phẩm.", "Thông báo");
            }
            catch (Exception ex) { TienIch.BaoLoi(ex); }
        }

        private async void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaSP.Text == "" || !txtMaSP.ReadOnly) { MessageBox.Show("Hãy chọn sản phẩm cần xóa."); return; }
            if (!TienIch.XacNhan($"Xóa sản phẩm {txtMaSP.Text}?")) return;
            try
            {
                await _spService.DeleteAsync(txtMaSP.Text);
                btnLamMoi_Click(sender, e);
                await TaiLaiAsync();
            }
            catch (Exception ex) { TienIch.BaoLoi(ex); }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaSP.ReadOnly = false;
            txtMaSP.Clear();
            txtTenSP.Clear();
            nudDonGia.Value = 0;
            nudSoLuong.Value = 0;
            cboDonVi.Text = "";
            errorProvider1.Clear();
            txtMaSP.Focus();
        }

        private void btnDong_Click(object sender, EventArgs e) => Close();
    }
}
