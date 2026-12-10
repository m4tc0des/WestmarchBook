using WestmarchBook.Domain.Dtos;

namespace WestmarchBook.Domain.Repositories.Rent;

public interface IRentReadOnlyRepository
{
    Task<IList<Entities.Rent>> GetAll();
    Task<IList<Entities.Rent>> FilterForReport(RentReportFilterDto filter);
    Task<Entities.Rent?> GetById(int rentId);
    Task<bool> HasActiveRentsForReader(int readerId, int excludeRentId = 0);
    Task<bool> HasOverdueActiveRentsForReader(int readerId, DateTime referenceDate, int excludeRentId = 0);
    Task<bool> HasAnyRentForReader(int readerId);
    Task<bool> HasAnyRentByBookId(int bookId);
    Task<int> CountActiveItemsForReader(int readerId, int excludeRentId = 0);
    Task<IList<ReaderRankingItemDto>> GetReaderRanking(int? year, int? month, bool allTime, int limit = 10);
}
