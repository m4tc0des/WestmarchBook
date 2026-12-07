using Moq;
using WestmarchBook.Domain.Entities;
using WestmarchBook.Domain.Repositories.Donor;

namespace CommonTestUtilities.Repositories;

public class IDonorReadOnlyRepositoryBuilder
{
    private readonly Mock<IDonorReadOnlyRepository> _mock = new();

    public IDonorReadOnlyRepositoryBuilder()
    {
        _mock.Setup(repo => repo.ExistActiveDonorWithId(It.IsAny<int>())).ReturnsAsync(true);
    }

    public IDonorReadOnlyRepositoryBuilder ExistActiveDonorWithName(string name, bool exists = true)
    {
        _mock.Setup(repo => repo.ExistActiveDonorWithName(name)).ReturnsAsync(exists);
        return this;
    }

    public IDonorReadOnlyRepositoryBuilder ExistActiveDonorWithName(string name, int excludeDonorId, bool exists = true)
    {
        _mock.Setup(repo => repo.ExistActiveDonorWithName(name, excludeDonorId)).ReturnsAsync(exists);
        return this;
    }

    public IDonorReadOnlyRepositoryBuilder DonorNotFound(int donorId)
    {
        _mock.Setup(repo => repo.ExistActiveDonorWithId(donorId)).ReturnsAsync(false);
        return this;
    }

    public IDonorReadOnlyRepositoryBuilder HasBooksLinked(int donorId, bool hasBooks = true)
    {
        _mock.Setup(repo => repo.HasBooksLinked(donorId)).ReturnsAsync(hasBooks);
        return this;
    }

    public IDonorReadOnlyRepositoryBuilder GetById(Donor? donor)
    {
        if (donor is not null)
        {
            _mock.Setup(repo => repo.GetById(donor.Id)).ReturnsAsync(donor);
        }

        return this;
    }

    public IDonorReadOnlyRepositoryBuilder GetAllActive(IList<Donor> donors)
    {
        _mock.Setup(repo => repo.GetAllActive()).ReturnsAsync(donors);
        return this;
    }

    public IDonorReadOnlyRepository Build() => _mock.Object;
}
