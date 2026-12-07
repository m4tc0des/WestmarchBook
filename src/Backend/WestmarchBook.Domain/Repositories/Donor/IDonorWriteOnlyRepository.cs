namespace WestmarchBook.Domain.Repositories.Donor;

public interface IDonorWriteOnlyRepository
{
    Task Add(Entities.Donor donor);
    Task<bool> DeleteById(int donorId);
}
