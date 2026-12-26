using Microsoft.EntityFrameworkCore;
using QuanLySanPham.DataAccess.Entities;

namespace QuanLySanPham.DataAccess.Implementations
{
    public class TaiKhoanDAO : ITaiKhoanDAO
    {
        private readonly IDbContextFactory<AppDbContext> _factory;
        public TaiKhoanDAO(IDbContextFactory<AppDbContext> factory) { _factory = factory; }

        public async Task<TaiKhoan> GetByTenDNAsync(string tenDN)
        {
            await using var db = await _factory.CreateDbContextAsync();
            return await db.TaiKhoans.AsNoTracking().FirstOrDefaultAsync(tk => tk.TenDN == tenDN);
        }
    }
}
