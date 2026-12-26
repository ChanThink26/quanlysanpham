using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLySanPham.DataAccess.Entities
{
    public class SanPham
    {
        [Key, StringLength(10)]
        [DisplayName("Mã SP")]
        public string MaSP { get; set; }

        [Required, StringLength(150)]
        [DisplayName("Tên sản phẩm")]
        public string TenSP { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [DisplayName("Đơn giá")]
        public decimal DonGia { get; set; }

        [DisplayName("Tồn kho")]
        public int SoLuong { get; set; }

        [StringLength(20)]
        [DisplayName("Đơn vị")]
        public string DonVi { get; set; }

        [Browsable(false)]
        public int MaLoai { get; set; }

        [ForeignKey(nameof(MaLoai))]
        [Browsable(false)]
        public virtual LoaiHang LoaiHang { get; set; }

        // Không lưu xuống DB, chỉ để hiển thị tên loại trên lưới (cần Include LoaiHang khi truy vấn)
        [NotMapped]
        [DisplayName("Loại hàng")]
        public string TenLoai => LoaiHang?.TenLoai;
    }
}
