using WestmarchBook.Communication.Responses;

namespace WestmarchBook.Application.UseCases.Donor.GetById;

public interface IGetDonorByIdUseCase
{
    Task<ResponseDonorJson> Execute(int id);
}
