using Moq;
using WestmarchBook.Domain.Dtos;
using WestmarchBook.Domain.Entities;
using WestmarchBook.Domain.Services.Report;

namespace CommonTestUtilities.Services;

public class IAuthorReportGeneratorBuilder
{
    private readonly Mock<IAuthorReportGenerator> _mock = new();

    public IAuthorReportGeneratorBuilder Generate(byte[] result)
    {
        _mock.Setup(service => service.Generate(It.IsAny<IList<Author>>(), It.IsAny<AuthorReportFilterDto?>()))
            .Returns(result);
        return this;
    }

    public IAuthorReportGeneratorBuilder GeneratePreviewImages(IReadOnlyList<byte[]> images)
    {
        _mock.Setup(service => service.GeneratePreviewImages(It.IsAny<IList<Author>>(), It.IsAny<AuthorReportFilterDto?>()))
            .Returns(images);
        return this;
    }

    public void VerifyGenerateCalled(int times)
    {
        _mock.Verify(service => service.Generate(It.IsAny<IList<Author>>(), It.IsAny<AuthorReportFilterDto?>()), Times.Exactly(times));
    }

    public void VerifyGeneratePreviewImagesCalled(int times)
    {
        _mock.Verify(service => service.GeneratePreviewImages(It.IsAny<IList<Author>>(), It.IsAny<AuthorReportFilterDto?>()), Times.Exactly(times));
    }

    public IAuthorReportGenerator Build() => _mock.Object;
}
