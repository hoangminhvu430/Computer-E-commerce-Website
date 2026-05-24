using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Prj_Web_BanMayTinh.Models
{
    [Table("DangKyBaoTri")]
    public class DangKyBaoTri
    {
        [Key]
        public int MaDK { get; set; }

        // FK DonHang
        public int MaDonHang { get; set; }
        [ForeignKey("MaDonHang")]
        public DonHang DonHang { get; set; }

        // FK SanPham
        public int MaSanPham { get; set; }
        [ForeignKey("MaSanPham")]
        public SanPham SanPham { get; set; }

        // FK GoiBaoTri
        public int MaGoiBaoTri { get; set; }
        [ForeignKey("MaGoiBaoTri")]
        public GoiBaoTri GoiBaoTri { get; set; }

        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }

        // Navigation
        public ICollection<LichSuBaoTri> LichSuBaoTris { get; set; }
    }
}
