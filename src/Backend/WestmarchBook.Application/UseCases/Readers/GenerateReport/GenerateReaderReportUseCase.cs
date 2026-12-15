using WestmarchBook.Communication.Requests;
using WestmarchBook.Domain.Dtos;
using WestmarchBook.Domain.Enums;
using WestmarchBook.Domain.Repositories.Reader;
using WestmarchBook.Domain.Services.Report;

namespace WestmarchBook.Application.UseCases.Readers.GenerateReport;

public class GenerateReaderReportUseCase : IGenerateReaderReportUseCase
{
    private readonly IReaderReadOnlyRepository _readerReadOnlyRepository;
    private readonly IReaderReportGenerator _readerReportGenerator;

    public GenerateReaderReportUseCase(
        IReaderReadOnlyRepository readerReadOnlyRepository,
        IReaderReportGenerator readerReportGenerator)
    {
        _readerReadOnlyRepository = readerReadOnlyRepository;
        _readerReportGenerator = readerReportGenerator;
    }

    public async Task<byte[]> Execute(RequestReaderReportFilterJson? request = null)
    {
        var filter = MapFilter(request);
        var readers = await _readerReadOnlyRepository.FilterForReport(filter);

        return readers.Count == 0
            ? []
            : _readerReportGenerator.Generate(readers, filter);
    }

    public async Task<ReaderReportResult> ExecuteWithPreview(ReaderReportFilterDto? filter = null)
    {
        var appliedFilter = filter ?? new ReaderReportFilterDto();
        var readers = await _readerReadOnlyRepository.FilterForReport(appliedFilter);

        if (readers.Count == 0)
        {
            return new ReaderReportResult([], [], 0);
        }

        var pdfBytes = _readerReportGenerator.Generate(readers, appliedFilter);
        var pageImages = _readerReportGenerator.GeneratePreviewImages(readers, appliedFilter);

        return new ReaderReportResult(pdfBytes, pageImages, readers.Count);
    }

    private static ReaderReportFilterDto MapFilter(RequestReaderReportFilterJson? request)
    {
        if (request is null)
        {
            return new ReaderReportFilterDto();
        }

        ReaderStatus? domainStatus = request.Status.HasValue ? (ReaderStatus)(int)request.Status.Value : null;
        StateUf? parsedUf = !string.IsNullOrWhiteSpace(request.StateUf) &&
                            Enum.TryParse<StateUf>(request.StateUf.Trim(), true, out var uf)
            ? uf
            : null;

        var parts = new List<string>();
        if (!string.IsNullOrWhiteSpace(request.SearchTerm)) parts.Add($"Busca: \"{request.SearchTerm.Trim()}\"");
        if (request.IsActive.HasValue) parts.Add($"Cadastro: {(request.IsActive.Value ? "Ativos" : "Inativos")}");
        if (domainStatus.HasValue)
        {
            parts.Add($"Situação: {domainStatus.Value switch { ReaderStatus.Blocked => "Bloqueado", ReaderStatus.Renting => "Com empréstimo", _ => "Liberado" }}");
        }
        if (!string.IsNullOrWhiteSpace(request.City)) parts.Add($"Cidade: {request.City.Trim()}");
        if (parsedUf.HasValue) parts.Add($"UF: {parsedUf.Value}");

        return new ReaderReportFilterDto
        {
            SearchTerm = string.IsNullOrWhiteSpace(request.SearchTerm) ? null : request.SearchTerm.Trim(),
            IsActive = request.IsActive,
            Status = domainStatus,
            City = string.IsNullOrWhiteSpace(request.City) ? null : request.City.Trim(),
            StateUf = parsedUf,
            FilterSummary = parts.Count > 0 ? string.Join("  |  ", parts) : null
        };
    }
}
