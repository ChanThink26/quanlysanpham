using QuanLySanPham.DataAccess.Entities;

namespace QuanLySanPham.Business
{
    public interface ISanPhamService
    {
        Task<List<SanPham>> GetAllAsync();
        Task<List<SanPham>> SearchAsync(string tuKhoa, int? maLoai);
        Task AddAsync(SanPham sp);
        Task UpdateAsync(SanPham sp);
        Task DeleteAsync(string maSP);
    }
}
