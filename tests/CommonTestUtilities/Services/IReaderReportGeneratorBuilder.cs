using Moq;
using WestmarchBook.Domain.Dtos;
using WestmarchBook.Domain.Entities;
using WestmarchBook.Domain.Services.Report;

namespace CommonTestUtilities.Services;

public class IReaderReportGeneratorBuilder
{
    private readonly Mock<IReaderReportGenerator> _mock = new();

    public IReaderReportGeneratorBuilder Generate(byte[] result)
    {
        _mock.Setup(service => service.Generate(It.IsAny<IList<Reader>>(), It.IsAny<ReaderReportFilterDto?>()))
            .Returns(result);
        return this;
    }

    public IReaderReportGeneratorBuilder GeneratePreviewImages(IReadOnlyList<byte[]> images)
    {
        _mock.Setup(service => service.GeneratePreviewImages(It.IsAny<IList<Reader>>(), It.IsAny<ReaderReportFilterDto?>()))
            .Returns(images);
        return this;
    }

    public void VerifyGenerateCalled(int times)
    {
        _mock.Verify(service => service.Generate(It.IsAny<IList<Reader>>(), It.IsAny<ReaderReportFilterDto?>()), Times.Exactly(times));
    }

    public IReaderReportGenerator Build() => _mock.Object;
}
