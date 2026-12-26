using WestmarchBook.Communication.Requests;
using WestmarchBook.Domain.Dtos;
using WestmarchBook.Domain.Enums;
using WestmarchBook.Domain.Repositories.Rent;
using WestmarchBook.Domain.Services.Report;
using DomainRent = WestmarchBook.Domain.Entities.Rent;

namespace WestmarchBook.Application.UseCases.Rent.GenerateReport;

public class GenerateRentReportUseCase : IGenerateRentReportUseCase
{
    private readonly IRentReadOnlyRepository _rentReadOnlyRepository;
    private readonly IRentReportGenerator _rentReportGenerator;

    public GenerateRentReportUseCase(
        IRentReadOnlyRepository rentReadOnlyRepository,
        IRentReportGenerator rentReportGenerator)
    {
        _rentReadOnlyRepository = rentReadOnlyRepository;
        _rentReportGenerator = rentReportGenerator;
    }

    public async Task<byte[]> Execute(RequestRentReportFilterJson? request = null)
    {
        var filter = MapFilter(request);
        var filteredRents = await LoadFilteredRentsAsync(filter);

        return filteredRents.Sum(r => r.Items.Count) == 0
            ? []
            : _rentReportGenerator.Generate(filteredRents, filter);
    }

    public async Task<RentReportResult> ExecuteWithPreview(RentReportFilterDto? filter = null)
    {
        var appliedFilter = filter ?? new RentReportFilterDto();
        var filteredRents = await LoadFilteredRentsAsync(appliedFilter);
        var totalItems = filteredRents.Sum(r => r.Items.Count);

        if (totalItems == 0)
        {
            return new RentReportResult([], [], 0);
        }

        var pdfBytes = _rentReportGenerator.Generate(filteredRents, appliedFilter);
        var pageImages = _rentReportGenerator.GeneratePreviewImages(filteredRents, appliedFilter);

        return new RentReportResult(pdfBytes, pageImages, totalItems);
    }

    private async Task<IList<DomainRent>> LoadFilteredRentsAsync(RentReportFilterDto filter)
    {
        var rents = await _rentReadOnlyRepository.FilterForReport(filter);
        return FilterMatchingItems(rents, filter);
    }

    private static RentReportFilterDto MapFilter(RequestRentReportFilterJson? request)
    {
        if (request is null)
        {
            return new RentReportFilterDto();
        }

        var mode = (RentReportMode)(int)request.Mode;
        var onlyOverdue = request.OnlyOverdue && mode != RentReportMode.Returned;

        var parts = new List<string>
        {
            mode switch
            {
                RentReportMode.Open => "Tipo: Empréstimos em aberto",
                RentReportMode.Returned => "Tipo: Devoluções realizadas",
                _ => "Tipo: Todos (em aberto e devolvidos)"
            }
        };

        if (onlyOverdue) parts.Add("Somente em atraso");
        if (request.ReaderId.HasValue) parts.Add($"Leitor #{request.ReaderId.Value:0000}");
        if (request.BookId.HasValue) parts.Add($"Livro #{request.BookId.Value:0000}");

        return new RentReportFilterDto
        {
            Mode = mode,
            ReaderId = request.ReaderId,
            BookId = request.BookId,
            OnlyOverdue = onlyOverdue,
            FilterSummary = string.Join("  |  ", parts)
        };
    }

    private static IList<DomainRent> FilterMatchingItems(IList<DomainRent> rents, RentReportFilterDto filter)
    {
        var today = DateTime.UtcNow.Date;
        var result = new List<DomainRent>(rents.Count);

        foreach (var rent in rents)
        {
            var matchingItems = rent.Items
                .Where(item =>
                    (!filter.BookId.HasValue || item.BookCopy?.BookId == filter.BookId.Value) &&
                    (filter.Mode == RentReportMode.All ||
                     (filter.Mode == RentReportMode.Open && item.RentStatus != RentStatus.Finished) ||
                     (filter.Mode == RentReportMode.Returned && item.RentStatus == RentStatus.Finished)) &&
                    (!filter.OnlyOverdue || (item.RentStatus != RentStatus.Finished && item.ExpectedReturnDate.Date < today)))
                .ToList();

            if (matchingItems.Count == 0)
            {
                continue;
            }

            result.Add(new DomainRent
            {
                Id = rent.Id,
                ReaderId = rent.ReaderId,
                Reader = rent.Reader,
                RentDate = rent.RentDate,
                Active = rent.Active,
                CreatedAt = rent.CreatedAt,
                Items = matchingItems
            });
        }

        return result;
    }
}
