using WestmarchBook.Communication.Responses;
using WestmarchBook.Domain.Services.Address;
using WestmarchBook.Exception;
using WestmarchBook.Exception.ExceptionsBase;

namespace WestmarchBook.Application.UseCases.Readers.GetAddress;

public class GetAddressByZipCodeUseCase : IGetAddressByZipCodeUseCase
{
    private readonly IViaCepService _viaCepService;

    public GetAddressByZipCodeUseCase(IViaCepService viaCepService)
    {
        _viaCepService = viaCepService;
    }

    public async Task<ResponseAddressJson> Execute(string zipCode)
    {
        var result = await _viaCepService.GetAddressByZipCodeAsync(zipCode);

        if (result is null)
        {
            throw new NotFoundException(ResourceMessagesException.ADDRESS_ZIPCODE_NOT_FOUND);
        }

        return new ResponseAddressJson
        {
            Street = result.Logradouro,
            Neighborhood = result.Bairro,
            City = result.Localidade,
            StateUf = result.Uf,
            ZipCode = result.Cep
        };
    }
}
