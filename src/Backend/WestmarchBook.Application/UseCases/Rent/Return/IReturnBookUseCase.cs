namespace WestmarchBook.Application.UseCases.Rent.Return;

public interface IReturnBookUseCase
{
    Task Execute(int rentId, DateTime? actualReturnDate = null);
    Task ExecuteItem(int rentId, int rentItemId, DateTime? actualReturnDate = null);
}
