using QuanLySanPham.DataAccess.Entities;

namespace QuanLySanPham.DataAccess
{
    public interface IPhieuNhapDAO
    {
        Task<List<PhieuNhap>> GetByNgayAsync(DateTime ngay);
        Task<List<ChiTietPhieuNhap>> GetChiTietAsync(int maPN);
        Task<int> AddAsync(PhieuNhap pn);    // có transaction, trả về số phiếu mới
        Task DeleteAsync(int maPN);          // có transaction
    }
}
