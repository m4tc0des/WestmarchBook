namespace WestmarchBook.Application.UseCases.Readers.ChangeImage;

public interface IChangeReaderImageUseCase
{
    Task Execute(int readerId, Stream readerImage);
}
