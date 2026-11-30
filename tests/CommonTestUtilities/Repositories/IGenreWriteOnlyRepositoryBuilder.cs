using Moq;
using WestmarchBook.Domain.Repositories.Genre;

namespace CommonTestUtilities.Repositories;

public class IGenreWriteOnlyRepositoryBuilder
{
    private readonly Mock<IGenreWriteOnlyRepository> _mock = new();

    public IGenreWriteOnlyRepositoryBuilder DeleteById(long genreId, bool deleted = true)
    {
        _mock.Setup(repo => repo.DeleteById(genreId)).ReturnsAsync(deleted);
        return this;
    }

    public void VerifyDeleteByIdCalled(int times)
    {
        _mock.Verify(repo => repo.DeleteById(It.IsAny<long>()), Times.Exactly(times));
    }

    public IGenreWriteOnlyRepository BuildInstance() => _mock.Object;

    public static IGenreWriteOnlyRepository Build() => new Mock<IGenreWriteOnlyRepository>().Object;
}
