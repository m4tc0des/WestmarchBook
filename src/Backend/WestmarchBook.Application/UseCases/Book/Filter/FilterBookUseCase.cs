using WestmarchBook.Application.Extensions;
using WestmarchBook.Communication.Requests;
using WestmarchBook.Communication.Responses;
using WestmarchBook.Domain.Dtos;
using WestmarchBook.Domain.Repositories.Book;
using WestmarchBook.Domain.Services.StorageService;

namespace WestmarchBook.Application.UseCases.Book.Filter;

public class FilterBookUseCase : IFilterBookUseCase
{
    private readonly IBookReadOnlyRepository _bookReadRepository;
    private readonly IStorageService _storageService;

    public FilterBookUseCase(IBookReadOnlyRepository bookReadRepository, IStorageService storageService)
    {
        _bookReadRepository = bookReadRepository;
        _storageService = storageService;
    }

    public async Task<ResponseBooksJson> Execute(RequestFilterBookJson? request)
    {
        var filter = request is null ? new BookFilterDto() :
            new BookFilterDto
            {
                SearchTerm = request.SearchTerm,
                GenreId = request.GenreId,
                PublisherId = request.PublisherId,
                AuthorId = request.AuthorId
            };

        var books = await _bookReadRepository.FilterBooks(filter);

        return new ResponseBooksJson
        {
            Books = books.ToResponseJson(_storageService)
        };
    }
}
