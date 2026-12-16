using Moq;
using WestmarchBook.Domain.Dtos;
using WestmarchBook.Domain.Entities;
using WestmarchBook.Domain.Repositories.Author;

namespace CommonTestUtilities.Repositories;

public class IAuthorReadOnlyRepositoryBuilder
{
    private readonly Mock<IAuthorReadOnlyRepository> _mock;

    public IAuthorReadOnlyRepositoryBuilder()
    {
        _mock = new Mock<IAuthorReadOnlyRepository>();
        _mock.Setup(options => options.ExistActiveAuthorsWithIds(It.IsAny<IList<int>>())).ReturnsAsync(true);
    }

    public void ExistActiveAuthorWithName(string name)
    {
        _mock.Setup(options => options.ExistActiveAuthorWithName(name)).ReturnsAsync(true);
    }

    public IAuthorReadOnlyRepositoryBuilder ExistActiveAuthorWithName(string name, int excludeAuthorId)
    {
        _mock.Setup(options => options.ExistActiveAuthorWithName(name, excludeAuthorId)).ReturnsAsync(true);
        return this;
    }

    public IAuthorReadOnlyRepositoryBuilder GetById(Author? author)
    {
        if (author is not null)
        {
            _mock.Setup(options => options.GetById(author.Id)).ReturnsAsync(author);
        }

        return this;
    }

    public IAuthorReadOnlyRepositoryBuilder HasBooksLinked(int authorId, bool hasBooksLinked = true)
    {
        _mock.Setup(options => options.HasBooksLinked(authorId)).ReturnsAsync(hasBooksLinked);
        return this;
    }

    public IAuthorReadOnlyRepositoryBuilder FilterForReport(IList<Author> authors)
    {
        _mock.Setup(options => options.FilterForReport(It.IsAny<AuthorReportFilterDto>())).ReturnsAsync(authors);
        return this;
    }

    public void AuthorsNotFound()
    {
        _mock.Setup(options => options.ExistActiveAuthorsWithIds(It.IsAny<IList<int>>())).ReturnsAsync(false);
    }

    public IAuthorReadOnlyRepository Build()
    {
        return _mock.Object;
    }
}
