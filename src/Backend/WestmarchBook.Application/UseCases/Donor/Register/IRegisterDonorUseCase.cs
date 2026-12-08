using WestmarchBook.Communication.Requests;
using WestmarchBook.Communication.Responses;

namespace WestmarchBook.Application.UseCases.Donor.Register;

public interface IRegisterDonorUseCase
{
    Task<ResponseRegisterDonorJson> Execute(RequestRegisterDonorJson request);
}
