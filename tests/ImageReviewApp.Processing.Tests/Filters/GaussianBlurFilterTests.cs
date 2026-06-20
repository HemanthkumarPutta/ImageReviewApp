using ImageReviewApp.Core.Models;
using ImageReviewApp.Processing.Filters;
using Xunit;

namespace ImageReviewApp.Processing.Tests.Filters;

public class GaussianBlurFilterTests
{
    [Fact]
    public void Apply_SmoothsImage()
    {
        // Arrange
        var filter = new GaussianBlurFilter { KernelSize = 3 };
        var pixels = new ushort[]
        {
            0, 0, 0,
            0, 65535, 0,  // Bright center pixel
            0, 0, 0
        };
        var imageData = new ImageData(pixels, 3, 3);

        // Act
        var result = filter.Apply(imageData);

        // Assert - Center should be smoothed (reduced)
        Assert.True(result.Pixels[4] < 65535);
        // Neighbors should have some of the brightness spread
        Assert.True(result.Pixels[1] > 0); // Top
        Assert.True(result.Pixels[3] > 0); // Left
        Assert.True(result.Pixels[5] > 0); // Right
        Assert.True(result.Pixels[7] > 0); // Bottom
    }

    [Fact]
    public void Apply_WithUniformImage_ReturnsUnchanged()
    {
        // Arrange
        var filter = new GaussianBlurFilter { KernelSize = 3 };
        ushort value = 10000;
        var pixels = new ushort[] { value, value, value, value, value, value, value, value, value };
        var imageData = new ImageData(pixels, 3, 3);

        // Act
        var result = filter.Apply(imageData);

        // Assert - Uniform image should remain uniform (with small tolerance for float precision)
        foreach (var pixel in result.Pixels)
        {
            Assert.InRange(pixel, (ushort)(value - 10), (ushort)(value + 10));
        }
    }

    [Fact]
    public void Apply_PreservesImageDimensions()
    {
        // Arrange
        var filter = new GaussianBlurFilter { KernelSize = 5 };
        var imageData = new ImageData(new ushort[625], 25, 25);

        // Act
        var result = filter.Apply(imageData);

        // Assert
        Assert.Equal(25, result.Width);
        Assert.Equal(25, result.Height);
        Assert.Equal(625, result.Pixels.Length);
    }

    [Fact]
    public void Apply_LargerKernelProducesMoreBlur()
    {
        // Arrange
        var filter3 = new GaussianBlurFilter { KernelSize = 3 };
        var filter7 = new GaussianBlurFilter { KernelSize = 7 };
        var pixels = new ushort[49];
        pixels[24] = 65535; // Center bright pixel in 7x7 image
        var imageData = new ImageData(pixels, 7, 7);

        // Act
        var result3 = filter3.Apply(imageData);
        var result7 = filter7.Apply(new ImageData((ushort[])pixels.Clone(), 7, 7));

        // Assert - Larger kernel should spread more, resulting in lower center value
        Assert.True(result7.Pixels[24] < result3.Pixels[24]);
    }
}
