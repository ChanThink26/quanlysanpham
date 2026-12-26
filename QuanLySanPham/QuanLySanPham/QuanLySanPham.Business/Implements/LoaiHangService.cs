using QuanLySanPham.DataAccess;
using QuanLySanPham.DataAccess.Entities;

namespace QuanLySanPham.Business.Implements
{
    public class LoaiHangService : ILoaiHangService
    {
        private readonly ILoaiHangDAO _dao;
        public LoaiHangService(ILoaiHangDAO dao) { _dao = dao; }

        public Task<List<LoaiHang>> GetAllAsync() => _dao.GetAllAsync();

        public Task<List<LoaiHang>> SearchAsync(string tuKhoa) => _dao.SearchAsync(tuKhoa?.Trim());

        public async Task AddAsync(LoaiHang lh)
        {
            KiemTra(lh);
            await _dao.AddAsync(lh);
        }

        public async Task UpdateAsync(LoaiHang lh)
        {
            if (lh.MaLoai <= 0) throw new ArgumentException("Hãy chọn loại hàng cần sửa.");
            KiemTra(lh);
            await _dao.UpdateAsync(lh);
        }

        public async Task DeleteAsync(int maLoai)
        {
            if (await _dao.CoSanPhamAsync(maLoai))
                throw new InvalidOperationException("Không thể xóa: loại hàng này vẫn còn sản phẩm.");
            await _dao.DeleteAsync(maLoai);
        }

        private static void KiemTra(LoaiHang lh)
        {
            lh.TenLoai = lh.TenLoai?.Trim();
            if (string.IsNullOrEmpty(lh.TenLoai)) throw new ArgumentException("Tên loại không được để trống.");
            if (lh.TenLoai.Length > 100) throw new ArgumentException("Tên loại tối đa 100 ký tự.");
        }
    }
}
