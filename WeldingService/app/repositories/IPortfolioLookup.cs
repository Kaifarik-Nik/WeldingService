using WeldingService.Models;

namespace WeldingService.Repositories;

public interface IPortfolioLookup
{
    bool Exists(int id);
}