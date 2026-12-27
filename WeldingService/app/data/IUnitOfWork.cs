namespace WeldingService.Data;

public interface IUnitOfWork
{
    int SaveChanges();
}