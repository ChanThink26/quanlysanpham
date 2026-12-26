using QuanLySanPham.Business.DTO;
using QuanLySanPham.DataAccess.Entities;

namespace QuanLySanPham.Business
{
    public interface IThongKeService
    {
        Task<List<ThongKeLoaiDTO>> ThongKeTheoLoaiAsync();   // GroupBy + Count + Sum
        Task<List<SanPham>> SapHetHangAsync(int nguong);     // Where
        Task<List<SanPham>> TopGiaCaoAsync(int soLuong);     // OrderByDescending + Take
    }
}
