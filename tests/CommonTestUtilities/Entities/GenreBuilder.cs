using Bogus;
using WestmarchBook.Domain.Entities;

namespace CommonTestUtilities.Entities;

public class GenreBuilder
{
    public static Genre Build()
    {
        return new Faker<Genre>()
            .RuleFor(genre => genre.Name, faker => $"{faker.Commerce.Categories(1)[0]}-{faker.Random.AlphaNumeric(8)}");
    }
}
