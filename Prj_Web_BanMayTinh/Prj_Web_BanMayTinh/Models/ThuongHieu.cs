using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Prj_Web_BanMayTinh.Models
{
    [Table("ThuongHieu")]
    public class ThuongHieu
    {
        [Key]
        public int MaThuongHieu { get; set; }

        [Required, StringLength(100)]
        public string TenThuongHieu { get; set; }
        public List<SanPham> SanPhams { get; set; }
    }
}
