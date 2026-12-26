using QuanLySanPham.DataAccess.Entities;

namespace QuanLySanPham.DataAccess
{
    public interface ISanPhamDAO
    {
        Task<List<SanPham>> GetAllAsync();
        Task<List<SanPham>> SearchAsync(string tuKhoa, int? maLoai);  // maLoai = null: mọi loại
        Task<bool> ExistsAsync(string maSP);
        Task<bool> CoPhieuNhapAsync(string maSP);
        Task AddAsync(SanPham sp);
        Task UpdateAsync(SanPham sp);
        Task DeleteAsync(string maSP);
    }
}
