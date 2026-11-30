using Bogus;
using WestmarchBook.Communication.Requests;

namespace CommonTestUtilities.Requests;

public class RequestRegisterGenreJsonBuilder
{
    public static RequestRegisterGenreJson Build()
    {
        return new Faker<RequestRegisterGenreJson>()
            .RuleFor(genre => genre.Name, faker => $"{faker.Commerce.Categories(1)[0]}-{faker.Random.AlphaNumeric(8)}");
    }
}
