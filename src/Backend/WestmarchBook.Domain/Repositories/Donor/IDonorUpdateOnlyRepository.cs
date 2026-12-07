namespace WestmarchBook.Domain.Repositories.Donor;

public interface IDonorUpdateOnlyRepository
{
    Task<Entities.Donor?> GetById(int donorId);
    void Update(Entities.Donor donor);
}
