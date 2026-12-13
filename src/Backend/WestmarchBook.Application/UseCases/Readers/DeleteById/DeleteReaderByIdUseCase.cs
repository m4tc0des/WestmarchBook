using WestmarchBook.Domain.Repositories.Reader;
using WestmarchBook.Domain.Repositories.Rent;
using WestmarchBook.Domain.Services.StorageService;
using WestmarchBook.Exception;
using WestmarchBook.Exception.ExceptionsBase;

namespace WestmarchBook.Application.UseCases.Readers.DeleteById;

public class DeleteReaderByIdUseCase : IDeleteReaderByIdUseCase
{
    private readonly IReaderReadOnlyRepository _readerReadOnlyRepository;
    private readonly IReaderWriteOnlyRepository _readerWriteOnlyRepository;
    private readonly IRentReadOnlyRepository _rentReadOnlyRepository;
    private readonly IStorageService _storageService;

    public DeleteReaderByIdUseCase(
        IReaderReadOnlyRepository readerReadOnlyRepository,
        IReaderWriteOnlyRepository readerWriteOnlyRepository,
        IRentReadOnlyRepository rentReadOnlyRepository,
        IStorageService storageService)
    {
        _readerReadOnlyRepository = readerReadOnlyRepository;
        _readerWriteOnlyRepository = readerWriteOnlyRepository;
        _rentReadOnlyRepository = rentReadOnlyRepository;
        _storageService = storageService;
    }

    public async Task Execute(int id)
    {
        var reader = await _readerReadOnlyRepository.GetByIdAnyStatus(id);

        if (reader is null)
        {
            throw new NotFoundException(ResourceMessagesException.VALIDATION_READER_NOT_FOUND);
        }

        if (await _rentReadOnlyRepository.HasAnyRentForReader(id))
        {
            throw new ErrorOnValidationException([ResourceMessagesException.ERROR_READER_CANNOT_BE_DELETED_HAS_RENTS]);
        }

        var deleted = await _readerWriteOnlyRepository.DeleteById(id);

        if (deleted == false)
        {
            throw new NotFoundException(ResourceMessagesException.VALIDATION_READER_NOT_FOUND);
        }

        if (reader.HasImage)
        {
            await _storageService.DeleteReaderImage(id);
        }
    }
}
