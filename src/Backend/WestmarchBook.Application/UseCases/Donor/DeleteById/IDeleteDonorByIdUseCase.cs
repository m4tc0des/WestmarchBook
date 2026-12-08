namespace WestmarchBook.Application.UseCases.Donor.DeleteById;

public interface IDeleteDonorByIdUseCase
{
    Task Execute(int id);
}
