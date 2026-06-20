using ImageReviewApp.Core.Models;

namespace ImageReviewApp.Processing.Filters;

/// <summary>
/// Interface for all image processing filters.
/// Each filter operates on 16-bit image data.
/// </summary>
public interface IImageFilter
{
    /// <summary>
    /// Display name of the filter.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Description of what the filter does.
    /// </summary>
    string Description { get; }

    /// <summary>
    /// Applies the filter to the input image data.
    /// </summary>
    /// <param name="source">Input image data (not modified).</param>
    /// <param name="cancellationToken">Cancellation token for long operations.</param>
    /// <param name="progress">Optional progress reporter (0-100).</param>
    /// <returns>New ImageData with filter applied.</returns>
    ImageData Apply(ImageData source, CancellationToken cancellationToken = default, IProgress<int>? progress = null);
}
