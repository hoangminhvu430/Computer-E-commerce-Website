using Microsoft.AspNetCore.Authorization;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Prj_Web_BanMayTinh.ChucNangPhanQuyen;
using System.Data;

namespace Prj_Web_BanMayTinh.Repositories;

[Authorize(Roles = nameof(PhanQuyen.Admin))]
public class ReportRepository : IReportRepository
{
    private readonly ApplicationDbContext _context;

    public ReportRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TopNSoldSanPhamModel>> GetTopNSellingSanPhamsByDate(DateTime startDate, DateTime endDate)
    {
        var startDateParam = new SqlParameter("@startDate", startDate);
        var endDateParam = new SqlParameter("@endDate", endDate);

        var result = await _context.TopNSoldSanPhamModel
            .FromSqlRaw("EXEC Usp_GetTopNSellingSanPhamsByDate @startDate, @endDate", startDateParam, endDateParam)
            .ToListAsync();

        return result;
    }

}

public interface IReportRepository
{
    Task<IEnumerable<TopNSoldSanPhamModel>> GetTopNSellingSanPhamsByDate(DateTime startDate, DateTime endDate);
}

