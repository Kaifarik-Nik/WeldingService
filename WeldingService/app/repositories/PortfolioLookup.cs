using WeldingService.Models;
using WeldingService.Data;

namespace WeldingService.Repositories;

public class PortfolioLookup(AppDbContext db) : IPortfolioLookup
{
    public bool Exists(int id) => db.PortfolioWorks.Any(w => w.Id == id);
}