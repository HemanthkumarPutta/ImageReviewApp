using ImageReviewApp.Core.Models;
using ImageReviewApp.Core.Services;

namespace ImageReviewApp.Core.Tests.Services;

public class StatisticsServiceTests
{
    private readonly StatisticsService _service = new();
    private readonly string _testFilePath = Path.Combine(Path.GetTempPath(), "test.tif");

    public StatisticsServiceTests()
    {
        // Create a dummy file for testing
        File.WriteAllBytes(_testFilePath, new byte[0]);
    }

    [Fact]
    public void ComputeStatistics_WithValidImage_ReturnsCorrectValues()
    {
        // Arrange
        var pixels = new ushort[] { 100, 200, 300, 400, 500 };
        var imageData = new ImageData(pixels, 5, 1);

        // Act
        var metadata = _service.ComputeStatistics(imageData, _testFilePath);

        // Assert
        Assert.Equal((ushort)100, metadata.MinIntensity);
        Assert.Equal((ushort)500, metadata.MaxIntensity);
        Assert.Equal(300.0, metadata.MeanIntensity, 1);
        Assert.True(metadata.StandardDeviation > 0);
    }

    [Fact]
    public void ComputeStatistics_WithUniformImage_ReturnsZeroStdDev()
    {
        // Arrange
        var pixels = new ushort[] { 1000, 1000, 1000, 1000 };
        var imageData = new ImageData(pixels, 2, 2);

        // Act
        var metadata = _service.ComputeStatistics(imageData, _testFilePath);

        // Assert
        Assert.Equal((ushort)1000, metadata.MinIntensity);
        Assert.Equal((ushort)1000, metadata.MaxIntensity);
        Assert.Equal(1000.0, metadata.MeanIntensity);
        Assert.Equal(0.0, metadata.StandardDeviation, 5);
    }

    [Fact]
    public void ComputeHistogram_ReturnsCorrectBinCount()
    {
        // Arrange
        var pixels = new ushort[] { 0, 32768, 65535 };
        var imageData = new ImageData(pixels, 3, 1);

        // Act
        var histogram = _service.ComputeHistogram(imageData, 256);

        // Assert
        Assert.Equal(256, histogram.Length);
        Assert.Equal(1, histogram[0]);      // Value 0 -> bin 0
        Assert.Equal(1, histogram[255]);    // Value 65535 -> bin 255
        // Total count should match pixel count
        Assert.Equal(3, histogram.Sum());
    }

    [Fact]
    public void ComputeRoiStatistics_WithValidRoi_ReturnsCorrectValues()
    {
        // Arrange - 3x3 image
        var pixels = new ushort[]
        {
            100, 200, 300,
            400, 500, 600,
            700, 800, 900
        };
        var imageData = new ImageData(pixels, 3, 3);
        var roi = new RoiSelection { X = 0, Y = 0, Width = 2, Height = 2 };

        // Act
        var stats = _service.ComputeRoiStatistics(imageData, roi);

        // Assert - ROI covers: 100, 200, 400, 500
        Assert.Equal((ushort)100, stats.MinIntensity);
        Assert.Equal((ushort)500, stats.MaxIntensity);
        Assert.Equal(300.0, stats.MeanIntensity, 1);
    }

    [Fact]
    public void ComputeRoiStatistics_WithSinglePixel_ReturnsCorrectValues()
    {
        // Arrange
        var pixels = new ushort[] { 100, 200, 300, 400 };
        var imageData = new ImageData(pixels, 2, 2);
        var roi = new RoiSelection { X = 1, Y = 1, Width = 1, Height = 1 };

        // Act
        var stats = _service.ComputeRoiStatistics(imageData, roi);

        // Assert - Single pixel at (1,1) = 400
        Assert.Equal((ushort)400, stats.MinIntensity);
        Assert.Equal((ushort)400, stats.MaxIntensity);
        Assert.Equal(400.0, stats.MeanIntensity);
    }
}
