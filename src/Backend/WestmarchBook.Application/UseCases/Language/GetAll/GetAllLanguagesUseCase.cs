using Mapster;
using WestmarchBook.Communication.Responses;
using WestmarchBook.Domain.Repositories.Language;

namespace WestmarchBook.Application.UseCases.Language.GetAll;

public class GetAllLanguagesUseCase : IGetAllLanguagesUseCase
{
    private readonly ILanguageReadOnlyRepository _languageReadRepository;

    public GetAllLanguagesUseCase(ILanguageReadOnlyRepository languageReadRepository)
    {
        _languageReadRepository = languageReadRepository;
    }

    public async Task<IList<ResponseLanguageJson>> Execute()
    {
        var languages = await _languageReadRepository.GetAllActive();
        return languages.Adapt<IList<ResponseLanguageJson>>();
    }
}
