namespace Prj_Web_BanMayTinh.Models.DTOs
{
    public class OrderDetailModalDTO
    {
        public string DivId { get; set; }
        public IEnumerable<ChiTietDonHang> ChiTietDonHang { get; set; }
    }
}
