using Mapster;
using WestmarchBook.Communication.Responses;
using WestmarchBook.Domain.Repositories.Genre;

namespace WestmarchBook.Application.UseCases.Genre.GetAll;

public class GetAllGenresUseCase : IGetAllGenresUseCase
{
    private readonly IGenreReadOnlyRepository _genreReadRepository;

    public GetAllGenresUseCase(IGenreReadOnlyRepository genreReadRepository)
    {
        _genreReadRepository = genreReadRepository;
    }

    public async Task<IList<ResponseGenreJson>> Execute()
    {
        var genres = await _genreReadRepository.GetAllActive();

        return genres.Adapt<IList<ResponseGenreJson>>();
    }
}
