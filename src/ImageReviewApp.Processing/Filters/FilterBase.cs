using ImageReviewApp.Core.Models;

namespace ImageReviewApp.Processing.Filters;

/// <summary>
/// Base class for image filters providing common functionality.
/// </summary>
public abstract class FilterBase : IImageFilter
{
    public abstract string Name { get; }
    public abstract string Description { get; }

    public abstract ImageData Apply(ImageData source, CancellationToken cancellationToken = default, IProgress<int>? progress = null);

    /// <summary>
    /// Reports progress if a progress reporter is available.
    /// </summary>
    protected void ReportProgress(IProgress<int>? progress, int percentComplete)
    {
        progress?.Report(Math.Clamp(percentComplete, 0, 100));
    }

    /// <summary>
    /// Creates a copy of the source image for processing.
    /// </summary>
    protected ImageData CreateOutputImage(ImageData source)
    {
        return source.Clone();
    }

    /// <summary>
    /// Clamps a value to valid 16-bit range.
    /// </summary>
    protected static ushort ClampToUshort(double value)
    {
        return (ushort)Math.Clamp(value, 0, 65535);
    }

    protected static ushort ClampToUshort(int value)
    {
        return (ushort)Math.Clamp(value, 0, 65535);
    }
}
