using WeldingService.Models;
using WeldingService.Data;

namespace WeldingService.Repositories;

public class CustomerRepository(AppDbContext db) : ICustomerRepository
{
    public bool Exists(int id) => db.Customers.Any(c => c.Id == id);
    public void Add(Customer customer) => db.Customers.Add(customer);
}