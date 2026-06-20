namespace ImageReviewApp.Core.Models;

/// <summary>
/// Represents 16-bit grayscale image data.
/// Stores pixel values as ushort (0-65535) to preserve full 16-bit depth.
/// </summary>
public class ImageData
{
    /// <summary>
    /// Raw pixel data stored as 1D array for memory efficiency.
    /// Access pattern: pixels[y * Width + x]
    /// </summary>
    public ushort[] Pixels { get; }
    
    /// <summary>
    /// Image width in pixels.
    /// </summary>
    public int Width { get; }
    
    /// <summary>
    /// Image height in pixels.
    /// </summary>
    public int Height { get; }

    public ImageData(ushort[] pixels, int width, int height)
    {
        if (pixels == null)
            throw new ArgumentNullException(nameof(pixels));
        
        if (pixels.Length != width * height)
            throw new ArgumentException($"Pixel array length ({pixels.Length}) does not match dimensions ({width}x{height}={width * height})");

        Pixels = pixels;
        Width = width;
        Height = height;
    }

    /// <summary>
    /// Gets pixel value at specified coordinates.
    /// </summary>
    public ushort GetPixel(int x, int y)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height)
            throw new ArgumentOutOfRangeException($"Coordinates ({x},{y}) out of bounds for image ({Width}x{Height})");
        
        return Pixels[y * Width + x];
    }

    /// <summary>
    /// Sets pixel value at specified coordinates.
    /// </summary>
    public void SetPixel(int x, int y, ushort value)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height)
            throw new ArgumentOutOfRangeException($"Coordinates ({x},{y}) out of bounds for image ({Width}x{Height})");
        
        Pixels[y * Width + x] = value;
    }

    /// <summary>
    /// Creates a deep copy of this image data.
    /// </summary>
    public ImageData Clone()
    {
        var clonedPixels = new ushort[Pixels.Length];
        Array.Copy(Pixels, clonedPixels, Pixels.Length);
        return new ImageData(clonedPixels, Width, Height);
    }
}
