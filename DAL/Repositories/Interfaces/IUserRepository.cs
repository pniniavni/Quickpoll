namespace DAL.Repositories;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByMailAsync(string mail);
}
