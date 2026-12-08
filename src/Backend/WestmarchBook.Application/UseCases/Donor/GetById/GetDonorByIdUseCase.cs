using Mapster;
using WestmarchBook.Communication.Responses;
using WestmarchBook.Domain.Repositories.Donor;
using WestmarchBook.Exception;
using WestmarchBook.Exception.ExceptionsBase;

namespace WestmarchBook.Application.UseCases.Donor.GetById;

public class GetDonorByIdUseCase : IGetDonorByIdUseCase
{
    private readonly IDonorReadOnlyRepository _donorReadRepository;

    public GetDonorByIdUseCase(IDonorReadOnlyRepository donorReadRepository)
    {
        _donorReadRepository = donorReadRepository;
    }

    public async Task<ResponseDonorJson> Execute(int id)
    {
        var donor = await _donorReadRepository.GetById(id);

        if (donor is null)
        {
            throw new NotFoundException(ResourceMessagesException.VALIDATION_DONOR_NOT_FOUND);
        }

        return donor.Adapt<ResponseDonorJson>();
    }
}
