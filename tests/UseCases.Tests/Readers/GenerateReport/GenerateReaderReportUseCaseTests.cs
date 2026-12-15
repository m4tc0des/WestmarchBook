using CommonTestUtilities.Entities;
using CommonTestUtilities.Repositories;
using CommonTestUtilities.Services;
using Shouldly;
using WestmarchBook.Application.UseCases.Readers.GenerateReport;
using WestmarchBook.Communication.Requests;
using WestmarchBook.Domain.Dtos;
using WestmarchBook.Domain.Enums;
using ReaderEntity = WestmarchBook.Domain.Entities.Reader;

namespace UseCases.Tests.Readers.GenerateReport;

public class GenerateReaderReportUseCaseTests
{
    [Fact]
    public async Task ExecuteWithPreview_ShouldReturnPdfAndImages_When_ReadersExist()
    {
        var readers = new List<ReaderEntity> { ReaderBuilder.Build(), ReaderBuilder.Build() };
        var expectedPdf = "%PDF-1.4-readers"u8.ToArray();
        var expectedImages = new List<byte[]> { new byte[] { 1, 2, 3 } };

        var readRepo = new IReaderReadOnlyRepositoryBuilder()
            .FilterForReport(readers)
            .Build();
        var reportBuilder = new IReaderReportGeneratorBuilder()
            .Generate(expectedPdf)
            .GeneratePreviewImages(expectedImages);

        var useCase = new GenerateReaderReportUseCase(readRepo, reportBuilder.Build());

        var result = await useCase.ExecuteWithPreview(new ReaderReportFilterDto { IsActive = true, StateUf = StateUf.BA });

        result.PdfBytes.ShouldBe(expectedPdf);
        result.PageImages.Count.ShouldBe(1);
        result.TotalReaders.ShouldBe(2);
        reportBuilder.VerifyGenerateCalled(1);
    }

    [Fact]
    public async Task Execute_WithRequestFilter_ShouldReturnEmpty_When_NoReadersMatch()
    {
        var readRepo = new IReaderReadOnlyRepositoryBuilder()
            .FilterForReport([])
            .Build();
        var reportBuilder = new IReaderReportGeneratorBuilder();

        var useCase = new GenerateReaderReportUseCase(readRepo, reportBuilder.Build());

        var result = await useCase.Execute(new RequestReaderReportFilterJson { City = "Inexistente" });

        result.ShouldBeEmpty();
        reportBuilder.VerifyGenerateCalled(0);
    }
}
