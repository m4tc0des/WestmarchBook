using WestmarchBook.Domain.Repositories.Book;
using WestmarchBook.Domain.Repositories.Rent;
using WestmarchBook.Domain.Services.StorageService;
using WestmarchBook.Exception;
using WestmarchBook.Exception.ExceptionsBase;

namespace WestmarchBook.Application.UseCases.Book.DeleteById;

public class DeleteBookByIdUseCase : IDeleteBookByIdUseCase
{
    private readonly IBookDeleteOnlyRepository _bookDeleteRepository;
    private readonly IRentReadOnlyRepository _rentReadOnlyRepository;
    private readonly IStorageService _storageService;

    public DeleteBookByIdUseCase(
        IBookDeleteOnlyRepository bookDeleteRepository,
        IRentReadOnlyRepository rentReadOnlyRepository,
        IStorageService storageService)
    {
        _bookDeleteRepository = bookDeleteRepository;
        _rentReadOnlyRepository = rentReadOnlyRepository;
        _storageService = storageService;
    }

    public async Task Execute(int id)
    {
        var hasRent = await _rentReadOnlyRepository.HasAnyRentByBookId(id);

        if (hasRent) throw new ErrorOnValidationException([ResourceMessagesException.ERROR_BOOK_CANNOT_BE_DELETED_HAS_RENTS]);

        var delete = await _bookDeleteRepository.DeleteById(id);

        if (delete == false) throw new NotFoundException(ResourceMessagesException.VALIDATION_BOOK_NOT_FOUND);

        await _storageService.DeleteBookIllustration(id);
    }
}
