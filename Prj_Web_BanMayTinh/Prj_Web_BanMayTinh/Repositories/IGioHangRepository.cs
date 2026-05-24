namespace Prj_Web_BanMayTinh
{
    public interface IGioHangRepository
    {
        Task<int> AddItem(int sanphamId, int qty);
        Task<int> RemoveItem(int saphamId);
        Task<GioHang> GetCart(string userId);
        Task<GioHang> GetUserCart();
        Task<int> GetCartItemCount(string userId = "");
        Task<bool> DoCheckout(ThanhToanModel model);
    }
}