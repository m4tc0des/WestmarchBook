using WestmarchBook.Communication.Responses;

namespace WestmarchBook.Application.UseCases.Readers.GetAddress;

public interface IGetAddressByZipCodeUseCase
{
    Task<ResponseAddressJson> Execute(string zipCode);
}
