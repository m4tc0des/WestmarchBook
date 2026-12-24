using Mapster;
using WestmarchBook.Communication.Responses;
using WestmarchBook.Domain.Repositories.Reader;
using WestmarchBook.Domain.Services.StorageService;
using WestmarchBook.Exception;
using WestmarchBook.Exception.ExceptionsBase;

namespace WestmarchBook.Application.UseCases.Readers.GetById;

public class GetReaderByIdUseCase : IGetReaderByIdUseCase
{
    private readonly IReaderReadOnlyRepository _readerReadRepository;
    private readonly IStorageService _storageService;

    public GetReaderByIdUseCase(IReaderReadOnlyRepository readerReadRepository, IStorageService storageService)
    {
        _readerReadRepository = readerReadRepository;
        _storageService = storageService;
    }

    public async Task<ResponseReaderJson> Execute(int id)
    {
        var reader = await _readerReadRepository.GetById(id);

        if (reader is null)
        {
            throw new NotFoundException(ResourceMessagesException.VALIDATION_READER_NOT_FOUND);
        }

        var response = reader.Adapt<ResponseReaderJson>();
        response.ImageUrl = reader.HasImage ? _storageService.GetReaderImageUrl(reader.Id) : string.Empty;

        return response;
    }
}
