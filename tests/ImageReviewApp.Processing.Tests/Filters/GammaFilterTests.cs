using ImageReviewApp.Core.Models;
using ImageReviewApp.Processing.Filters;
using Xunit;

namespace ImageReviewApp.Processing.Tests.Filters;

public class GammaFilterTests
{
    [Fact]
    public void Apply_WithGammaOne_ReturnsUnchangedImage()
    {
        // Arrange
        var filter = new GammaFilter { Gamma = 1.0 };
        var pixels = new ushort[] { 0, 16384, 32768, 49152, 65535 };
        var imageData = new ImageData(pixels, 5, 1);

        // Act
        var result = filter.Apply(imageData);

        // Assert
        for (int i = 0; i < pixels.Length; i++)
        {
            Assert.Equal(pixels[i], result.Pixels[i]);
        }
    }

    [Fact]
    public void Apply_WithGammaLessThanOne_DarkensImage()
    {
        // Arrange - Filter uses inverseGamma, so Gamma < 1 actually darkens
        var filter = new GammaFilter { Gamma = 0.5 };
        var pixels = new ushort[] { 32768 }; // Mid value
        var imageData = new ImageData(pixels, 1, 1);

        // Act
        var result = filter.Apply(imageData);

        // Assert - Implementation uses 1/Gamma, so Gamma < 1 darkens
        Assert.True(result.Pixels[0] < pixels[0]);
    }

    [Fact]
    public void Apply_WithGammaGreaterThanOne_BrightensImage()
    {
        // Arrange - Filter uses inverseGamma, so Gamma > 1 actually brightens
        var filter = new GammaFilter { Gamma = 2.0 };
        var pixels = new ushort[] { 16384 }; // Mid-low value
        var imageData = new ImageData(pixels, 1, 1);

        // Act
        var result = filter.Apply(imageData);

        // Assert - Implementation uses 1/Gamma, so Gamma > 1 brightens
        Assert.True(result.Pixels[0] > pixels[0]);
    }

    [Fact]
    public void Apply_PreservesImageDimensions()
    {
        // Arrange
        var filter = new GammaFilter { Gamma = 1.5 };
        var imageData = new ImageData(new ushort[100], 10, 10);

        // Act
        var result = filter.Apply(imageData);

        // Assert
        Assert.Equal(10, result.Width);
        Assert.Equal(10, result.Height);
        Assert.Equal(100, result.Pixels.Length);
    }

    [Fact]
    public void Apply_DoesNotModifyOriginal()
    {
        // Arrange
        var filter = new GammaFilter { Gamma = 2.0 };
        var originalPixels = new ushort[] { 32768, 32768, 32768, 32768 };
        var imageData = new ImageData((ushort[])originalPixels.Clone(), 2, 2);

        // Act
        var result = filter.Apply(imageData);

        // Assert - Original should be unchanged
        Assert.Equal(32768, imageData.Pixels[0]);
        Assert.NotSame(imageData.Pixels, result.Pixels);
    }
}
