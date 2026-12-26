using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using System.Diagnostics;
using WestmarchBook.Application.Extensions;
using WestmarchBook.Communication.Requests;
using WestmarchBook.Communication.Responses;
using WestmarchBook.Domain.Entities;
using WestmarchBook.Domain.Enums;
using WestmarchBook.Domain.Repositories;
using WestmarchBook.Domain.Repositories.BookCopy;
using WestmarchBook.Domain.Repositories.Reader;
using WestmarchBook.Domain.Repositories.Rent;
using WestmarchBook.Domain.Repositories.SystemSetting;
using WestmarchBook.Domain.Services.Concurrency;
using WestmarchBook.Exception;
using WestmarchBook.Exception.ExceptionsBase;

namespace WestmarchBook.Application.UseCases.Rent.Register;

public class RegisterRentUseCase : IRegisterRentUseCase
{
    private readonly IRentWriteOnlyRepository _rentWriteOnlyRepository;
    private readonly IRentReadOnlyRepository _rentReadOnlyRepository;
    private readonly IBookCopyUpdateOnlyRepository _bookCopyUpdateOnlyRepository;
    private readonly IReaderReadOnlyRepository _readerReadOnlyRepository;
    private readonly ISystemSettingReadOnlyRepository _systemSettingReadOnlyRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<RegisterRentUseCase> _logger;
    private readonly IConcurrencyLockService _concurrencyLock;

    public RegisterRentUseCase(
        IRentWriteOnlyRepository rentWriteOnlyRepository,
        IRentReadOnlyRepository rentReadOnlyRepository,
        IBookCopyUpdateOnlyRepository bookCopyUpdateRepository,
        IReaderReadOnlyRepository readerReadOnlyRepository,
        ISystemSettingReadOnlyRepository systemSettingReadOnlyRepository,
        IUnitOfWork unitOfWork,
        ILogger<RegisterRentUseCase>? logger = null,
        IConcurrencyLockService? concurrencyLock = null)
    {
        _rentWriteOnlyRepository = rentWriteOnlyRepository;
        _rentReadOnlyRepository = rentReadOnlyRepository;
        _bookCopyUpdateOnlyRepository = bookCopyUpdateRepository;
        _readerReadOnlyRepository = readerReadOnlyRepository;
        _systemSettingReadOnlyRepository = systemSettingReadOnlyRepository;
        _unitOfWork = unitOfWork;
        _logger = logger ?? NullLogger<RegisterRentUseCase>.Instance;
        _concurrencyLock = concurrencyLock ?? NoOpConcurrencyLockService.Instance;
    }

    public async Task<ResponseRegisterRentJson> Execute(RequestRegisterRentJson request)
    {
        var startedAt = Stopwatch.GetTimestamp();
        ValidateAndThrowOnFailures(request);
        await using var _ = await _concurrencyLock.AcquireLockAsync("wb:rent");

        var reader = await _readerReadOnlyRepository.GetById(request.ReaderId);
        if (reader is null)
        {
            throw new NotFoundException(ResourceMessagesException.VALIDATION_READER_NOT_FOUND);
        }

        var systemSetting = await _systemSettingReadOnlyRepository.Get();
        var defaultRentDays = systemSetting is { DefaultRentDays: > 0 }
            ? systemSetting.DefaultRentDays
            : Domain.Entities.SystemSetting.DefaultRentDaysFallback;
        var maxBooksPerReader = systemSetting is { MaxBooksPerRent: > 0 }
            ? systemSetting.MaxBooksPerRent
            : Domain.Entities.SystemSetting.DefaultMaxBooksPerRentFallback;

        var activeItemsForReader = await _rentReadOnlyRepository.CountActiveItemsForReader(request.ReaderId);
        if (activeItemsForReader + request.Items.Count > maxBooksPerReader)
        {
            _logger.LogWarning(
                "Empréstimo bloqueado por limite excedido. ReaderId={ReaderId}, EmAberto={ActiveCount}, Solicitados={RequestedCount}, Limite={Limit}.",
                request.ReaderId,
                activeItemsForReader,
                request.Items.Count,
                maxBooksPerReader);

            throw new ErrorOnValidationException(
                [string.Format(ResourceMessagesException.VALIDATION_RENT_MAX_BOOKS_LIMIT_EXCEEDED, maxBooksPerReader)]);
        }

        var rentItems = new List<RentItem>();
        var defaultReturnDate = DateTime.UtcNow.AddDays(defaultRentDays).Date;

        foreach (var itemRequest in request.Items)
        {
            var bookCopy = await _bookCopyUpdateOnlyRepository.GetById(itemRequest.BookCopyId);
            if (bookCopy is null)
            {
                throw new NotFoundException(ResourceMessagesException.VALIDATION_BOOK_COPY_NOT_FOUND);
            }

            if (bookCopy.CopyStatus != CopyStatus.Available)
            {
                _logger.LogWarning(
                    "Empréstimo bloqueado: exemplar indisponível. BookCopyId={BookCopyId}, Status={Status}.",
                    bookCopy.Id,
                    bookCopy.CopyStatus);
                throw new ErrorOnValidationException([ResourceMessagesException.VALIDATION_BOOK_COPY_NOT_AVAILABLE]);
            }

            bookCopy.CopyStatus = CopyStatus.Rented;
            _bookCopyUpdateOnlyRepository.Update(bookCopy);

            rentItems.Add(new RentItem
            {
                BookCopyId = itemRequest.BookCopyId,
                ExpectedReturnDate = itemRequest.ExpectedReturnDate?.Date ?? defaultReturnDate,
                RentStatus = RentStatus.Active
            });
        }

        var rent = new Domain.Entities.Rent
        {
            ReaderId = request.ReaderId,
            RentDate = DateTime.UtcNow,
            Items = rentItems
        };

        await _rentWriteOnlyRepository.AddRent(rent);
        await _unitOfWork.Commit();

        _logger.LogInformation(
            "Empréstimo registrado com sucesso. RentId={RentId}, ReaderId={ReaderId}, QtdItens={ItemCount}, DurationMs={DurationMs} ms.",
            rent.Id,
            rent.ReaderId,
            rent.Items.Count,
            OperationTimingExtensions.GetElapsedMilliseconds(startedAt));

        return new ResponseRegisterRentJson
        {
            RentId = rent.Id
        };
    }

    private static void ValidateAndThrowOnFailures(RequestRegisterRentJson request)
    {
        var validator = new RegisterRentValidator();
        var results = validator.Validate(request);

        if (results.IsValid == false)
        {
            var errorMessages = results.Errors.Select(error => error.ErrorMessage).ToList();
            throw new ErrorOnValidationException(errorMessages);
        }
    }
}
