using Bogus;
using WestmarchBook.Communication.Requests;

namespace CommonTestUtilities.Requests;

public class RequestUpdateGenreJsonBuilder
{
    public static RequestUpdateGenreJson Build()
    {
        return new Faker<RequestUpdateGenreJson>()
            .RuleFor(genre => genre.Name, faker => $"{faker.Commerce.Categories(1)[0]}-{faker.Random.AlphaNumeric(8)}");
    }
}
