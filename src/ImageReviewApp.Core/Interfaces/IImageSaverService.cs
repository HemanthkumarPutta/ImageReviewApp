using ImageReviewApp.Core.Models;

namespace ImageReviewApp.Core.Interfaces;

/// <summary>
/// Service interface for saving image files.
/// </summary>
public interface IImageSaverService
{
    /// <summary>
    /// Saves image data as PNG file.
    /// </summary>
    Task SaveAsPngAsync(ImageData imageData, string filePath, CancellationToken cancellationToken = default);

    /// <summary>
    /// Saves image data as 16-bit TIFF file.
    /// </summary>
    Task SaveAsTiffAsync(ImageData imageData, string filePath, CancellationToken cancellationToken = default);
}
