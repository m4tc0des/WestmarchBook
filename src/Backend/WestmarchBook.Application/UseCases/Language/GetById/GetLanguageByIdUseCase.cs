using Mapster;
using WestmarchBook.Communication.Responses;
using WestmarchBook.Domain.Repositories.Language;
using WestmarchBook.Exception;
using WestmarchBook.Exception.ExceptionsBase;

namespace WestmarchBook.Application.UseCases.Language.GetById;

public class GetLanguageByIdUseCase : IGetLanguageByIdUseCase
{
    private readonly ILanguageReadOnlyRepository _languageReadRepository;

    public GetLanguageByIdUseCase(ILanguageReadOnlyRepository languageReadRepository)
    {
        _languageReadRepository = languageReadRepository;
    }

    public async Task<ResponseLanguageJson> Execute(int id)
    {
        var language = await _languageReadRepository.GetById(id);
        if (language is null)
        {
            throw new NotFoundException(ResourceMessagesException.VALIDATION_LANGUAGE_NOT_FOUND);
        }

        return language.Adapt<ResponseLanguageJson>();
    }
}
