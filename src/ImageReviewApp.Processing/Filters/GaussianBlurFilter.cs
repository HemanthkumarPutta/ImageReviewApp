using ImageReviewApp.Core.Models;

namespace ImageReviewApp.Processing.Filters;

/// <summary>
/// Gaussian blur filter for image smoothing/denoising.
/// Uses a separable convolution for efficiency.
/// </summary>
public class GaussianBlurFilter : FilterBase
{
    public override string Name => "Gaussian Blur";
    public override string Description => "Smooths the image using Gaussian convolution";

    /// <summary>
    /// Kernel size (must be odd: 3, 5, 7, etc.)
    /// </summary>
    public int KernelSize { get; set; } = 3;

    /// <summary>
    /// Standard deviation. If 0, calculated from kernel size.
    /// </summary>
    public double Sigma { get; set; } = 0;

    public override ImageData Apply(ImageData source, CancellationToken cancellationToken = default, IProgress<int>? progress = null)
    {
        if (source == null)
            throw new ArgumentNullException(nameof(source));

        // Ensure odd kernel size
        if (KernelSize % 2 == 0)
            KernelSize++;

        if (KernelSize < 3)
            KernelSize = 3;

        // Calculate sigma if not provided
        double sigma = Sigma > 0 ? Sigma : (KernelSize - 1) / 6.0;

        // Generate 1D Gaussian kernel
        double[] kernel = GenerateGaussianKernel(KernelSize, sigma);

        int width = source.Width;
        int height = source.Height;
        int radius = KernelSize / 2;

        // Temporary buffer for horizontal pass
        double[] temp = new double[width * height];

        // Horizontal pass
        ReportProgress(progress, 0);
        for (int y = 0; y < height; y++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            for (int x = 0; x < width; x++)
            {
                double sum = 0;
                double weightSum = 0;

                for (int k = -radius; k <= radius; k++)
                {
                    int px = Math.Clamp(x + k, 0, width - 1);
                    double weight = kernel[k + radius];
                    sum += source.Pixels[y * width + px] * weight;
                    weightSum += weight;
                }

                temp[y * width + x] = sum / weightSum;
            }

            ReportProgress(progress, (y * 50) / height);
        }

        // Vertical pass
        var output = new ushort[width * height];
        for (int y = 0; y < height; y++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            for (int x = 0; x < width; x++)
            {
                double sum = 0;
                double weightSum = 0;

                for (int k = -radius; k <= radius; k++)
                {
                    int py = Math.Clamp(y + k, 0, height - 1);
                    double weight = kernel[k + radius];
                    sum += temp[py * width + x] * weight;
                    weightSum += weight;
                }

                output[y * width + x] = ClampToUshort(sum / weightSum);
            }

            ReportProgress(progress, 50 + (y * 50) / height);
        }

        ReportProgress(progress, 100);
        return new ImageData(output, width, height);
    }

    private static double[] GenerateGaussianKernel(int size, double sigma)
    {
        double[] kernel = new double[size];
        int radius = size / 2;
        double sum = 0;
        double twoSigmaSquared = 2 * sigma * sigma;

        for (int i = 0; i < size; i++)
        {
            int x = i - radius;
            kernel[i] = Math.Exp(-(x * x) / twoSigmaSquared);
            sum += kernel[i];
        }

        // Normalize
        for (int i = 0; i < size; i++)
        {
            kernel[i] /= sum;
        }

        return kernel;
    }
}
