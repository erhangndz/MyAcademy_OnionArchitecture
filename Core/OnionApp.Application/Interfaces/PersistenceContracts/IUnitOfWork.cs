namespace OnionApp.Application.Interfaces.PersistenceContracts
{
    public interface IUnitOfWork
    {
        Task<bool> SaveChangesAsync();


    }
}
