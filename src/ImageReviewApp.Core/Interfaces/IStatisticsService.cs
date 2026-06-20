using ImageReviewApp.Core.Models;

namespace ImageReviewApp.Core.Interfaces;

/// <summary>
/// Service interface for computing image statistics.
/// </summary>
public interface IStatisticsService
{
    /// <summary>
    /// Computes statistics for the entire image.
    /// </summary>
    ImageMetadata ComputeStatistics(ImageData imageData, string filePath);

    /// <summary>
    /// Computes statistics for a specific region of interest.
    /// </summary>
    RoiStatistics ComputeRoiStatistics(ImageData imageData, RoiSelection roi);

    /// <summary>
    /// Computes histogram data (intensity distribution).
    /// </summary>
    /// <param name="imageData">Image to analyze.</param>
    /// <param name="binCount">Number of histogram bins (default 256 for display).</param>
    /// <returns>Array of counts per bin.</returns>
    int[] ComputeHistogram(ImageData imageData, int binCount = 256);
}
