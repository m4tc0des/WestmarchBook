namespace WestmarchBook.Application.UseCases.Readers.DeleteImage;

public interface IDeleteReaderImageUseCase
{
    Task Execute(int readerId);
}
