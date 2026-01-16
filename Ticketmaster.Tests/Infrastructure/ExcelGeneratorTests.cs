using Infrastructure.Adapters;
using Domain.Entities;
using Xunit;

namespace Tests.Infrastructure;

public class ExcelGeneratorTests
{
    [Fact]
    public void Generate_ValidData_ReturnsNonEmptyByteArray()
    {
        // Arrange
        var adapter = new ClosedXmlAdapter();
        var request = new ExcelRequestData("Test User", "General", true);

        // Act
        var result = adapter.Generate(request);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Length > 0);
        Assert.True(result.Length > 1000); 
    }
}