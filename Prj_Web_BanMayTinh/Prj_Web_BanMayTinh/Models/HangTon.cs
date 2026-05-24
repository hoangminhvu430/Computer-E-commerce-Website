using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Prj_Web_BanMayTinh.Models
{
    [Table("HangTon")]
    public class HangTon
    {
        [Key]
        public int HangTonId { get; set; }
        [ForeignKey("SanPham")]
        public int SanPhamId { get; set; }
        public int SoLuong {  get; set; }
        public SanPham? SanPham { get; set; }
    }
}
