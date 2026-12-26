using Microsoft.EntityFrameworkCore;
using QuanLySanPham.DataAccess.Entities;

namespace QuanLySanPham.DataAccess.Implementations
{
    public class PhieuNhapDAO : IPhieuNhapDAO
    {
        private readonly IDbContextFactory<AppDbContext> _factory;
        public PhieuNhapDAO(IDbContextFactory<AppDbContext> factory) { _factory = factory; }

        public async Task<List<PhieuNhap>> GetByNgayAsync(DateTime ngay)
        {
            await using var db = await _factory.CreateDbContextAsync();
            var tuNgay = ngay.Date;
            var denNgay = tuNgay.AddDays(1);
            return await db.PhieuNhaps.AsNoTracking()
                .Include(pn => pn.ChiTiets)                 // để tính TongTien
                .Where(pn => pn.NgayNhap >= tuNgay && pn.NgayNhap < denNgay)
                .OrderByDescending(pn => pn.MaPN)
                .ToListAsync();
        }

        public async Task<List<ChiTietPhieuNhap>> GetChiTietAsync(int maPN)
        {
            await using var db = await _factory.CreateDbContextAsync();
            return await db.ChiTietPhieuNhaps.AsNoTracking()
                .Include(ct => ct.SanPham)                  // để hiện tên sản phẩm
                .Where(ct => ct.MaPN == maPN)
                .ToListAsync();
        }

        // Thao tác trên 3 bảng: PhieuNhaps, ChiTietPhieuNhaps, SanPhams (cộng tồn kho).
        // Dùng transaction: hoặc tất cả cùng thành công, hoặc không có gì thay đổi.
        public async Task<int> AddAsync(PhieuNhap pn)
        {
            await using var db = await _factory.CreateDbContextAsync();
            await using var tx = await db.Database.BeginTransactionAsync();
            try
            {
                // B1: lưu phần đầu phiếu để MySQL cấp số phiếu tự tăng
                var phieu = new PhieuNhap { NgayNhap = pn.NgayNhap, TenDN = pn.TenDN, GhiChu = pn.GhiChu };
                db.PhieuNhaps.Add(phieu);
                await db.SaveChangesAsync();

                // B2: thêm từng dòng chi tiết và cộng số lượng vào tồn kho
                foreach (var ct in pn.ChiTiets)
                {
                    var sp = await db.SanPhams.FindAsync(ct.MaSP)
                             ?? throw new InvalidOperationException($"Không tìm thấy sản phẩm {ct.MaSP}.");
                    sp.SoLuong += ct.SoLuong;

                    db.ChiTietPhieuNhaps.Add(new ChiTietPhieuNhap
                    {
                        MaPN = phieu.MaPN,
                        MaSP = ct.MaSP,
                        SoLuong = ct.SoLuong,
                        DonGiaNhap = ct.DonGiaNhap
                    });
                }
                await db.SaveChangesAsync();

                // B3: xác nhận transaction
                await tx.CommitAsync();
                return phieu.MaPN;
            }
            catch
            {
                await tx.RollbackAsync();   // lỗi ở bất kỳ bước nào: hủy toàn bộ, kể cả phần đầu phiếu đã lưu ở B1
                throw;
            }
        }

        // Xóa phiếu: trừ lại tồn kho rồi xóa phiếu (chi tiết bị xóa theo nhờ Cascade)
        public async Task DeleteAsync(int maPN)
        {
            await using var db = await _factory.CreateDbContextAsync();
            await using var tx = await db.Database.BeginTransactionAsync();
            try
            {
                var phieu = await db.PhieuNhaps.Include(pn => pn.ChiTiets)
                                .FirstOrDefaultAsync(pn => pn.MaPN == maPN)
                            ?? throw new InvalidOperationException($"Không tìm thấy phiếu số {maPN}.");

                foreach (var ct in phieu.ChiTiets)
                {
                    var sp = await db.SanPhams.FindAsync(ct.MaSP);
                    sp.SoLuong -= ct.SoLuong;
                    if (sp.SoLuong < 0)
                        throw new InvalidOperationException(
                            $"Không thể xóa phiếu: sản phẩm {sp.MaSP} chỉ còn {sp.SoLuong + ct.SoLuong}, ít hơn số đã nhập ({ct.SoLuong}).");
                }

                db.PhieuNhaps.Remove(phieu);
                await db.SaveChangesAsync();
                await tx.CommitAsync();
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }
    }
}
