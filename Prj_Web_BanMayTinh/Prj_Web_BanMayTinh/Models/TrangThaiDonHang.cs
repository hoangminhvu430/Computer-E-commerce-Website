using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Prj_Web_BanMayTinh.Models
{
    [Table("TrangThaiDonHang")]
    public class TrangThaiDonHang
    {
        [Key]
        public int MaTrangThaiDonHang { get; set; }
        [Required]
        [MaxLength(50)]
        public string? TenTrangThaiDonHang { get; set; }
    }
}
