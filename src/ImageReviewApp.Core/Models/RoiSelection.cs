namespace ImageReviewApp.Core.Models;

/// <summary>
/// Represents a rectangular Region of Interest (ROI) selection.
/// </summary>
public class RoiSelection
{
    /// <summary>
    /// X coordinate of top-left corner.
    /// </summary>
    public int X { get; init; }

    /// <summary>
    /// Y coordinate of top-left corner.
    /// </summary>
    public int Y { get; init; }

    /// <summary>
    /// Width of the ROI in pixels.
    /// </summary>
    public int Width { get; init; }

    /// <summary>
    /// Height of the ROI in pixels.
    /// </summary>
    public int Height { get; init; }

    /// <summary>
    /// Checks if the ROI is valid (has positive dimensions).
    /// </summary>
    public bool IsValid => Width > 0 && Height > 0;

    /// <summary>
    /// Total number of pixels in the ROI.
    /// </summary>
    public int PixelCount => Width * Height;

    /// <summary>
    /// Checks if a point is within this ROI.
    /// </summary>
    public bool Contains(int x, int y)
    {
        return x >= X && x < X + Width && y >= Y && y < Y + Height;
    }

    /// <summary>
    /// Clamps the ROI to fit within image bounds.
    /// </summary>
    public RoiSelection ClampToImage(int imageWidth, int imageHeight)
    {
        int clampedX = Math.Max(0, Math.Min(X, imageWidth - 1));
        int clampedY = Math.Max(0, Math.Min(Y, imageHeight - 1));
        int clampedWidth = Math.Min(Width, imageWidth - clampedX);
        int clampedHeight = Math.Min(Height, imageHeight - clampedY);

        return new RoiSelection
        {
            X = clampedX,
            Y = clampedY,
            Width = Math.Max(0, clampedWidth),
            Height = Math.Max(0, clampedHeight)
        };
    }
}
