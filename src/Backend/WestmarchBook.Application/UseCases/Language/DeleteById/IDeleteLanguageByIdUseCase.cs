namespace WestmarchBook.Application.UseCases.Language.DeleteById;

public interface IDeleteLanguageByIdUseCase
{
    Task Execute(int id);
}
