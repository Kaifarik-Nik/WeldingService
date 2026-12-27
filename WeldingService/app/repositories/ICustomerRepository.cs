using WeldingService.Models;

namespace WeldingService.Repositories;

public interface ICustomerRepository
{
    bool Exists(int id);
    void Add(Customer customer);
}