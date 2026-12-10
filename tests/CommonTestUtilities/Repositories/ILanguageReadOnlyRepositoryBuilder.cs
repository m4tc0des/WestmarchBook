using Moq;
using WestmarchBook.Domain.Entities;
using WestmarchBook.Domain.Repositories.Language;

namespace CommonTestUtilities.Repositories;

public class ILanguageReadOnlyRepositoryBuilder
{
    private readonly Mock<ILanguageReadOnlyRepository> _mock;

    public ILanguageReadOnlyRepositoryBuilder()
    {
        _mock = new Mock<ILanguageReadOnlyRepository>();
        _mock.Setup(repo => repo.ExistActiveLanguageWithId(It.IsAny<int>())).ReturnsAsync(true);
    }

    public ILanguageReadOnlyRepositoryBuilder LanguageNotFound(int languageId)
    {
        _mock.Setup(repo => repo.ExistActiveLanguageWithId(languageId)).ReturnsAsync(false);
        return this;
    }

    public ILanguageReadOnlyRepositoryBuilder GetById(Language? language)
    {
        if (language is not null)
        {
            _mock.Setup(repo => repo.GetById(language.Id)).ReturnsAsync(language);
        }

        return this;
    }

    public ILanguageReadOnlyRepository Build() => _mock.Object;
}
