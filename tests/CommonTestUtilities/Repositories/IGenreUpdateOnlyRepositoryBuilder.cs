using Moq;
using WestmarchBook.Domain.Entities;
using WestmarchBook.Domain.Repositories.Genre;

namespace CommonTestUtilities.Repositories;

public class IGenreUpdateOnlyRepositoryBuilder
{
    private readonly Mock<IGenreUpdateOnlyRepository> _mock = new();

    public IGenreUpdateOnlyRepositoryBuilder GetById(Genre? genre)
    {
        if (genre is not null)
        {
            _mock.Setup(repo => repo.GetById(genre.Id)).ReturnsAsync(genre);
        }

        return this;
    }

    public IGenreUpdateOnlyRepository Build() => _mock.Object;
}
