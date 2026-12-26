using Mapster;
using WestmarchBook.Communication.Requests;
using WestmarchBook.Communication.Responses;
using WestmarchBook.Domain.Entities;
using WestmarchBook.Domain.Enums;

namespace WestmarchBook.Application.Mappings;

public static class MapsterConfiguration
{
    public static void Configure()
    {
        TypeAdapterConfig<RequestRegisterUserJson, User>
            .NewConfig()
            .Ignore(destination => destination.Password);

        TypeAdapterConfig<RequestRegisterAuthorJson, Author>
            .NewConfig()
            .IgnoreMember((member, side) => side == MemberSide.Source && member.Name == nameof(RequestRegisterAuthorJson.AuthorIllustration));

        TypeAdapterConfig<RequestRegisterBookJson, Book>
            .NewConfig()
            .IgnoreMember((member, side) => side == MemberSide.Source && member.Name == nameof(RequestRegisterBookJson.BookIllustration))
            .Map(destination => destination.BookAuthors, request => request.Authors.Select(authorId => new BookAuthor
            {
                AuthorId = authorId
            }).ToList())
            .Map(destination => destination.BookGenres, request => request.Genres.Select(genreId => new BookGenre
            {
                GenreId = genreId
            }).ToList())
            .Map(destination => destination.BookCopies, request => request.Copies.Select(copy => new BookCopy
            {
                RegistrationNumber = copy.RegistrationNumber.Trim(),
                TomboNumber = string.IsNullOrWhiteSpace(copy.TomboNumber) ? null : copy.TomboNumber.Trim(),
                CopyStatus = CopyStatus.Available
            }).ToList())
            .Map(destination => destination.Cutters, request => request.Cutters.Select(cutter => new Cutter
            {
                AuthorId = cutter.AuthorId,
                Code = cutter.Code.Trim()
            }).ToList());

        TypeAdapterConfig<Book, ResponseBookJson>
            .NewConfig()
            .Map(destination => destination.Publisher, source => new ResponsePublisherJson
            {
                Id = source.Publisher.Id,
                Name = source.Publisher.Name
            })
            .Map(destination => destination.Donor, source => source.Donor == null ? null : new ResponseDonorJson
            {
                Id = source.Donor.Id,
                Name = source.Donor.Name
            })
            .Map(destination => destination.ItemType, source => source.ItemType == null ? null! : new ResponseItemTypeJson
            {
                Id = source.ItemType.Id,
                Name = source.ItemType.Name
            })
            .Map(destination => destination.Language, source => source.Language == null ? null! : new ResponseLanguageJson
            {
                Id = source.Language.Id,
                Name = source.Language.Name
            })
            .Map(destination => destination.Authors, source => source.BookAuthors.Select(ba => new ResponseAuthorJson
            {
                Id = ba.Author.Id,
                Name = ba.Author.Name
            }).ToList())
            .Map(destination => destination.Cutters, source => source.Cutters.Select(c => new ResponseBookCutterJson
            {
                Id = c.Id,
                AuthorId = c.AuthorId,
                AuthorName = c.Author != null ? c.Author.Name : string.Empty,
                Code = c.Code
            }).ToList())
            .Map(destination => destination.Genres, source => source.BookGenres.Select(bg => new ResponseGenreJson
            {
                Id = bg.Genre.Id,
                Name = bg.Genre.Name
            }).ToList())
            .Map(destination => destination.Copies, source => source.BookCopies.Select(bc => new ResponseBookCopyJson
            {
                Id = bc.Id,
                RegistrationNumber = bc.RegistrationNumber,
                TomboNumber = bc.TomboNumber,
                IsAvailable = bc.CopyStatus == CopyStatus.Available
            }).ToList());

        TypeAdapterConfig<RequestAddressJson, Domain.ValueObjects.Address>
            .NewConfig()
            .Map(dest => dest.StateUf, src => ParseStateUf(src.StateUf));

        TypeAdapterConfig<Domain.ValueObjects.Address, ResponseAddressJson>
            .NewConfig()
            .Map(dest => dest.StateUf, src => src.StateUf.ToString());

        TypeAdapterConfig<RentItem, ResponseRentItemJson>
            .NewConfig()
            .Map(dest => dest.RegistrationNumber, src => src.BookCopy != null ? src.BookCopy.RegistrationNumber : string.Empty)
            .Map(dest => dest.TomboNumber, src => src.BookCopy != null ? src.BookCopy.TomboNumber : null)
            .Map(dest => dest.BookId, src => src.BookCopy != null ? src.BookCopy.BookId : 0)
            .Map(dest => dest.BookTitle, src => src.BookCopy != null && src.BookCopy.Book != null ? src.BookCopy.Book.Title : string.Empty);

        TypeAdapterConfig<Rent, ResponseRentJson>
            .NewConfig()
            .Map(dest => dest.ReaderName, src => src.Reader != null ? src.Reader.FullName : string.Empty);
    }

    private static StateUf ParseStateUf(string? stateUf)
    {
        return Enum.TryParse<StateUf>(stateUf?.Trim(), true, out var parsed) ? parsed : StateUf.BA;
    }
}
