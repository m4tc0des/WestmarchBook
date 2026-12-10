using Bogus;
using WestmarchBook.Domain.Entities;

namespace CommonTestUtilities.Entities;

public class LanguageBuilder
{
    public static Language Build()
    {
        return new Faker<Language>()
            .RuleFor(x => x.Id, _ => 1)
            .RuleFor(x => x.Name, faker => $"Idioma-{faker.Random.AlphaNumeric(6)}");
    }
}
