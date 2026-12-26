using QuanLySanPham.DataAccess.Entities;

namespace QuanLySanPham.DataAccess
{
    public interface ILoaiHangDAO
    {
        Task<List<LoaiHang>> GetAllAsync();
        Task<List<LoaiHang>> SearchAsync(string tuKhoa);
        Task AddAsync(LoaiHang lh);
        Task UpdateAsync(LoaiHang lh);
        Task DeleteAsync(int maLoai);
        Task<bool> CoSanPhamAsync(int maLoai);
    }
}
