using Mapster;
using WestmarchBook.Application.Extensions;
using WestmarchBook.Communication.Requests;
using WestmarchBook.Communication.Responses;
using WestmarchBook.Domain.Repositories;
using WestmarchBook.Domain.Repositories.Author;
using WestmarchBook.Domain.Services.Concurrency;
using WestmarchBook.Domain.Services.StorageService;
using WestmarchBook.Exception;
using WestmarchBook.Exception.ExceptionsBase;

namespace WestmarchBook.Application.UseCases.Author.Register;

public class RegisterAuthorUseCase : IRegisterAuthorUseCase
{
    private readonly IAuthorWriteOnlyRepository _authorWriteRepository;
    private readonly IAuthorReadOnlyRepository _authorReadRepository;
    private readonly IStorageService _storageService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IConcurrencyLockService _concurrencyLock;

    public RegisterAuthorUseCase(
        IAuthorWriteOnlyRepository authorWriteRepository,
        IAuthorReadOnlyRepository authorReadRepository,
        IStorageService storageService,
        IUnitOfWork unitOfWork,
        IConcurrencyLockService? concurrencyLock = null)
    {
        _authorWriteRepository = authorWriteRepository;
        _authorReadRepository = authorReadRepository;
        _storageService = storageService;
        _unitOfWork = unitOfWork;
        _concurrencyLock = concurrencyLock ?? NoOpConcurrencyLockService.Instance;
    }

    public async Task<ResponseRegisterAuthorJson> Execute(RequestRegisterAuthorJson request, Stream? authorIllustration = null)
    {
        await using var _ = await _concurrencyLock.AcquireLockAsync("wb:catalog");
        await ValidateAndThrowOnFailures(request);

        var author = request.Adapt<Domain.Entities.Author>();
        author.Name = request.Name.Trim();

        string? contentType = null;

        if (authorIllustration is not null)
        {
            contentType = authorIllustration.DetectImageContentType();

            if (contentType is null)
            {
                throw new ErrorOnValidationException([ResourceMessagesException.VALIDATION_ONLY_IMAGES_ACCEPTED]);
            }

            author.HasImage = true;
        }

        await _authorWriteRepository.Add(author);
        await _unitOfWork.Commit();

        if (authorIllustration is not null)
        {
            await _storageService.UploadAuthorIllustration(author, authorIllustration, contentType!);
        }

        return new ResponseRegisterAuthorJson
        {
            Id = author.Id,
            Name = author.Name,
            ImageUrl = author.HasImage ? _storageService.GetAuthorIllustrationUrl(author.Id) : string.Empty
        };
    }

    private async Task ValidateAndThrowOnFailures(RequestRegisterAuthorJson request)
    {
        var result = new AuthorValidator().Validate(request);
        if (result.IsValid == false)
        {
            throw new ErrorOnValidationException(result.Errors.Select(e => e.ErrorMessage).ToList());
        }

        var existsAuthor = await _authorReadRepository.ExistActiveAuthorWithName(request.Name.Trim());
        if (existsAuthor)
        {
            throw new ErrorOnValidationException(new List<string> { ResourceMessagesException.VALIDATION_AUTHOR_NAME_ALREADY_EXISTS });
        }
    }
}
