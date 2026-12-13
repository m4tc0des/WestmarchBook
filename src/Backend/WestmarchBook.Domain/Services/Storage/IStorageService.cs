using WestmarchBook.Domain.Entities;

namespace WestmarchBook.Domain.Services.StorageService;

public interface IStorageService
{
    Task UploadProfilePicture(User user, Stream file, string contentType);
    Task UploadIllustration(Book book, Stream file, string contentType);
    Task UploadAuthorIllustration(Author author, Stream file, string contentType);
    Task UploadReaderImage(Reader reader, Stream file, string contentType);
    string GetProfilePictureUrl(int userId);
    string GetBookIllustrationUrl(int bookId);
    string GetAuthorIllustrationUrl(int authorId);
    string GetReaderImageUrl(int readerId);
    Task DeleteUserFiles(User user);
    Task DeleteBookIllustration(int bookId);
    Task DeleteAuthorIllustration(int authorId);
    Task DeleteReaderImage(int readerId);
}
