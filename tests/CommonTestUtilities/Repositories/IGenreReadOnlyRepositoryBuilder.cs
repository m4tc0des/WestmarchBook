using Moq;
using WestmarchBook.Domain.Entities;
using WestmarchBook.Domain.Repositories.Genre;

namespace CommonTestUtilities.Repositories;

public class IGenreReadOnlyRepositoryBuilder
{
    private readonly Mock<IGenreReadOnlyRepository> _mock;

    public IGenreReadOnlyRepositoryBuilder()
    {
        _mock = new Mock<IGenreReadOnlyRepository>();
        _mock.Setup(options => options.ExistActiveGenresWithIds(It.IsAny<IList<long>>())).ReturnsAsync(true);
    }

    public void ExistActiveGenreWithName(string name)
    {
        _mock.Setup(options => options.ExistActiveGenreWithName(name)).ReturnsAsync(true);
    }

    public IGenreReadOnlyRepositoryBuilder ExistActiveGenreWithName(string name, long excludeGenreId)
    {
        _mock.Setup(options => options.ExistActiveGenreWithName(name, excludeGenreId)).ReturnsAsync(true);
        return this;
    }

    public IGenreReadOnlyRepositoryBuilder GetById(Genre? genre)
    {
        if (genre is not null)
        {
            _mock.Setup(options => options.GetById(genre.Id)).ReturnsAsync(genre);
        }

        return this;
    }

    public IGenreReadOnlyRepositoryBuilder HasBooksLinked(long genreId, bool hasBooksLinked = true)
    {
        _mock.Setup(options => options.HasBooksLinked(genreId)).ReturnsAsync(hasBooksLinked);
        return this;
    }

    public void GenresNotFound()
    {
        _mock.Setup(options => options.ExistActiveGenresWithIds(It.IsAny<IList<long>>())).ReturnsAsync(false);
    }

    public IGenreReadOnlyRepository Build()
    {
        return _mock.Object;
    }
}
