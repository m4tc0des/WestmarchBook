using Moq;
using WestmarchBook.Domain.Repositories.Author;

namespace CommonTestUtilities.Repositories;

public class IAuthorWriteOnlyRepositoryBuilder
{
    private readonly Mock<IAuthorWriteOnlyRepository> _mock = new();

    public IAuthorWriteOnlyRepositoryBuilder DeleteById(int authorId, bool deleted = true)
    {
        _mock.Setup(repo => repo.DeleteById(authorId)).ReturnsAsync(deleted);
        return this;
    }

    public void VerifyDeleteByIdCalled(int times = 1)
    {
        _mock.Verify(repo => repo.DeleteById(It.IsAny<int>()), Times.Exactly(times));
    }

    public IAuthorWriteOnlyRepository BuildInstance() => _mock.Object;

    public static IAuthorWriteOnlyRepository Build()
    {
        return new Mock<IAuthorWriteOnlyRepository>().Object;
    }
}
