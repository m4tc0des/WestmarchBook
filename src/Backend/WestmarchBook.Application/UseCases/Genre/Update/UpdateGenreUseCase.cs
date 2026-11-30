using WestmarchBook.Communication.Requests;
using WestmarchBook.Domain.Repositories;
using WestmarchBook.Domain.Repositories.Genre;
using WestmarchBook.Exception;
using WestmarchBook.Exception.ExceptionsBase;

namespace WestmarchBook.Application.UseCases.Genre.Update;

public class UpdateGenreUseCase : IUpdateGenreUseCase
{
    private readonly IGenreUpdateOnlyRepository _genreUpdateRepository;
    private readonly IGenreReadOnlyRepository _genreReadRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateGenreUseCase(
        IGenreUpdateOnlyRepository genreUpdateRepository,
        IGenreReadOnlyRepository genreReadRepository,
        IUnitOfWork unitOfWork)
    {
        _genreUpdateRepository = genreUpdateRepository;
        _genreReadRepository = genreReadRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Execute(long id, RequestUpdateGenreJson request)
    {
        var genre = await _genreUpdateRepository.GetById(id);
        if (genre is null)
        {
            throw new NotFoundException(ResourceMessagesException.VALIDATION_GENRE_NOT_FOUND);
        }

        await ValidateAndThrowOnFailures(id, request);

        genre.Name = request.Name.Trim();

        _genreUpdateRepository.Update(genre);
        await _unitOfWork.Commit();
    }

    private async Task ValidateAndThrowOnFailures(long currentGenreId, RequestUpdateGenreJson request)
    {
        var result = new UpdateGenreValidator().Validate(request);
        if (result.IsValid == false)
        {
            throw new ErrorOnValidationException(result.Errors.Select(e => e.ErrorMessage).ToList());
        }

        var existsGenreWithSameName = await _genreReadRepository.ExistActiveGenreWithName(request.Name.Trim(), currentGenreId);
        if (existsGenreWithSameName)
        {
            throw new ErrorOnValidationException([ResourceMessagesException.VALIDATION_GENRE_NAME_ALREADY_EXISTS]);
        }
    }
}
