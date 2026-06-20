using ImageReviewApp.Core.Models;

namespace ImageReviewApp.Processing.Filters;

/// <summary>
/// Median filter for noise reduction while preserving edges.
/// Effective against salt-and-pepper noise.
/// </summary>
public class MedianFilter : FilterBase
{
    public override string Name => "Median Filter";
    public override string Description => "Removes noise while preserving edges using median of neighborhood";

    /// <summary>
    /// Kernel size (must be odd: 3, 5, 7, etc.)
    /// </summary>
    public int KernelSize { get; set; } = 3;

    public override ImageData Apply(ImageData source, CancellationToken cancellationToken = default, IProgress<int>? progress = null)
    {
        if (source == null)
            throw new ArgumentNullException(nameof(source));

        // Ensure odd kernel size
        if (KernelSize % 2 == 0)
            KernelSize++;

        if (KernelSize < 3)
            KernelSize = 3;

        int width = source.Width;
        int height = source.Height;
        int radius = KernelSize / 2;
        int kernelArea = KernelSize * KernelSize;
        int medianIndex = kernelArea / 2;

        var output = new ushort[width * height];
        ushort[] neighborhood = new ushort[kernelArea];

        for (int y = 0; y < height; y++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            for (int x = 0; x < width; x++)
            {
                int idx = 0;

                // Collect neighborhood values
                for (int ky = -radius; ky <= radius; ky++)
                {
                    for (int kx = -radius; kx <= radius; kx++)
                    {
                        int px = Math.Clamp(x + kx, 0, width - 1);
                        int py = Math.Clamp(y + ky, 0, height - 1);
                        neighborhood[idx++] = source.Pixels[py * width + px];
                    }
                }

                // Sort and get median
                Array.Sort(neighborhood);
                output[y * width + x] = neighborhood[medianIndex];
            }

            ReportProgress(progress, (y * 100) / height);
        }

        ReportProgress(progress, 100);
        return new ImageData(output, width, height);
    }
}
