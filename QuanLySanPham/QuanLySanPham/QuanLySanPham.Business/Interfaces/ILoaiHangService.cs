using QuanLySanPham.DataAccess.Entities;

namespace QuanLySanPham.Business
{
    // Các hàm Add/Update/Delete ném ArgumentException/InvalidOperationException kèm thông báo khi dữ liệu không hợp lệ
    public interface ILoaiHangService
    {
        Task<List<LoaiHang>> GetAllAsync();
        Task<List<LoaiHang>> SearchAsync(string tuKhoa);
        Task AddAsync(LoaiHang lh);
        Task UpdateAsync(LoaiHang lh);
        Task DeleteAsync(int maLoai);
    }
}
