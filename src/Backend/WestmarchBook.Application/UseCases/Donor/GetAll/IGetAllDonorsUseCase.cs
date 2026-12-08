using WestmarchBook.Communication.Responses;

namespace WestmarchBook.Application.UseCases.Donor.GetAll;

public interface IGetAllDonorsUseCase
{
    Task<IList<ResponseDonorJson>> Execute();
}
