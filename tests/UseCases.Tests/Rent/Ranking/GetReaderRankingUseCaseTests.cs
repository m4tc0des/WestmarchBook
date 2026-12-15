using CommonTestUtilities.Repositories;
using CommonTestUtilities.Services;
using Shouldly;
using WestmarchBook.Application.UseCases.Rent.Ranking;
using WestmarchBook.Domain.Dtos;

namespace UseCases.Tests.Rent.Ranking;

public class GetReaderRankingUseCaseTests
{
    [Fact]
    public async Task Execute_ShouldAssignPositionsAndResolveImageUrls()
    {
        var repoItems = new List<ReaderRankingItemDto>
        {
            new(10, "Mariana Silva", true, 42),
            new(20, "Gabriel Santos", false, 37)
        };
        var useCase = new GetReaderRankingUseCase(
            new IRentReadOnlyRepositoryBuilder().GetReaderRanking(repoItems).Build(),
            IStorageServiceBuilder.Build());

        var result = await useCase.Execute(2026, 6, allTime: false, limit: 10);

        result.Count.ShouldBe(2);
        result[0].Position.ShouldBe(1);
        result[0].FullName.ShouldBe("Mariana Silva");
        result[0].RentedBooksCount.ShouldBe(42);
        result[0].ImageUrl.ShouldContain("reader-10");
        result[1].Position.ShouldBe(2);
        result[1].ImageUrl.ShouldBeEmpty();
    }
}
