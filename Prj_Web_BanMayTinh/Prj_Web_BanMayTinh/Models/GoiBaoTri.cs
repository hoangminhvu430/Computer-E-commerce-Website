using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Prj_Web_BanMayTinh.Models
{
    [Table("GoiBaoTri")]
    public class GoiBaoTri
    {
        [Key]
        public int MaGoiBaoTri { get; set; }

        [Required]
        public string TenGoi { get; set; }

        public int ThoiHanThang { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Gia { get; set; }

        public string MoTa { get; set; }

        // Navigation
        public ICollection<DangKyBaoTri> DangKyBaoTris { get; set; } = new List<DangKyBaoTri>();

    }
}
