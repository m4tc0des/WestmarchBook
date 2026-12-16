namespace WestmarchBook.Domain.Repositories.User;

public interface IUserReadOnlyRepository
{
    Task<bool> ExisteActiveUserWithEmail(string email);
    Task<Entities.User?> GetById(int id);
    Task<Entities.User?> GetByIdForDeletion(int id);
    public Task<Entities.User?> GetByEmail(string email);

}
