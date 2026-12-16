namespace WestmarchBook.Domain.Repositories.User;

public interface IUserWriteOnlyRepository
{
    Task Add(Entities.User user);
    Task DeactivateAccount(int userid);
    Task DeleteAccount(int userId);
}
