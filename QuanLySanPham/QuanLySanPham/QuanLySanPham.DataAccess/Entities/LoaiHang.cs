using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace QuanLySanPham.DataAccess.Entities
{
    public class LoaiHang
    {
        [Key]
        [DisplayName("Mã loại")]
        public int MaLoai { get; set; }

        [Required, StringLength(100)]
        [DisplayName("Tên loại")]
        public string TenLoai { get; set; }

        [StringLength(255)]
        [DisplayName("Mô tả")]
        public string MoTa { get; set; }

        [Browsable(false)]   // ẩn cột này khi gán vào DataGridView
        public virtual ICollection<SanPham> SanPhams { get; set; } = new List<SanPham>();
    }
}
