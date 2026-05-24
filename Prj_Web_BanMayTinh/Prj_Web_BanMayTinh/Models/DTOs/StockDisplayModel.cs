namespace Prj_Web_BanMayTinh.Models.DTOs
{
    public class StockDisplayModel
    {
        public int Id { get; set; }
        public int SanPhamId { get; set; }
        public int Quantity { get; set; }
        public string? TenSanPham { get; set; }
    }
}
