using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Prj_Web_BanMayTinh.Models
{
    [Table("DonHang")]
    public class DonHang
    {
        [Key]
        public int MaDonHang { get; set; }
        [Required, MaxLength(50)]
        public string MaNguoiDung { get; set; }
        public DateTime NgayTaoDonHang { get; set; }
        [Required]
        [ForeignKey("TrangThaiDonHang")]
        public int MaTrangThaiDonHang { get; set; }
        public bool DaXoa { get; set; } = false;
        [Required]
        [MaxLength(30)]
        public string? Name { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(30)]
        public string? Email { get; set; }
        [Required]
        public string? MobileNumber { get; set; }
        [Required]
        [MaxLength(200)]
        public string? Address { get; set; }
        [Required]
        [MaxLength(30)]
        public string? PaymentMethod { get; set; }
        public bool IsPaid { get; set; }
        public TrangThaiDonHang TrangThaiDonHang { get; set; }
        public List<ChiTietDonHang> ChiTietDonHangs { get; set; }
        [NotMapped]
        public string PaymentStatus => IsPaid ? "Paid" : "Not Paid";
    }
}
