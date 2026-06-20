namespace ImageReviewApp.Core.Models;

/// <summary>
/// Statistics computed for a Region of Interest.
/// </summary>
public class RoiStatistics
{
    public ushort MinIntensity { get; init; }
    public ushort MaxIntensity { get; init; }
    public double MeanIntensity { get; init; }
    public double StandardDeviation { get; init; }
    public int PixelCount { get; init; }
    public RoiSelection Region { get; init; } = null!;
}
