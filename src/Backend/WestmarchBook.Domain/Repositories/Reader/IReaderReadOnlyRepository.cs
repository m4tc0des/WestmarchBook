using WestmarchBook.Domain.Dtos;

namespace WestmarchBook.Domain.Repositories.Reader;

public interface IReaderReadOnlyRepository
{
    Task<Entities.Reader?> GetById(int readerId);
    Task<Entities.Reader?> GetByIdAnyStatus(int readerId);
    Task<bool> ExisteActiveReaderWithEmail(string email, int readId);
    Task<bool> ExisteActiveReaderWithDocumentNumber(string documentNumber, int readerId = 0);
    Task<bool> ExisteActiveReaderWithRgNumber(string rgNumber, int readerId = 0);
    Task<bool> ExisteActiveReaderWithNameAndPhone(string fullName, string phone, int readerId = 0);
    Task<IList<Entities.Reader>> GetAllActive();
    Task<IList<Entities.Reader>> GetAll();
    Task<IList<Entities.Reader>> FilterForReport(ReaderReportFilterDto filter);
    Task<int> GetLastReaderId();
}
