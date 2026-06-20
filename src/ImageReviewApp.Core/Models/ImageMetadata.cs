namespace ImageReviewApp.Core.Models;

/// <summary>
/// Represents metadata and statistics for a loaded image.
/// </summary>
public class ImageMetadata
{
    /// <summary>
    /// Original file path of the loaded image.
    /// </summary>
    public string FilePath { get; init; } = string.Empty;

    /// <summary>
    /// File name without path.
    /// </summary>
    public string FileName { get; init; } = string.Empty;

    /// <summary>
    /// Image width in pixels.
    /// </summary>
    public int Width { get; init; }

    /// <summary>
    /// Image height in pixels.
    /// </summary>
    public int Height { get; init; }

    /// <summary>
    /// Bits per pixel (typically 16 for our use case).
    /// </summary>
    public int BitDepth { get; init; }

    /// <summary>
    /// Minimum pixel intensity value in the image.
    /// </summary>
    public ushort MinIntensity { get; init; }

    /// <summary>
    /// Maximum pixel intensity value in the image.
    /// </summary>
    public ushort MaxIntensity { get; init; }

    /// <summary>
    /// Mean (average) pixel intensity value.
    /// </summary>
    public double MeanIntensity { get; init; }

    /// <summary>
    /// Standard deviation of pixel intensities.
    /// </summary>
    public double StandardDeviation { get; init; }

    /// <summary>
    /// File size in bytes.
    /// </summary>
    public long FileSizeBytes { get; init; }

    /// <summary>
    /// Formatted file size string (e.g., "2.5 MB").
    /// </summary>
    public string FileSizeFormatted => FormatFileSize(FileSizeBytes);

    private static string FormatFileSize(long bytes)
    {
        string[] sizes = { "B", "KB", "MB", "GB" };
        double len = bytes;
        int order = 0;
        while (len >= 1024 && order < sizes.Length - 1)
        {
            order++;
            len /= 1024;
        }
        return $"{len:0.##} {sizes[order]}";
    }
}
