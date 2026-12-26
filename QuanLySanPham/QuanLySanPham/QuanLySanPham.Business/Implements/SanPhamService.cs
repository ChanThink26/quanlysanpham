using QuanLySanPham.DataAccess;
using QuanLySanPham.DataAccess.Entities;

namespace QuanLySanPham.Business.Implements
{
    public class SanPhamService : ISanPhamService
    {
        private readonly ISanPhamDAO _dao;
        public SanPhamService(ISanPhamDAO dao) { _dao = dao; }

        public Task<List<SanPham>> GetAllAsync() => _dao.GetAllAsync();

        public Task<List<SanPham>> SearchAsync(string tuKhoa, int? maLoai) => _dao.SearchAsync(tuKhoa?.Trim(), maLoai);

        public async Task AddAsync(SanPham sp)
        {
            KiemTra(sp);
            if (await _dao.ExistsAsync(sp.MaSP))
                throw new InvalidOperationException($"Mã sản phẩm {sp.MaSP} đã tồn tại.");
            await _dao.AddAsync(sp);
        }

        public async Task UpdateAsync(SanPham sp)
        {
            KiemTra(sp);
            if (!await _dao.ExistsAsync(sp.MaSP))
                throw new InvalidOperationException($"Không tìm thấy sản phẩm {sp.MaSP}.");
            await _dao.UpdateAsync(sp);
        }

        public async Task DeleteAsync(string maSP)
        {
            if (await _dao.CoPhieuNhapAsync(maSP))
                throw new InvalidOperationException("Không thể xóa: sản phẩm đã có trong phiếu nhập.");
            await _dao.DeleteAsync(maSP);
        }

        private static void KiemTra(SanPham sp)
        {
            sp.MaSP = sp.MaSP?.Trim().ToUpper();
            sp.TenSP = sp.TenSP?.Trim();
            if (string.IsNullOrEmpty(sp.MaSP)) throw new ArgumentException("Mã sản phẩm không được để trống.");
            if (sp.MaSP.Length > 10) throw new ArgumentException("Mã sản phẩm tối đa 10 ký tự.");
            if (string.IsNullOrEmpty(sp.TenSP)) throw new ArgumentException("Tên sản phẩm không được để trống.");
            if (sp.DonGia <= 0) throw new ArgumentException("Đơn giá phải lớn hơn 0.");
            if (sp.SoLuong < 0) throw new ArgumentException("Số lượng không được âm.");
            if (sp.MaLoai <= 0) throw new ArgumentException("Hãy chọn loại hàng.");
        }
    }
}
