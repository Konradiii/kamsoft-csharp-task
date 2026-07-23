using Xunit;
using Microsoft.Extensions.Logging;
using Moq;
using KamsoftCSharpTask.Models;
using KamsoftCSharpTask.Services;

namespace KamsoftCSharpTask.Tests;

public class ContentParserTests
{
    private readonly Mock<ILogger<ContentParser>> _loggerMock;
    private readonly ContentParser _parser;

    public ContentParserTests()
    {
        _loggerMock = new Mock<ILogger<ContentParser>>();
        _parser = new ContentParser(_loggerMock.Object);
    }

    #region CSV Tests

    [Fact]
    public async Task ParseAsync_WithValidCsv_ReturnsCorrectData()
    {
        // Arrange
        var csvContent = "name,age,city\nJohn,30,Warsaw\nJane,25,Krakow";

        // Act
        var result = await _parser.ParseAsync(ContentType.CSV, csvContent);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        
        Assert.Equal("John", result[0]["name"]);
        Assert.Equal("30", result[0]["age"]);
        Assert.Equal("Warsaw", result[0]["city"]);

        Assert.Equal("Jane", result[1]["name"]);
        Assert.Equal("25", result[1]["age"]);
        Assert.Equal("Krakow", result[1]["city"]);
    }

    [Fact]
    public async Task ParseAsync_WithCsvQuotedValues_ReturnsCorrectData()
    {
        // Arrange
        var csvContent = "name,description,price\n\"John Doe\",\"A long description\",\"99.99\"\nJane,Simple,\"50.00\"";

        // Act
        var result = await _parser.ParseAsync(ContentType.CSV, csvContent);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        
        Assert.Equal("John Doe", result[0]["name"]);
        Assert.Equal("A long description", result[0]["description"]);
    }

    [Fact]
    public async Task ParseAsync_WithEmptyCsv_ReturnsEmptyList()
    {
        // Arrange
        var csvContent = "name,age,city\n";

        // Act
        var result = await _parser.ParseAsync(ContentType.CSV, csvContent);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task ParseAsync_WithCsvEmptyLines_IgnoresEmptyLines()
    {
        // Arrange
        var csvContent = "name,age\nJohn,30\n\nJane,25\n\n";

        // Act
        var result = await _parser.ParseAsync(ContentType.CSV, csvContent);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
    }

    #endregion

    #region JSON Tests

    [Fact]
    public async Task ParseAsync_WithValidJsonArray_ReturnsCorrectData()
    {
        // Arrange
        var jsonContent = "[{\"name\":\"John\",\"age\":30,\"city\":\"Warsaw\"},{\"name\":\"Jane\",\"age\":25,\"city\":\"Krakow\"}]";

        // Act
        var result = await _parser.ParseAsync(ContentType.INTERNAL_JSON, jsonContent);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        
        Assert.Equal("John", result[0]["name"]);
        Assert.Equal(30m, result[0]["age"]);
        Assert.Equal("Warsaw", result[0]["city"]);
    }

    [Fact]
    public async Task ParseAsync_WithSingleJsonObject_ReturnsListWithOneItem()
    {
        // Arrange
        var jsonContent = "{\"name\":\"John\",\"age\":30,\"city\":\"Warsaw\"}";

        // Act
        var result = await _parser.ParseAsync(ContentType.INTERNAL_JSON, jsonContent);

        // Assert
        Assert.NotNull(result);
        Assert.Single(result);
        
        Assert.Equal("John", result[0]["name"]);
        Assert.Equal(30m, result[0]["age"]);
    }

    [Fact]
    public async Task ParseAsync_WithJsonNull_ReturnsNullValue()
    {
        // Arrange
        var jsonContent = "[{\"name\":\"John\",\"email\":null}]";

        // Act
        var result = await _parser.ParseAsync(ContentType.INTERNAL_JSON, jsonContent);

        // Assert
        Assert.NotNull(result);
        Assert.Single(result);
        Assert.Null(result[0]["email"]);
    }

    [Fact]
    public async Task ParseAsync_WithInvalidJson_ThrowsArgumentException()
    {
        // Arrange
        var jsonContent = "{invalid json}";

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => 
            _parser.ParseAsync(ContentType.INTERNAL_JSON, jsonContent));
    }

    #endregion

    #region Error Cases

    [Fact]
    public async Task ParseAsync_WithUnsupportedType_ThrowsArgumentException()
    {
        // Arrange
        var unsupportedType = (ContentType)999;

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => 
            _parser.ParseAsync(unsupportedType, "any content"));
    }

    #endregion
}
