using WestmarchBook.Domain.Repositories.Donor;
using WestmarchBook.Exception;
using WestmarchBook.Exception.ExceptionsBase;

namespace WestmarchBook.Application.UseCases.Donor.DeleteById;

public class DeleteDonorByIdUseCase : IDeleteDonorByIdUseCase
{
    private readonly IDonorReadOnlyRepository _donorReadRepository;
    private readonly IDonorWriteOnlyRepository _donorWriteRepository;

    public DeleteDonorByIdUseCase(
        IDonorReadOnlyRepository donorReadRepository,
        IDonorWriteOnlyRepository donorWriteRepository)
    {
        _donorReadRepository = donorReadRepository;
        _donorWriteRepository = donorWriteRepository;
    }

    public async Task Execute(int id)
    {
        var donor = await _donorReadRepository.GetById(id);

        if (donor is null)
        {
            throw new NotFoundException(ResourceMessagesException.VALIDATION_DONOR_NOT_FOUND);
        }

        if (await _donorReadRepository.HasBooksLinked(id))
        {
            throw new ErrorOnValidationException([ResourceMessagesException.VALIDATION_DONOR_HAS_LINKED_BOOKS]);
        }

        var deleted = await _donorWriteRepository.DeleteById(id);

        if (deleted == false)
        {
            throw new NotFoundException(ResourceMessagesException.VALIDATION_DONOR_NOT_FOUND);
        }
    }
}
