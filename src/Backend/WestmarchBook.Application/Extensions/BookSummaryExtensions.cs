using WestmarchBook.Communication.Responses;
using WestmarchBook.Domain.Dtos;
using WestmarchBook.Domain.Services.StorageService;

namespace WestmarchBook.Application.Extensions;

internal static class BookSummaryExtensions
{
    extension(IList<BookSummaryDto> books)
    {
        internal IList<ResponseBookSummaryJson> ToResponseJson(IStorageService storageService)
        {
            return books
                .Select(book => new ResponseBookSummaryJson
                {
                    Id = book.Id,
                    Title = book.Title,
                    ImageUrl = book.HasImage ? storageService.GetBookIllustrationUrl(bookId: book.Id) : string.Empty
                }).ToList();
        }
    }
}
