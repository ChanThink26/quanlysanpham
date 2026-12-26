using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLySanPham.DataAccess.Entities
{
    // Khóa chính gồm 2 cột (MaPN, MaSP), khai báo trong AppDbContext.OnModelCreating
    public class ChiTietPhieuNhap
    {
        [Browsable(false)]
        public int MaPN { get; set; }

        [StringLength(10)]
        [DisplayName("Mã SP")]
        public string MaSP { get; set; }

        [DisplayName("Số lượng")]
        public int SoLuong { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [DisplayName("Giá nhập")]
        public decimal DonGiaNhap { get; set; }

        [ForeignKey(nameof(MaPN))]
        [Browsable(false)]
        public virtual PhieuNhap PhieuNhap { get; set; }

        [ForeignKey(nameof(MaSP))]
        [Browsable(false)]
        public virtual SanPham SanPham { get; set; }

        [NotMapped]
        [DisplayName("Tên sản phẩm")]
        public string TenSP => SanPham?.TenSP;

        [NotMapped]
        [DisplayName("Thành tiền")]
        public decimal ThanhTien => SoLuong * DonGiaNhap;
    }
}
