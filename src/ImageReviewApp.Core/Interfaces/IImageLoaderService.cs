using ImageReviewApp.Core.Models;

namespace ImageReviewApp.Core.Interfaces;

/// <summary>
/// Service interface for loading image files.
/// </summary>
public interface IImageLoaderService
{
    /// <summary>
    /// Loads a 16-bit grayscale image from the specified file path.
    /// </summary>
    /// <param name="filePath">Path to the TIFF file.</param>
    /// <param name="cancellationToken">Cancellation token for async operation.</param>
    /// <returns>Tuple containing image data and metadata.</returns>
    Task<(ImageData Data, ImageMetadata Metadata)> LoadImageAsync(string filePath, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if the file format is supported.
    /// </summary>
    bool IsFormatSupported(string filePath);

    /// <summary>
    /// Gets list of supported file extensions.
    /// </summary>
    IReadOnlyList<string> SupportedExtensions { get; }
}
