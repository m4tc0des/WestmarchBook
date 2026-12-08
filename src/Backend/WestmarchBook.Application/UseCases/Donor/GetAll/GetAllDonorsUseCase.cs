using Mapster;
using WestmarchBook.Communication.Responses;
using WestmarchBook.Domain.Repositories.Donor;

namespace WestmarchBook.Application.UseCases.Donor.GetAll;

public class GetAllDonorsUseCase : IGetAllDonorsUseCase
{
    private readonly IDonorReadOnlyRepository _donorReadRepository;

    public GetAllDonorsUseCase(IDonorReadOnlyRepository donorReadRepository)
    {
        _donorReadRepository = donorReadRepository;
    }

    public async Task<IList<ResponseDonorJson>> Execute()
    {
        var donors = await _donorReadRepository.GetAllActive();

        return donors.Adapt<IList<ResponseDonorJson>>();
    }
}
