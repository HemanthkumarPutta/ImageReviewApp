using ImageReviewApp.Core.Models;
using ImageReviewApp.Processing.Filters;
using Xunit;

namespace ImageReviewApp.Processing.Tests.Filters;

public class WindowLevelFilterTests
{
    [Fact]
    public void Apply_WithFullRange_PreservesValues()
    {
        // Arrange
        var filter = new WindowLevelFilter 
        { 
            WindowWidth = 65535, 
            WindowCenter = 32767 
        };
        var pixels = new ushort[] { 0, 16384, 32768, 49152, 65535 };
        var imageData = new ImageData(pixels, 5, 1);

        // Act
        var result = filter.Apply(imageData);

        // Assert - Values should be scaled to full range
        Assert.Equal((ushort)0, result.Pixels[0]);
        Assert.Equal((ushort)65535, result.Pixels[4]);
    }

    [Fact]
    public void Apply_WithNarrowWindow_IncreasesContrast()
    {
        // Arrange - Narrow window centered at 32768
        var filter = new WindowLevelFilter 
        { 
            WindowWidth = 10000, 
            WindowCenter = 32768 
        };
        var pixels = new ushort[] { 27768, 32768, 37768 }; // Within window
        var imageData = new ImageData(pixels, 3, 1);

        // Act
        var result = filter.Apply(imageData);

        // Assert
        Assert.Equal((ushort)0, result.Pixels[0]);       // Below center - should be dark
        Assert.Equal((ushort)32767, result.Pixels[1]);   // At center - should be mid
        Assert.Equal((ushort)65535, result.Pixels[2]);   // Above center - should be bright
    }

    [Fact]
    public void Apply_ValuesOutsideWindow_AreClipped()
    {
        // Arrange
        var filter = new WindowLevelFilter 
        { 
            WindowWidth = 1000, 
            WindowCenter = 5000 
        };
        var pixels = new ushort[] { 0, 5000, 65535 };
        var imageData = new ImageData(pixels, 3, 1);

        // Act
        var result = filter.Apply(imageData);

        // Assert
        Assert.Equal((ushort)0, result.Pixels[0]);       // Far below window -> 0
        Assert.Equal((ushort)65535, result.Pixels[2]);   // Far above window -> max
    }

    [Fact]
    public void Apply_PreservesImageDimensions()
    {
        // Arrange
        var filter = new WindowLevelFilter { WindowWidth = 65535, WindowCenter = 32767 };
        var imageData = new ImageData(new ushort[256], 16, 16);

        // Act
        var result = filter.Apply(imageData);

        // Assert
        Assert.Equal(16, result.Width);
        Assert.Equal(16, result.Height);
    }

    [Fact]
    public void Apply_DoesNotModifyOriginal()
    {
        // Arrange
        var filter = new WindowLevelFilter { WindowWidth = 1000, WindowCenter = 500 };
        var pixels = new ushort[] { 0, 500, 1000, 1500 };
        var imageData = new ImageData((ushort[])pixels.Clone(), 2, 2);
        var originalFirstPixel = imageData.Pixels[0];

        // Act
        var result = filter.Apply(imageData);

        // Assert
        Assert.Equal(originalFirstPixel, imageData.Pixels[0]);
        Assert.NotSame(imageData.Pixels, result.Pixels);
    }
}
