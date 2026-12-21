namespace WestmarchBook.Domain.Repositories.Rent;

public interface IRentUpdateOnlyRepository
{
    Task<Entities.Rent?> GetById(int rentId);
    void Update(Entities.Rent rent);
    Task<bool> DeleteById(int rentId);
}
