using WestmarchBook.Application.Extensions;
using WestmarchBook.Domain.Repositories;
using WestmarchBook.Domain.Repositories.Reader;
using WestmarchBook.Domain.Services.StorageService;
using WestmarchBook.Exception;
using WestmarchBook.Exception.ExceptionsBase;

namespace WestmarchBook.Application.UseCases.Readers.ChangeImage;

public class ChangeReaderImageUseCase : IChangeReaderImageUseCase
{
    private readonly IReaderReadOnlyRepository _readerReadOnlyRepository;
    private readonly IReaderUpdateOnlyRepository _readerUpdateRepository;
    private readonly IStorageService _storageService;
    private readonly IUnitOfWork _unitOfWork;

    public ChangeReaderImageUseCase(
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

    public async Task Execute(int readerId, Stream readerImage)
    {
        var contentType = readerImage.DetectImageContentType();

        if (contentType is null)
        {
            throw new ErrorOnValidationException([ResourceMessagesException.VALIDATION_ONLY_IMAGES_ACCEPTED]);
        }

        var reader = await _readerReadOnlyRepository.GetById(readerId);

        if (reader is null)
        {
            throw new NotFoundException(ResourceMessagesException.VALIDATION_READER_NOT_FOUND);
        }

        await _storageService.UploadReaderImage(reader, readerImage, contentType);

        reader.HasImage = true;
        _readerUpdateRepository.UpdateReader(reader);

        await _unitOfWork.Commit();
    }
}
