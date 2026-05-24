namespace Prj_Web_BanMayTinh.Repositories
{
    public interface IUserOrderRepository
    {
        Task<IEnumerable<DonHang>> UserOrders(bool getAll = false);
        Task<DonHang?> GetOrderById(int id);
        Task TogglePaymentStatus(int orderId);
        Task ChangeOrderStatus(UpdateOrderStatusModel data);
        Task<IEnumerable<DonHang>> GetDonHangs();
        Task<IEnumerable<DonHang>> GetDonHangByUser(string userId);
    }
}