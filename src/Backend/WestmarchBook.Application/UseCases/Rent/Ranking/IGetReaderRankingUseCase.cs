using WestmarchBook.Communication.Responses;

namespace WestmarchBook.Application.UseCases.Rent.Ranking;

public interface IGetReaderRankingUseCase
{
    Task<IList<ResponseReaderRankingItemJson>> Execute(int? year, int? month, bool allTime = false, int limit = 10);
}
