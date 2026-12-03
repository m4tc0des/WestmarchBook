using Moq;
using WestmarchBook.Domain.Dtos;
using WestmarchBook.Domain.Entities;
using WestmarchBook.Domain.Services.Report;

namespace CommonTestUtilities.Services;

public class IBookReportGeneratorBuilder
{
    private readonly Mock<IBookReportGenerator> _mock = new();

    public IBookReportGeneratorBuilder Generate(byte[] result)
    {
        _mock.Setup(service => service.Generate(It.IsAny<IList<Book>>())).Returns(result);
        _mock.Setup(service => service.Generate(It.IsAny<IList<Book>>(), It.IsAny<BookReportFilterDto?>())).Returns(result);
        return this;
    }

    public IBookReportGeneratorBuilder GeneratePreviewImages(IReadOnlyList<byte[]> images)
    {
        _mock.Setup(service => service.GeneratePreviewImages(It.IsAny<IList<Book>>())).Returns(images);
        _mock.Setup(service => service.GeneratePreviewImages(It.IsAny<IList<Book>>(), It.IsAny<BookReportFilterDto?>())).Returns(images);
        return this;
    }

    public void VerifyGenerateCalled(int times)
    {
        _mock.Verify(service => service.Generate(It.IsAny<IList<Book>>()), Times.Exactly(times));
    }

    public void VerifyFilteredGenerateCalled(int times)
    {
        _mock.Verify(service => service.Generate(It.IsAny<IList<Book>>(), It.IsAny<BookReportFilterDto?>()), Times.Exactly(times));
    }

    public void VerifyGeneratePreviewImagesCalled(int times)
    {
        _mock.Verify(service => service.GeneratePreviewImages(It.IsAny<IList<Book>>()), Times.Exactly(times));
    }

    public void VerifyFilteredPreviewImagesCalled(int times)
    {
        _mock.Verify(service => service.GeneratePreviewImages(It.IsAny<IList<Book>>(), It.IsAny<BookReportFilterDto?>()), Times.Exactly(times));
    }

    public IBookReportGenerator Build() => _mock.Object;
}
