using Moq;
using WestmarchBook.Domain.Repositories.Reader;

namespace CommonTestUtilities.Repositories;

public class IReaderWriteOnlyRepositoryBuilder
{
    private readonly Mock<IReaderWriteOnlyRepository> _mock = new();

    public IReaderWriteOnlyRepositoryBuilder DeleteById(int readerId, bool deleted = true)
    {
        _mock.Setup(repo => repo.DeleteById(readerId)).ReturnsAsync(deleted);
        return this;
    }

    public void VerifyDeleteByIdCalled(int times = 1)
    {
        _mock.Verify(repo => repo.DeleteById(It.IsAny<int>()), Times.Exactly(times));
    }

    public IReaderWriteOnlyRepository BuildInstance() => _mock.Object;

    public static IReaderWriteOnlyRepository Build()
    {
        return new Mock<IReaderWriteOnlyRepository>().Object;
    }
}
