using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Prj_Web_BanMayTinh.Models.DTOs
{
    public class SanPhamDTO
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string? TenSanPham { get; set; }

        [Required]
        [MaxLength(500)]
        public string? Mota { get; set; }
        [Required]
        public double Price { get; set; }
        public string? Image { get; set; }
        [Required]
        public int ThuongHieuId { get; set; }
        public IFormFile? ImageFile { get; set; }
        public IEnumerable<SelectListItem>? ThuongHieuList { get; set; }
    }
}
