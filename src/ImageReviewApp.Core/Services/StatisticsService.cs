using ImageReviewApp.Core.Interfaces;
using ImageReviewApp.Core.Models;

namespace ImageReviewApp.Core.Services;

/// <summary>
/// Implementation of statistics computation service.
/// </summary>
public class StatisticsService : IStatisticsService
{
    public ImageMetadata ComputeStatistics(ImageData imageData, string filePath)
    {
        if (imageData == null)
            throw new ArgumentNullException(nameof(imageData));

        var pixels = imageData.Pixels;
        
        // Compute min, max, sum in single pass for efficiency
        ushort min = ushort.MaxValue;
        ushort max = ushort.MinValue;
        double sum = 0;

        for (int i = 0; i < pixels.Length; i++)
        {
            ushort value = pixels[i];
            if (value < min) min = value;
            if (value > max) max = value;
            sum += value;
        }

        double mean = sum / pixels.Length;

        // Compute standard deviation in second pass
        double sumSquaredDiff = 0;
        for (int i = 0; i < pixels.Length; i++)
        {
            double diff = pixels[i] - mean;
            sumSquaredDiff += diff * diff;
        }
        double stdDev = Math.Sqrt(sumSquaredDiff / pixels.Length);

        // Get file info
        var fileInfo = new FileInfo(filePath);

        return new ImageMetadata
        {
            FilePath = filePath,
            FileName = fileInfo.Name,
            Width = imageData.Width,
            Height = imageData.Height,
            BitDepth = 16,
            MinIntensity = min,
            MaxIntensity = max,
            MeanIntensity = mean,
            StandardDeviation = stdDev,
            FileSizeBytes = fileInfo.Exists ? fileInfo.Length : 0
        };
    }

    public RoiStatistics ComputeRoiStatistics(ImageData imageData, RoiSelection roi)
    {
        if (imageData == null)
            throw new ArgumentNullException(nameof(imageData));
        if (roi == null)
            throw new ArgumentNullException(nameof(roi));

        // Clamp ROI to image bounds
        var clampedRoi = roi.ClampToImage(imageData.Width, imageData.Height);
        
        if (!clampedRoi.IsValid)
        {
            return new RoiStatistics
            {
                Region = clampedRoi,
                PixelCount = 0
            };
        }

        ushort min = ushort.MaxValue;
        ushort max = ushort.MinValue;
        double sum = 0;
        int count = 0;

        // Extract pixels from ROI
        for (int y = clampedRoi.Y; y < clampedRoi.Y + clampedRoi.Height; y++)
        {
            for (int x = clampedRoi.X; x < clampedRoi.X + clampedRoi.Width; x++)
            {
                ushort value = imageData.GetPixel(x, y);
                if (value < min) min = value;
                if (value > max) max = value;
                sum += value;
                count++;
            }
        }

        double mean = count > 0 ? sum / count : 0;

        // Compute standard deviation
        double sumSquaredDiff = 0;
        for (int y = clampedRoi.Y; y < clampedRoi.Y + clampedRoi.Height; y++)
        {
            for (int x = clampedRoi.X; x < clampedRoi.X + clampedRoi.Width; x++)
            {
                double diff = imageData.GetPixel(x, y) - mean;
                sumSquaredDiff += diff * diff;
            }
        }
        double stdDev = count > 0 ? Math.Sqrt(sumSquaredDiff / count) : 0;

        return new RoiStatistics
        {
            MinIntensity = count > 0 ? min : (ushort)0,
            MaxIntensity = count > 0 ? max : (ushort)0,
            MeanIntensity = mean,
            StandardDeviation = stdDev,
            PixelCount = count,
            Region = clampedRoi
        };
    }

    public int[] ComputeHistogram(ImageData imageData, int binCount = 256)
    {
        if (imageData == null)
            throw new ArgumentNullException(nameof(imageData));
        if (binCount <= 0)
            throw new ArgumentException("Bin count must be positive", nameof(binCount));

        int[] histogram = new int[binCount];
        
        // Map 16-bit values (0-65535) to bins (0 to binCount-1)
        double scaleFactor = (double)(binCount - 1) / 65535.0;

        foreach (ushort pixel in imageData.Pixels)
        {
            int bin = (int)(pixel * scaleFactor);
            bin = Math.Clamp(bin, 0, binCount - 1);
            histogram[bin]++;
        }

        return histogram;
    }
}
