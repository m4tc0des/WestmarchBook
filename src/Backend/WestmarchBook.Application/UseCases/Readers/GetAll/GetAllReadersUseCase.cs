using Mapster;
using WestmarchBook.Communication.Responses;
using WestmarchBook.Domain.Repositories.Reader;
using WestmarchBook.Domain.Services.StorageService;

namespace WestmarchBook.Application.UseCases.Readers.GetAll;

public class GetAllReadersUseCase : IGetAllReadersUseCase
{
    private readonly IReaderReadOnlyRepository _readerReadRepository;
    private readonly IStorageService _storageService;

    public GetAllReadersUseCase(IReaderReadOnlyRepository readerReadRepository, IStorageService storageService)
    {
        _readerReadRepository = readerReadRepository;
        _storageService = storageService;
    }

    public async Task<IList<ResponseReaderJson>> Execute()
    {
        var readers = await _readerReadRepository.GetAllActive();

        var response = new List<ResponseReaderJson>(readers.Count);
        foreach (var reader in readers)
        {
            var item = reader.Adapt<ResponseReaderJson>();
            item.ImageUrl = reader.HasImage ? _storageService.GetReaderImageUrl(reader.Id) : string.Empty;
            response.Add(item);
        }

        return response;
    }

    public async Task<int> GetNextReaderId()
    {
        var lastId = await _readerReadRepository.GetLastReaderId();

        return lastId + 1;
    }
}
