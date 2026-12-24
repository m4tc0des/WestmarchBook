namespace WestmarchBook.Application.UseCases.Book.ChangeIllustration;

public interface IChangeIllustrationUseCase
{
    Task Execute(int bookId, Stream bookIllustration);
}
