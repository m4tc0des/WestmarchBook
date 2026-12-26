using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using System.Diagnostics;
using WestmarchBook.Application.Extensions;
using WestmarchBook.Domain.Entities;
using WestmarchBook.Domain.Enums;
using WestmarchBook.Domain.Repositories;
using WestmarchBook.Domain.Repositories.BookCopy;
using WestmarchBook.Domain.Repositories.Rent;
using WestmarchBook.Domain.Services.Concurrency;
using WestmarchBook.Exception;
using WestmarchBook.Exception.ExceptionsBase;

namespace WestmarchBook.Application.UseCases.Rent.Return;

public class ReturnBookUseCase : IReturnBookUseCase
{
    private readonly IRentUpdateOnlyRepository _rentUpdateOnlyRepository;
    private readonly IBookCopyUpdateOnlyRepository _bookCopyUpdateOnlyRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ReturnBookUseCase> _logger;
    private readonly IConcurrencyLockService _concurrencyLock;

    public ReturnBookUseCase(
        IRentUpdateOnlyRepository rentUpdateOnlyRepository,
        IBookCopyUpdateOnlyRepository bookCopyUpdateOnlyRepository,
        IUnitOfWork unitOfWork,
        ILogger<ReturnBookUseCase>? logger = null,
        IConcurrencyLockService? concurrencyLock = null)
    {
        _rentUpdateOnlyRepository = rentUpdateOnlyRepository;
        _bookCopyUpdateOnlyRepository = bookCopyUpdateOnlyRepository;
        _unitOfWork = unitOfWork;
        _logger = logger ?? NullLogger<ReturnBookUseCase>.Instance;
        _concurrencyLock = concurrencyLock ?? NoOpConcurrencyLockService.Instance;
    }

    public async Task Execute(int rentId, DateTime? actualReturnDate = null)
    {
        var startedAt = Stopwatch.GetTimestamp();
        await using var _ = await _concurrencyLock.AcquireLockAsync("wb:rent");
        var rent = await _rentUpdateOnlyRepository.GetById(rentId);

        if (rent is null)
        {
            throw new NotFoundException(ResourceMessagesException.RENT_NOT_FOUND);
        }

        var activeItems = rent.Items
            .Where(i => i.RentStatus is RentStatus.Active or RentStatus.Late)
            .ToList();

        if (activeItems.Count == 0)
        {
            throw new ErrorOnValidationException([ResourceMessagesException.RENT_ALREADY_RETURNED]);
        }

        var effectiveReturnDate = actualReturnDate ?? DateTime.UtcNow;

        foreach (var item in activeItems)
        {
            await ReturnItemAsync(item, effectiveReturnDate);
        }

        _rentUpdateOnlyRepository.Update(rent);
        await _unitOfWork.Commit();

        _logger.LogInformation(
            "Devolução completa registrada. RentId={RentId}, QtdItensDevolvidos={ReturnedCount}, DurationMs={DurationMs} ms.",
            rent.Id,
            activeItems.Count,
            OperationTimingExtensions.GetElapsedMilliseconds(startedAt));
    }

    public async Task ExecuteItem(int rentId, int rentItemId, DateTime? actualReturnDate = null)
    {
        var startedAt = Stopwatch.GetTimestamp();
        await using var _ = await _concurrencyLock.AcquireLockAsync("wb:rent");
        var rent = await _rentUpdateOnlyRepository.GetById(rentId);

        if (rent is null)
        {
            throw new NotFoundException(ResourceMessagesException.RENT_NOT_FOUND);
        }

        var item = rent.Items.FirstOrDefault(i => i.Id == rentItemId);

        if (item is null)
        {
            throw new NotFoundException(ResourceMessagesException.RENT_ITEM_NOT_FOUND);
        }

        if (item.RentStatus == RentStatus.Finished)
        {
            throw new ErrorOnValidationException([ResourceMessagesException.RENT_ITEM_ALREADY_RETURNED]);
        }

        await ReturnItemAsync(item, actualReturnDate ?? DateTime.UtcNow);

        _rentUpdateOnlyRepository.Update(rent);
        await _unitOfWork.Commit();

        _logger.LogInformation(
            "Devolução parcial registrada. RentId={RentId}, RentItemId={RentItemId}, BookCopyId={BookCopyId}, DurationMs={DurationMs} ms.",
            rent.Id,
            item.Id,
            item.BookCopyId,
            OperationTimingExtensions.GetElapsedMilliseconds(startedAt));
    }

    private async Task ReturnItemAsync(RentItem item, DateTime actualReturnDate)
    {
        var bookCopy = await _bookCopyUpdateOnlyRepository.GetById(item.BookCopyId);

        if (bookCopy is null)
        {
            throw new NotFoundException(ResourceMessagesException.VALIDATION_BOOK_COPY_NOT_FOUND);
        }

        item.RentStatus = RentStatus.Finished;
        item.ActualReturnDate = actualReturnDate;

        bookCopy.CopyStatus = CopyStatus.Available;
        _bookCopyUpdateOnlyRepository.Update(bookCopy);
    }
}
