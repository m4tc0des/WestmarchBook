using Mapster;
using WestmarchBook.Communication.Responses;
using WestmarchBook.Domain.Repositories.Rent;

namespace WestmarchBook.Application.UseCases.Rent.GetAll;

public class GetAllRentsUseCase : IGetAllRentsUseCase
{
    private readonly IRentReadOnlyRepository _rentReadOnlyRepository;

    public GetAllRentsUseCase(IRentReadOnlyRepository rentReadOnlyRepository)
    {
        _rentReadOnlyRepository = rentReadOnlyRepository;
    }

    public async Task<IList<ResponseRentJson>> Execute()
    {
        var rents = await _rentReadOnlyRepository.GetAll();
        return rents.Adapt<IList<ResponseRentJson>>();
    }
}
