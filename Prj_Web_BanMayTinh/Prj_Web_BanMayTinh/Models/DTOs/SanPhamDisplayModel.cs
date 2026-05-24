using X.PagedList;

namespace Prj_Web_BanMayTinh.Models.DTOs
{
    public class SanPhamDisplayModel
    {
        public IPagedList<SanPham> SanPhams { get; set; }
        public IEnumerable<ThuongHieu> ThuongHieus { get; set; }
        public string STerm { get; set; } = "";
        public int ThuongHieuId { get; set; } = 0;
    }
}
