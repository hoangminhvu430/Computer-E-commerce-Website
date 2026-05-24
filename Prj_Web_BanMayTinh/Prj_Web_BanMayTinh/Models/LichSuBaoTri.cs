using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Prj_Web_BanMayTinh.Models
{
    [Table("LichSuBaoTri")]
    public class LichSuBaoTri
    {
        [Key]
        public int MaLichSu { get; set; }

        // FK DangKyBaoTri
        public int MaDK { get; set; }
        [ForeignKey("MaDK")]
        public DangKyBaoTri DangKyBaoTri { get; set; }

        public DateTime NgayBaoTri { get; set; }
        public string NoiDung { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ChiPhi { get; set; }

    }
}
