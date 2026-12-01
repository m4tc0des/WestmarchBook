namespace WestmarchBook.Domain.Services.Address;

public record ViaCepResponseJson(
    string Cep,
    string Logradouro,
    string Bairro,
    string Localidade,
    string Uf,
    bool Erro
);

public interface IViaCepService
{
    Task<ViaCepResponseJson?> GetAddressByZipCodeAsync(string zipCode);
}
