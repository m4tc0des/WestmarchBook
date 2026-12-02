using WestmarchBook.Domain.Repositories.Language;
using WestmarchBook.Exception;
using WestmarchBook.Exception.ExceptionsBase;

namespace WestmarchBook.Application.UseCases.Language.DeleteById;

public class DeleteLanguageByIdUseCase : IDeleteLanguageByIdUseCase
{
    private readonly ILanguageReadOnlyRepository _languageReadRepository;
    private readonly ILanguageWriteOnlyRepository _languageWriteRepository;

    public DeleteLanguageByIdUseCase(
        ILanguageReadOnlyRepository languageReadRepository,
        ILanguageWriteOnlyRepository languageWriteRepository)
    {
        _languageReadRepository = languageReadRepository;
        _languageWriteRepository = languageWriteRepository;
    }

    public async Task Execute(int id)
    {
        var language = await _languageReadRepository.GetById(id);
        if (language is null)
        {
            throw new NotFoundException(ResourceMessagesException.VALIDATION_LANGUAGE_NOT_FOUND);
        }

        if (await _languageReadRepository.HasBooksLinked(id))
        {
            throw new ErrorOnValidationException([ResourceMessagesException.VALIDATION_LANGUAGE_HAS_LINKED_BOOKS]);
        }

        var deleted = await _languageWriteRepository.DeleteById(id);
        if (deleted == false)
        {
            throw new NotFoundException(ResourceMessagesException.VALIDATION_LANGUAGE_NOT_FOUND);
        }
    }
}
