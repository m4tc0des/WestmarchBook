namespace WestmarchBook.Application.UseCases.Author.ChangeIllustration;

public interface IChangeIllustrationUseCase
{
    Task Execute(int authorId, Stream authorIllustration);
}
