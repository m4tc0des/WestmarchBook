using WestmarchBook.Communication.Requests;
using WestmarchBook.Domain.Repositories;
using WestmarchBook.Domain.Repositories.Language;
using WestmarchBook.Exception;
using WestmarchBook.Exception.ExceptionsBase;

namespace WestmarchBook.Application.UseCases.Language.Update;

public class UpdateLanguageUseCase : IUpdateLanguageUseCase
{
    private readonly ILanguageUpdateOnlyRepository _languageUpdateRepository;
    private readonly ILanguageReadOnlyRepository _languageReadRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateLanguageUseCase(
        ILanguageUpdateOnlyRepository languageUpdateRepository,
        ILanguageReadOnlyRepository languageReadRepository,
        IUnitOfWork unitOfWork)
    {
        _languageUpdateRepository = languageUpdateRepository;
        _languageReadRepository = languageReadRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Execute(int id, RequestUpdateLanguageJson request)
    {
        var language = await _languageUpdateRepository.GetById(id);
        if (language is null)
        {
            throw new NotFoundException(ResourceMessagesException.VALIDATION_LANGUAGE_NOT_FOUND);
        }

        await ValidateAndThrowOnFailures(id, request);

        language.Name = request.Name.Trim();

        _languageUpdateRepository.Update(language);
        await _unitOfWork.Commit();
    }

    private async Task ValidateAndThrowOnFailures(int currentLanguageId, RequestUpdateLanguageJson request)
    {
        var result = new UpdateLanguageValidator().Validate(request);
        if (result.IsValid == false)
        {
            throw new ErrorOnValidationException(result.Errors.Select(e => e.ErrorMessage).ToList());
        }

        var exists = await _languageReadRepository.ExistActiveLanguageWithName(request.Name.Trim(), currentLanguageId);
        if (exists)
        {
            throw new ErrorOnValidationException([ResourceMessagesException.VALIDATION_LANGUAGE_NAME_ALREADY_EXISTS]);
        }
    }
}
