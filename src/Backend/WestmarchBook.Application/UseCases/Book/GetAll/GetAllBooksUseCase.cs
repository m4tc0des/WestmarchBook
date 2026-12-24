using Mapster;
using WestmarchBook.Communication.Responses;
using WestmarchBook.Domain.Repositories.Book;
using WestmarchBook.Domain.Services.StorageService;

namespace WestmarchBook.Application.UseCases.Book.GetAll;

public class GetAllBooksUseCase : IGetAllBooksUseCase
{
    private readonly IBookReadOnlyRepository _bookReadRepository;
    private readonly IStorageService _storageService;

    public GetAllBooksUseCase(IBookReadOnlyRepository bookReadRepository, IStorageService storageService)
    {
        _bookReadRepository = bookReadRepository;
        _storageService = storageService;
    }

    public async Task<IList<ResponseBookJson>> Execute()
    {
        var books = await _bookReadRepository.GetAllActive();

        return books.Select(book =>
        {
            var response = book.Adapt<ResponseBookJson>();
            response.ImageUrl = book.HasImage ? _storageService.GetBookIllustrationUrl(book.Id) : string.Empty;
            return response;
        }).ToList();
    }

    public async Task<int> GetNextBookId()
    {
        var lastId = await _bookReadRepository.GetLastBookId();

        return lastId + 1;
    }
}
