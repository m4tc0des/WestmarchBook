using Mapster;
using WestmarchBook.Communication.Responses;
using WestmarchBook.Domain.Repositories.Genre;
using WestmarchBook.Exception;
using WestmarchBook.Exception.ExceptionsBase;

namespace WestmarchBook.Application.UseCases.Genre.GetById;

public class GetGenreByIdUseCase : IGetGenreByIdUseCase
{
    private readonly IGenreReadOnlyRepository _genreReadRepository;

    public GetGenreByIdUseCase(IGenreReadOnlyRepository genreReadRepository)
    {
        _genreReadRepository = genreReadRepository;
    }

    public async Task<ResponseGenreJson> Execute(long id)
    {
        var genre = await _genreReadRepository.GetById(id);
        if (genre is null)
        {
            throw new NotFoundException(ResourceMessagesException.VALIDATION_GENRE_NOT_FOUND);
        }

        return genre.Adapt<ResponseGenreJson>();
    }
}
