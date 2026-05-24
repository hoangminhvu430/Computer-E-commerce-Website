using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Prj_Web_BanMayTinh.Models
{
    [Table("SanPham")]
    public class SanPham
    {
        [Key]
        [Column("MaSanPham")]
        public int MaSanPham { get; set; }
        [Required]
        [MaxLength(100)]
        public string? TenSanPham { get; set; }
        [Required]
        [MaxLength(500)]
        public string? MoTa { get; set; }
        public string? HinhAnh { get; set; }
        [Required]
        public double Gia { get; set; }
        [Required]
        [ForeignKey("ThuongHieu")]
        public int MaThuongHieu { get; set; }
        public ThuongHieu ThuongHieu { get; set; }
        public HangTon HangTon { get; set; }
        public List<ChiTietGioHang> ChiTietGioHangs { get; set; }
        public List<ChiTietDonHang> ChiTietDonHangs { get; set; }
        [NotMapped]
        public string TenThuongHieu { get; set; }
        [NotMapped]
        public int SoLuong { get; set; }

    }
}
