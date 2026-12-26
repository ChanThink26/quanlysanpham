using QuanLySanPham.DataAccess;
using QuanLySanPham.DataAccess.Entities;

namespace QuanLySanPham.Business.Implements
{
    public class PhieuNhapService : IPhieuNhapService
    {
        private readonly IPhieuNhapDAO _dao;
        public PhieuNhapService(IPhieuNhapDAO dao) { _dao = dao; }

        public Task<List<PhieuNhap>> GetByNgayAsync(DateTime ngay) => _dao.GetByNgayAsync(ngay);

        public Task<List<ChiTietPhieuNhap>> GetChiTietAsync(int maPN) => _dao.GetChiTietAsync(maPN);

        public async Task<int> LapPhieuAsync(PhieuNhap pn)
        {
            if (string.IsNullOrEmpty(pn.TenDN)) throw new ArgumentException("Chưa đăng nhập.");
            if (pn.ChiTiets.Count == 0) throw new ArgumentException("Phiếu nhập phải có ít nhất 1 sản phẩm.");
            if (pn.ChiTiets.Any(ct => ct.SoLuong <= 0)) throw new ArgumentException("Số lượng nhập phải lớn hơn 0.");
            if (pn.ChiTiets.Any(ct => ct.DonGiaNhap < 0)) throw new ArgumentException("Giá nhập không được âm.");
            if (pn.ChiTiets.GroupBy(ct => ct.MaSP).Any(g => g.Count() > 1))
                throw new ArgumentException("Một sản phẩm chỉ được xuất hiện 1 dòng trong phiếu.");

            return await _dao.AddAsync(pn);
        }

        public Task XoaPhieuAsync(int maPN) => _dao.DeleteAsync(maPN);
    }
}
