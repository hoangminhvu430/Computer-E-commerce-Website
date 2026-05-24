using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Prj_Web_BanMayTinh.Models
{
    [Table("GioHang")]
    public class GioHang
    {
        [Key]
        public int MaGioHang { get; set; }
        [Required]
        [MaxLength(50)]
        public string MaNguoiDung { get; set; }
        public bool DaXoa { get; set; } = false;
        public ICollection<ChiTietGioHang> ChiTietGioHangs { get; set; }
    }
}
