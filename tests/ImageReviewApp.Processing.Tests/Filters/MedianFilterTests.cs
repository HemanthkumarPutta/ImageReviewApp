using ImageReviewApp.Core.Models;
using ImageReviewApp.Processing.Filters;
using Xunit;

namespace ImageReviewApp.Processing.Tests.Filters;

public class MedianFilterTests
{
    [Fact]
    public void Apply_RemovesSaltAndPepperNoise()
    {
        // Arrange - Image with spike noise
        var filter = new MedianFilter { KernelSize = 3 };
        var pixels = new ushort[]
        {
            1000, 1000, 1000,
            1000, 65535, 1000,  // Center pixel is noise
            1000, 1000, 1000
        };
        var imageData = new ImageData(pixels, 3, 3);

        // Act
        var result = filter.Apply(imageData);

        // Assert - Center pixel should be reduced (median of neighbors is 1000)
        Assert.Equal((ushort)1000, result.Pixels[4]); // Center pixel
    }

    [Fact]
    public void Apply_PreservesEdges()
    {
        // Arrange - Sharp edge
        var filter = new MedianFilter { KernelSize = 3 };
        var pixels = new ushort[]
        {
            0, 0, 0, 65535, 65535,
            0, 0, 0, 65535, 65535,
            0, 0, 0, 65535, 65535,
            0, 0, 0, 65535, 65535,
            0, 0, 0, 65535, 65535
        };
        var imageData = new ImageData(pixels, 5, 5);

        // Act
        var result = filter.Apply(imageData);

        // Assert - Edge should be preserved (median filter preserves edges)
        Assert.Equal((ushort)0, result.Pixels[1]);      // Left of edge
        Assert.Equal((ushort)65535, result.Pixels[4]);  // Right of edge
    }

    [Fact]
    public void Apply_WithUniformImage_ReturnsUnchanged()
    {
        // Arrange
        var filter = new MedianFilter { KernelSize = 3 };
        var pixels = new ushort[] { 5000, 5000, 5000, 5000 };
        var imageData = new ImageData(pixels, 2, 2);

        // Act
        var result = filter.Apply(imageData);

        // Assert
        foreach (var pixel in result.Pixels)
        {
            Assert.Equal((ushort)5000, pixel);
        }
    }

    [Fact]
    public void Apply_PreservesImageDimensions()
    {
        // Arrange
        var filter = new MedianFilter { KernelSize = 5 };
        var imageData = new ImageData(new ushort[400], 20, 20);

        // Act
        var result = filter.Apply(imageData);

        // Assert
        Assert.Equal(20, result.Width);
        Assert.Equal(20, result.Height);
    }
}
