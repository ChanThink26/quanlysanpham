using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLySanPham.DataAccess.Entities
{
    // Phiếu nhập hàng: 1 phiếu có nhiều dòng chi tiết, mỗi dòng nhập thêm hàng cho 1 sản phẩm
    public class PhieuNhap
    {
        [Key]
        [DisplayName("Số phiếu")]
        public int MaPN { get; set; }

        [DisplayName("Ngày nhập")]
        public DateTime NgayNhap { get; set; }

        [Required, StringLength(50)]
        [DisplayName("Người lập")]
        public string TenDN { get; set; }

        [StringLength(255)]
        [DisplayName("Ghi chú")]
        public string GhiChu { get; set; }

        [ForeignKey(nameof(TenDN))]
        [Browsable(false)]
        public virtual TaiKhoan TaiKhoan { get; set; }

        [Browsable(false)]
        public virtual ICollection<ChiTietPhieuNhap> ChiTiets { get; set; } = new List<ChiTietPhieuNhap>();

        [NotMapped]
        [DisplayName("Tổng tiền")]
        public decimal TongTien => ChiTiets.Sum(ct => ct.ThanhTien);
    }
}
