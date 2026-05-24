using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Prj_Web_BanMayTinh.Models
{
    [Table("ChiTietSanPham")]
    public class ChiTietSanPham
    {
        [Key] public int Id { get; set; }
        [Required][ForeignKey("SanPham")] public int MaSanPham { get; set; }
        public SanPham SanPham { get; set; }
        [Required, MaxLength(100)] public string? CPU { get; set; }
        [Required, MaxLength(50)] public string? RAM { get; set; }
        [Required, MaxLength(100)] public string? OCung { get; set; }
        [MaxLength(100)] public string? CardDoHoa { get; set; }
        [MaxLength(100)] public string? ManHinh { get; set; }
        [MaxLength(100)] public string? HeDieuHanh { get; set; }
        [MaxLength(100)] public string? CongKetNoi { get; set; }
        [MaxLength(100)] public string? Pin { get; set; }
        [MaxLength(500)] public string? MoTaThem { get; set; }
    }
}
