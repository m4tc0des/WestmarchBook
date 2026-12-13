using Moq;
using WestmarchBook.Domain.Dtos;
using WestmarchBook.Domain.Entities;
using WestmarchBook.Domain.Repositories.Rent;

namespace CommonTestUtilities.Repositories;

public class IRentReadOnlyRepositoryBuilder
{
    private readonly Mock<IRentReadOnlyRepository> _mock = new();

    public IRentReadOnlyRepositoryBuilder HasAnyRentByBookId(int bookId, bool hasRent = true)
    {
        _mock.Setup(repo => repo.HasAnyRentByBookId(bookId)).ReturnsAsync(hasRent);
        return this;
    }

    public IRentReadOnlyRepositoryBuilder HasAnyRentForReader(int readerId, bool hasRent = true)
    {
        _mock.Setup(repo => repo.HasAnyRentForReader(readerId)).ReturnsAsync(hasRent);
        return this;
    }

    public IRentReadOnlyRepositoryBuilder GetById(Rent? rent)
    {
        if (rent is not null)
        {
            _mock.Setup(repo => repo.GetById(rent.Id)).ReturnsAsync(rent);
        }

        return this;
    }

    public IRentReadOnlyRepositoryBuilder GetAll(IList<Rent> rents)
    {
        _mock.Setup(repo => repo.GetAll()).ReturnsAsync(rents);
        return this;
    }

    public IRentReadOnlyRepositoryBuilder FilterForReport(IList<Rent> rents)
    {
        _mock.Setup(repo => repo.FilterForReport(It.IsAny<RentReportFilterDto>())).ReturnsAsync(rents);
        return this;
    }

    public IRentReadOnlyRepositoryBuilder CountActiveItemsForReader(int readerId, int activeItemsCount)
    {
        _mock.Setup(repo => repo.CountActiveItemsForReader(readerId, It.IsAny<int>())).ReturnsAsync(activeItemsCount);
        return this;
    }

    public IRentReadOnlyRepositoryBuilder GetReaderRanking(IList<ReaderRankingItemDto> ranking)
    {
        _mock.Setup(repo => repo.GetReaderRanking(
                It.IsAny<int?>(),
                It.IsAny<int?>(),
                It.IsAny<bool>(),
                It.IsAny<int>()))
            .ReturnsAsync(ranking);
        return this;
    }

    public IRentReadOnlyRepository Build() => _mock.Object;
}
