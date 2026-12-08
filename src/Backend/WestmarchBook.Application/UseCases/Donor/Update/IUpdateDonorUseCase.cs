using WestmarchBook.Communication.Requests;

namespace WestmarchBook.Application.UseCases.Donor.Update;

public interface IUpdateDonorUseCase
{
    Task Execute(int id, RequestUpdateDonorJson request);
}
