namespace Prj_Web_BanMayTinh
{
    public interface IHomeRepository
    {
        Task<IEnumerable<SanPham>> GetSanPhams(string sTerm = "", int thuongHieuId = 0);
        Task<IEnumerable<ThuongHieu>> ThuongHieus();
    }
}