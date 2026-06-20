using ImageReviewApp.Core.Models;

namespace ImageReviewApp.Processing.Filters;

/// <summary>
/// Gamma correction filter for non-linear brightness adjustment.
/// Gamma &lt; 1 brightens the image, Gamma &gt; 1 darkens it.
/// </summary>
public class GammaFilter : FilterBase
{
    public override string Name => "Gamma Correction";
    public override string Description => "Applies non-linear gamma correction (< 1 brightens, > 1 darkens)";

    /// <summary>
    /// Gamma value. Range typically 0.1 to 5.0. Default is 1.0 (no change).
    /// </summary>
    public double Gamma { get; set; } = 1.0;

    public override ImageData Apply(ImageData source, CancellationToken cancellationToken = default, IProgress<int>? progress = null)
    {
        if (source == null)
            throw new ArgumentNullException(nameof(source));

        if (Gamma <= 0)
            throw new ArgumentException("Gamma must be positive", nameof(Gamma));

        var output = CreateOutputImage(source);
        var pixels = output.Pixels;

        // Pre-compute lookup table for performance
        ushort[] lut = new ushort[65536];
        double inverseGamma = 1.0 / Gamma;

        for (int i = 0; i < 65536; i++)
        {
            double normalized = i / 65535.0;
            double corrected = Math.Pow(normalized, inverseGamma);
            lut[i] = ClampToUshort(corrected * 65535);
        }

        int totalPixels = pixels.Length;
        int lastReportedProgress = 0;

        for (int i = 0; i < totalPixels; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            pixels[i] = lut[source.Pixels[i]];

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
