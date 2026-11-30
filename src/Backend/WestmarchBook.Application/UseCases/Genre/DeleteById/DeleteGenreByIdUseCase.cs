using WestmarchBook.Domain.Repositories.Genre;
using WestmarchBook.Exception;
using WestmarchBook.Exception.ExceptionsBase;

namespace WestmarchBook.Application.UseCases.Genre.DeleteById;

public class DeleteGenreByIdUseCase : IDeleteGenreByIdUseCase
{
    private readonly IGenreReadOnlyRepository _genreReadRepository;
    private readonly IGenreWriteOnlyRepository _genreWriteRepository;

    public DeleteGenreByIdUseCase(
        IGenreReadOnlyRepository genreReadRepository,
        IGenreWriteOnlyRepository genreWriteRepository)
    {
        _genreReadRepository = genreReadRepository;
        _genreWriteRepository = genreWriteRepository;
    }

    public async Task Execute(long id)
    {
        var genre = await _genreReadRepository.GetById(id);
        if (genre is null)
        {
            throw new NotFoundException(ResourceMessagesException.VALIDATION_GENRE_NOT_FOUND);
        }

        if (await _genreReadRepository.HasBooksLinked(id))
        {
            throw new ErrorOnValidationException([ResourceMessagesException.VALIDATION_GENRE_HAS_LINKED_BOOKS]);
        }

        var deleted = await _genreWriteRepository.DeleteById(id);
        if (deleted == false)
        {
            throw new NotFoundException(ResourceMessagesException.VALIDATION_GENRE_NOT_FOUND);
        }
    }
}
