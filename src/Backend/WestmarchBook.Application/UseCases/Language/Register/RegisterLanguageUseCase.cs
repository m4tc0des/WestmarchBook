using WestmarchBook.Communication.Requests;
using WestmarchBook.Communication.Responses;
using WestmarchBook.Domain.Repositories;
using WestmarchBook.Domain.Repositories.Language;
using WestmarchBook.Exception;
using WestmarchBook.Exception.ExceptionsBase;

namespace WestmarchBook.Application.UseCases.Language.Register;

public class RegisterLanguageUseCase : IRegisterLanguageUseCase
{
    private readonly ILanguageWriteOnlyRepository _languageRepository;
    private readonly ILanguageReadOnlyRepository _languageReadRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterLanguageUseCase(
        ILanguageWriteOnlyRepository languageRepository,
        ILanguageReadOnlyRepository languageReadRepository,
        IUnitOfWork unitOfWork)
    {
        _languageRepository = languageRepository;
        _languageReadRepository = languageReadRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ResponseRegisterLanguageJson> Execute(RequestRegisterLanguageJson request)
    {
        await Validate(request);

        var language = new Domain.Entities.Language
        {
            Name = request.Name.Trim()
        };

        await _languageRepository.Add(language);
        await _unitOfWork.Commit();

        return new ResponseRegisterLanguageJson
        {
            Id = language.Id,
            Name = language.Name
        };
    }

    private async Task Validate(RequestRegisterLanguageJson request)
    {
        var result = new LanguageValidator().Validate(request);
        if (result.IsValid == false)
        {
            throw new ErrorOnValidationException(result.Errors.Select(e => e.ErrorMessage).ToList());
        }

        var exists = await _languageReadRepository.ExistActiveLanguageWithName(request.Name.Trim());
        if (exists)
        {
            throw new ErrorOnValidationException([ResourceMessagesException.VALIDATION_LANGUAGE_NAME_ALREADY_EXISTS]);
        }
    }
}
