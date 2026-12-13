using Mapster;
using WestmarchBook.Communication.Responses;
using WestmarchBook.Domain.Repositories.Rent;
using WestmarchBook.Exception;
using WestmarchBook.Exception.ExceptionsBase;

namespace WestmarchBook.Application.UseCases.Rent.GetById;

public class GetRentByIdUseCase : IGetRentByIdUseCase
{
    private readonly IRentReadOnlyRepository _rentReadOnlyRepository;

    public GetRentByIdUseCase(IRentReadOnlyRepository rentReadOnlyRepository)
    {
        _rentReadOnlyRepository = rentReadOnlyRepository;
    }

    public async Task<ResponseRentJson> Execute(int rentId)
    {
        var rent = await _rentReadOnlyRepository.GetById(rentId);

        if (rent is null)
        {
            throw new NotFoundException(ResourceMessagesException.RENT_NOT_FOUND);
        }

        return rent.Adapt<ResponseRentJson>();
    }
}
