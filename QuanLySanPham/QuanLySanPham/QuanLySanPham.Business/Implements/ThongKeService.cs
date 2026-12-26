using QuanLySanPham.Business.DTO;
using QuanLySanPham.DataAccess;
using QuanLySanPham.DataAccess.Entities;

namespace QuanLySanPham.Business.Implements
{
    public class ThongKeService : IThongKeService
    {
        private readonly ISanPhamDAO _spDao;
        public ThongKeService(ISanPhamDAO spDao) { _spDao = spDao; }

        public async Task<List<ThongKeLoaiDTO>> ThongKeTheoLoaiAsync()
        {
            var ds = await _spDao.GetAllAsync();
            return ds.GroupBy(sp => sp.TenLoai)
                     .Select(g => new ThongKeLoaiDTO
                     {
                         TenLoai = g.Key,
                         SoSanPham = g.Count(),
                         TongSoLuong = g.Sum(sp => sp.SoLuong),
                         TongGiaTri = g.Sum(sp => sp.DonGia * sp.SoLuong)
                     })
                     .OrderByDescending(x => x.TongGiaTri)
                     .ToList();
        }

        public async Task<List<SanPham>> SapHetHangAsync(int nguong)
        {
            var ds = await _spDao.GetAllAsync();
            return ds.Where(sp => sp.SoLuong < nguong).OrderBy(sp => sp.SoLuong).ToList();
        }

        public async Task<List<SanPham>> TopGiaCaoAsync(int soLuong)
        {
            var ds = await _spDao.GetAllAsync();
            return ds.OrderByDescending(sp => sp.DonGia).Take(soLuong).ToList();
        }
    }
}
