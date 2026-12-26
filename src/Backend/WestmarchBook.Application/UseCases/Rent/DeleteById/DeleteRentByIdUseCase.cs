using WestmarchBook.Domain.Enums;
using WestmarchBook.Domain.Repositories;
using WestmarchBook.Domain.Repositories.BookCopy;
using WestmarchBook.Domain.Repositories.Reader;
using WestmarchBook.Domain.Repositories.Rent;
using WestmarchBook.Exception;
using WestmarchBook.Exception.ExceptionsBase;

namespace WestmarchBook.Application.UseCases.Rent.DeleteById;

public class DeleteRentByIdUseCase : IDeleteRentByIdUseCase
{
    private readonly IRentUpdateOnlyRepository _rentUpdateRepository;
    private readonly IRentReadOnlyRepository _rentReadRepository;
    private readonly IBookCopyUpdateOnlyRepository _bookCopyUpdateRepository;
    private readonly IReaderReadOnlyRepository _readerReadRepository;
    private readonly IReaderUpdateOnlyRepository _readerUpdateRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteRentByIdUseCase(
        IRentUpdateOnlyRepository rentUpdateRepository,
        IRentReadOnlyRepository rentReadRepository,
        IBookCopyUpdateOnlyRepository bookCopyUpdateRepository,
        IReaderReadOnlyRepository readerReadRepository,
        IReaderUpdateOnlyRepository readerUpdateRepository,
        IUnitOfWork unitOfWork)
    {
        _rentUpdateRepository = rentUpdateRepository;
        _rentReadRepository = rentReadRepository;
        _bookCopyUpdateRepository = bookCopyUpdateRepository;
        _readerReadRepository = readerReadRepository;
        _readerUpdateRepository = readerUpdateRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Execute(int id)
    {
        var rent = await _rentUpdateRepository.GetById(id)
            ?? throw new NotFoundException(ResourceMessagesException.RENT_NOT_FOUND);

        if (rent.Items.Any(item => item.RentStatus == RentStatus.Finished))
        {
            throw new ErrorOnValidationException([ResourceMessagesException.ERROR_RENT_CANNOT_BE_DELETED_RETURNED]);
        }

        foreach (var copyId in rent.Items.Select(i => i.BookCopyId).Distinct())
        {
            var copy = await _bookCopyUpdateRepository.GetById(copyId);
            if (copy is not null)
            {
                copy.CopyStatus = CopyStatus.Available;
                _bookCopyUpdateRepository.Update(copy);
            }
        }

        var reader = await _readerReadRepository.GetById(rent.ReaderId);
        if (reader is not null)
        {
            var today = DateTime.UtcNow.Date;
            var stillOverdue = await _rentReadRepository.HasOverdueActiveRentsForReader(rent.ReaderId, today, id);
            var stillActive = await _rentReadRepository.HasActiveRentsForReader(rent.ReaderId, id);

            reader.Status = stillOverdue
                ? ReaderStatus.Blocked
                : (stillActive ? ReaderStatus.Renting : ReaderStatus.Good);
            _readerUpdateRepository.UpdateReader(reader);
        }

        await _unitOfWork.Commit();
        await _rentUpdateRepository.DeleteById(id);
    }
}
