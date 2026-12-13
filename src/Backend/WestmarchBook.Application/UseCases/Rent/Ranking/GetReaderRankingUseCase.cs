using WestmarchBook.Communication.Responses;
using WestmarchBook.Domain.Repositories.Rent;
using WestmarchBook.Domain.Services.StorageService;

namespace WestmarchBook.Application.UseCases.Rent.Ranking;

public class GetReaderRankingUseCase : IGetReaderRankingUseCase
{
    private readonly IRentReadOnlyRepository _rentReadOnlyRepository;
    private readonly IStorageService _storageService;

    public GetReaderRankingUseCase(
        IRentReadOnlyRepository rentReadOnlyRepository,
        IStorageService storageService)
    {
        _rentReadOnlyRepository = rentReadOnlyRepository;
        _storageService = storageService;
    }

    public async Task<IList<ResponseReaderRankingItemJson>> Execute(int? year, int? month, bool allTime = false, int limit = 10)
    {
        var normalizedLimit = limit <= 0 ? 10 : Math.Min(limit, 50);
        int? normalizedMonth = month is >= 1 and <= 12 ? month : null;
        int? normalizedYear = year is > 0 ? year : null;

        var items = await _rentReadOnlyRepository.GetReaderRanking(normalizedYear, normalizedMonth, allTime, normalizedLimit);

        return items
            .Select((item, index) => new ResponseReaderRankingItemJson
            {
                Position = index + 1,
                ReaderId = item.ReaderId,
                FullName = item.FullName,
                ImageUrl = item.HasImage ? _storageService.GetReaderImageUrl(item.ReaderId) : string.Empty,
                RentedBooksCount = item.RentedBooksCount
            })
            .ToList();
    }
}
