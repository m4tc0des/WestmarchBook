using Moq;
using WestmarchBook.Domain.Dtos;
using WestmarchBook.Domain.Entities;
using WestmarchBook.Domain.Services.Report;

namespace CommonTestUtilities.Services;

public class IRentReportGeneratorBuilder
{
    private readonly Mock<IRentReportGenerator> _mock = new();

    public IRentReportGeneratorBuilder Generate(byte[] result)
    {
        _mock.Setup(service => service.Generate(It.IsAny<IList<Rent>>(), It.IsAny<RentReportFilterDto?>()))
            .Returns(result);
        return this;
    }

    public IRentReportGeneratorBuilder GeneratePreviewImages(IReadOnlyList<byte[]> images)
    {
        _mock.Setup(service => service.GeneratePreviewImages(It.IsAny<IList<Rent>>(), It.IsAny<RentReportFilterDto?>()))
            .Returns(images);
        return this;
    }

    public void VerifyGenerateCalled(int times)
    {
        _mock.Verify(service => service.Generate(It.IsAny<IList<Rent>>(), It.IsAny<RentReportFilterDto?>()), Times.Exactly(times));
    }

    public void VerifyGeneratePreviewImagesCalled(int times)
    {
        _mock.Verify(service => service.GeneratePreviewImages(It.IsAny<IList<Rent>>(), It.IsAny<RentReportFilterDto?>()), Times.Exactly(times));
    }

    public IRentReportGenerator Build() => _mock.Object;
}
