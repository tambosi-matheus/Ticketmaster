using Microsoft.AspNetCore.Mvc;
using Moq;
using API.Controllers;
using Domain.Entities;
using Domain.Ports;
using Xunit;

namespace Tests.API;

public class SellerReportControllerTests
{
    [Fact]
    public void GenerateExcel_ShouldReturnFileResult_WhenDataIsValid()
    {
        // Arrange
        var mockGenerator = new Mock<IExcelGenerator>();
        mockGenerator.Setup(g => g.Generate(It.IsAny<ExcelRequestData>()))
                     .Returns(new byte[] { 0x01, 0x02 }); // Fake byte array

        var controller = new SellerReportController(mockGenerator.Object);
        var request = new ExcelRequestData("a@a.com", "January", false);

        // Act
        var result = controller.CreateReport(request);

        // Assert
        var fileResult = Assert.IsType<FileContentResult>(result);
        Assert.Equal("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileResult.ContentType);
        mockGenerator.Verify(g => g.Generate(It.IsAny<ExcelRequestData>()), Times.Once);
    }
}