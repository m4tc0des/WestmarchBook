using WestmarchBook.Domain.Repositories;
using WestmarchBook.Domain.Repositories.Reader;
using WestmarchBook.Domain.Services.StorageService;
using WestmarchBook.Exception;
using WestmarchBook.Exception.ExceptionsBase;

namespace WestmarchBook.Application.UseCases.Readers.DeleteImage;

public class DeleteReaderImageUseCase : IDeleteReaderImageUseCase
{
    private readonly IReaderReadOnlyRepository _readerReadOnlyRepository;
    private readonly IReaderUpdateOnlyRepository _readerUpdateRepository;
    private readonly IStorageService _storageService;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteReaderImageUseCase(
        IReaderReadOnlyRepository readerReadOnlyRepository,
        IReaderUpdateOnlyRepository readerUpdateRepository,
        IStorageService storageService,
        IUnitOfWork unitOfWork)
    {
        _readerReadOnlyRepository = readerReadOnlyRepository;
        _readerUpdateRepository = readerUpdateRepository;
        _storageService = storageService;
        _unitOfWork = unitOfWork;
    }

    public async Task Execute(int readerId)
    {
        var reader = await _readerReadOnlyRepository.GetById(readerId);

        if (reader is null)
        {
            throw new NotFoundException(ResourceMessagesException.VALIDATION_READER_NOT_FOUND);
        }

        if (reader.HasImage)
        {
            await _storageService.DeleteReaderImage(readerId);

            reader.HasImage = false;
            _readerUpdateRepository.UpdateReader(reader);

            await _unitOfWork.Commit();
        }
    }
}
