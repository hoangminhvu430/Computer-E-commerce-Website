using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Prj_Web_BanMayTinh.Models
{
    [Table("ChiTietGioHang")]
    public class ChiTietGioHang
    {
        [Key]
        public int MaChiTietGioHang { get; set; }
        [Required]
        public int Soluong { get; set; }
        [Required]
        [ForeignKey("GioHang")]
        public int MaGioHang { get; set; }
        public GioHang GioHang { get; set; }
        [Required]
        [ForeignKey("SanPham")]
        public int MaSanPham { get; set; }
        public SanPham SanPham { get; set; }
        [Required]
        public double DonGia { get; set; }
    }
}
