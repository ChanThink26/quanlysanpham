using QuanLySanPham.DataAccess.Entities;

namespace QuanLySanPham.Business
{
    public interface IPhieuNhapService
    {
        Task<List<PhieuNhap>> GetByNgayAsync(DateTime ngay);
        Task<List<ChiTietPhieuNhap>> GetChiTietAsync(int maPN);
        Task<int> LapPhieuAsync(PhieuNhap pn);
        Task XoaPhieuAsync(int maPN);
    }
}
