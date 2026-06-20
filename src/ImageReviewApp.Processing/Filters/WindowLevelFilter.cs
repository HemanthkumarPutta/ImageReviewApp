using ImageReviewApp.Core.Models;

namespace ImageReviewApp.Processing.Filters;

/// <summary>
/// Window/Level filter for brightness and contrast adjustment.
/// Maps a range of 16-bit values to the full 16-bit output range.
/// </summary>
public class WindowLevelFilter : FilterBase
{
    public override string Name => "Window/Level";
    public override string Description => "Adjusts brightness and contrast by mapping a window of intensities";

    /// <summary>
    /// Width of the intensity window (contrast control).
    /// </summary>
    public double WindowWidth { get; set; } = 65535;

    /// <summary>
    /// Center of the intensity window (brightness control).
    /// </summary>
    public double WindowCenter { get; set; } = 32767;

    public override ImageData Apply(ImageData source, CancellationToken cancellationToken = default, IProgress<int>? progress = null)
    {
        if (source == null)
            throw new ArgumentNullException(nameof(source));

        var output = CreateOutputImage(source);
        var pixels = output.Pixels;

        double minValue = WindowCenter - WindowWidth / 2;
        double maxValue = WindowCenter + WindowWidth / 2;
        double range = maxValue - minValue;

        if (range <= 0) range = 1;

        int totalPixels = pixels.Length;
        int lastReportedProgress = 0;

        for (int i = 0; i < totalPixels; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            double value = source.Pixels[i];

            if (value <= minValue)
                pixels[i] = 0;
            else if (value >= maxValue)
                pixels[i] = 65535;
            else
                pixels[i] = (ushort)(((value - minValue) / range) * 65535);

            // Report progress every 1%
            int currentProgress = (int)((i * 100L) / totalPixels);
            if (currentProgress > lastReportedProgress)
            {
                ReportProgress(progress, currentProgress);
                lastReportedProgress = currentProgress;
            }
        }

        ReportProgress(progress, 100);
        return output;
    }
}
