using CommonTestUtilities.Entities;
using CommonTestUtilities.Repositories;
using Shouldly;
using System.Net;
using WestmarchBook.Application.UseCases.Donor.DeleteById;
using WestmarchBook.Application.UseCases.Donor.GetAll;
using WestmarchBook.Application.UseCases.Donor.GetById;
using WestmarchBook.Application.UseCases.Donor.Register;
using WestmarchBook.Application.UseCases.Donor.Update;
using WestmarchBook.Communication.Requests;
using WestmarchBook.Exception;
using WestmarchBook.Exception.ExceptionsBase;

namespace UseCases.Tests.Donor;

public class DonorUseCaseTests
{
    [Fact]
    public async Task RegisterDonor_ShouldSucceed_When_NameIsUnique()
    {
        var request = new RequestRegisterDonorJson { Name = "  Maria Doadora  " };
        var useCase = new RegisterDonorUseCase(
            new IDonorWriteOnlyRepositoryBuilder().Build(),
            new IDonorReadOnlyRepositoryBuilder().Build(),
            IUnitOfWorkBuilder.Build());

        var result = await useCase.Execute(request);

        result.Name.ShouldBe("Maria Doadora");
    }

    [Fact]
    public async Task RegisterDonor_ShouldThrowValidationError_When_NameAlreadyExists()
    {
        var request = new RequestRegisterDonorJson { Name = "João Doador" };
        var readRepo = new IDonorReadOnlyRepositoryBuilder().ExistActiveDonorWithName("João Doador").Build();
        var useCase = new RegisterDonorUseCase(
            new IDonorWriteOnlyRepositoryBuilder().Build(),
            readRepo,
            IUnitOfWorkBuilder.Build());

        var ex = await useCase.Execute(request).ShouldThrowAsync<ErrorOnValidationException>();

        ex.GetStatusCode().ShouldBe(HttpStatusCode.BadRequest);
        ex.GetErrorMessage().ShouldContain(ResourceMessagesException.VALIDATION_DONOR_NAME_ALREADY_EXISTS);
    }

    [Fact]
    public async Task DeleteDonor_ShouldThrowValidationError_When_DonorHasLinkedBooks()
    {
        var donor = DonorBuilder.Build();
        donor.Id = 5;
        var readRepo = new IDonorReadOnlyRepositoryBuilder()
            .GetById(donor)
            .HasBooksLinked(donor.Id, true)
            .Build();
        var useCase = new DeleteDonorByIdUseCase(readRepo, new IDonorWriteOnlyRepositoryBuilder().Build());

        var ex = await useCase.Execute(donor.Id).ShouldThrowAsync<ErrorOnValidationException>();

        ex.GetStatusCode().ShouldBe(HttpStatusCode.BadRequest);
        ex.GetErrorMessage().ShouldContain(ResourceMessagesException.VALIDATION_DONOR_HAS_LINKED_BOOKS);
    }

    [Fact]
    public async Task DeleteDonor_ShouldSucceed_When_NoBooksLinked()
    {
        var donor = DonorBuilder.Build();
        donor.Id = 6;
        var readRepo = new IDonorReadOnlyRepositoryBuilder()
            .GetById(donor)
            .HasBooksLinked(donor.Id, false)
            .Build();
        var writeRepo = new IDonorWriteOnlyRepositoryBuilder().DeleteById(donor.Id, true).Build();
        var useCase = new DeleteDonorByIdUseCase(readRepo, writeRepo);

        await useCase.Execute(donor.Id).ShouldNotThrowAsync();
    }

    [Fact]
    public async Task UpdateAndGetDonors_ShouldReturnExpectedResults()
    {
        var donor = DonorBuilder.Build();
        donor.Id = 3;
        var readRepo = new IDonorReadOnlyRepositoryBuilder()
            .GetById(donor)
            .GetAllActive([donor])
            .Build();
        var updateRepo = new IDonorUpdateOnlyRepositoryBuilder().GetById(donor).Build();

        var updateUseCase = new UpdateDonorUseCase(updateRepo, readRepo, IUnitOfWorkBuilder.Build());
        await updateUseCase.Execute(donor.Id, new RequestUpdateDonorJson { Name = "Novo Doador" });
        donor.Name.ShouldBe("Novo Doador");

        var getAllUseCase = new GetAllDonorsUseCase(readRepo);
        var all = await getAllUseCase.Execute();
        all.Count.ShouldBe(1);

        var getByIdUseCase = new GetDonorByIdUseCase(readRepo);
        var fetched = await getByIdUseCase.Execute(donor.Id);
        fetched.Id.ShouldBe(donor.Id);
    }
}
