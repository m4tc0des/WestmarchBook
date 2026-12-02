namespace WestmarchBook.Application.UseCases.ItemType.DeleteById;

public interface IDeleteItemTypeByIdUseCase
{
    Task Execute(int id);
}
