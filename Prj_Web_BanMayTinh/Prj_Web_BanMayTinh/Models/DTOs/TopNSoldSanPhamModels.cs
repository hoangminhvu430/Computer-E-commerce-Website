namespace Prj_Web_BanMayTinh.Models.DTOs;
public record TopNSoldSanPhamModel(string TenSanPham, string MoTa, int TotalUnitSold);
public record TopNSoldSanPhamsVm(DateTime StartDate, DateTime EndDate, IEnumerable<TopNSoldSanPhamModel> TopNSoldSanPhams);


