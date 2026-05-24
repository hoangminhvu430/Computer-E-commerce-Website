using System.ComponentModel.DataAnnotations;

namespace Prj_Web_BanMayTinh.Models.DTOs
{
    public class ThuongHieuDTO
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string TenThuongHieu { get; set; }
    }
}
