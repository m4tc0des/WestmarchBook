namespace WestmarchBook.Domain.Repositories.Donor;

public interface IDonorReadOnlyRepository
{
    Task<bool> ExistActiveDonorWithName(string name);
    Task<bool> ExistActiveDonorWithName(string name, int excludeDonorId);
    Task<bool> ExistActiveDonorWithId(int donorId);
    Task<bool> HasBooksLinked(int donorId);
    Task<Entities.Donor?> GetById(int donorId);
    Task<IList<Entities.Donor>> GetAllActive();
}
