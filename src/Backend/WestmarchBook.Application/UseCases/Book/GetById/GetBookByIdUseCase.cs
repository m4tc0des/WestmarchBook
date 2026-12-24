using Mapster;
using WestmarchBook.Communication.Responses;
using WestmarchBook.Domain.Repositories.Book;
using WestmarchBook.Domain.Services.StorageService;
using WestmarchBook.Exception;
using WestmarchBook.Exception.ExceptionsBase;

namespace WestmarchBook.Application.UseCases.Book.GetById;

public class GetBookByIdUseCase : IGetBookByIdUseCase
{
    private readonly IBookReadOnlyRepository _bookReadRepository;
    private readonly IStorageService _storageService;

    public GetBookByIdUseCase(IBookReadOnlyRepository bookReadRepository, IStorageService storageService)
    {
        _bookReadRepository = bookReadRepository;
        _storageService = storageService;
    }

    public async Task<ResponseBookJson> Execute(int id)
    {
        var book = await _bookReadRepository.GetById(id);

        if (book is null) throw new NotFoundException(ResourceMessagesException.VALIDATION_BOOK_NOT_FOUND);

        var response = book.Adapt<ResponseBookJson>();
        response.ImageUrl = book.HasImage ? _storageService.GetBookIllustrationUrl(book.Id) : string.Empty;

        return response;
    }
}
