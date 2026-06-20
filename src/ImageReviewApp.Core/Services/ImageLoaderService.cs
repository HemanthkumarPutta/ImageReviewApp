using BitMiracle.LibTiff.Classic;
using ImageReviewApp.Core.Interfaces;
using ImageReviewApp.Core.Models;

namespace ImageReviewApp.Core.Services;

/// <summary>
/// Service for loading 16-bit TIFF images using LibTiff.NET.
/// </summary>
public class ImageLoaderService : IImageLoaderService
{
    private readonly IStatisticsService _statisticsService;
    private static readonly string[] _supportedExtensions = { ".tif", ".tiff" };

    public IReadOnlyList<string> SupportedExtensions => _supportedExtensions;

    public ImageLoaderService(IStatisticsService statisticsService)
    {
        _statisticsService = statisticsService ?? throw new ArgumentNullException(nameof(statisticsService));
    }

    public bool IsFormatSupported(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            return false;

        string extension = Path.GetExtension(filePath).ToLowerInvariant();
        return _supportedExtensions.Contains(extension);
    }

    public async Task<(ImageData Data, ImageMetadata Metadata)> LoadImageAsync(
        string filePath,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("File path cannot be null or empty", nameof(filePath));

        if (!File.Exists(filePath))
            throw new FileNotFoundException("Image file not found", filePath);

        if (!IsFormatSupported(filePath))
            throw new NotSupportedException($"File format not supported. Supported formats: {string.Join(", ", _supportedExtensions)}");

        return await Task.Run(() => LoadImageInternal(filePath), cancellationToken);
    }

    private (ImageData Data, ImageMetadata Metadata) LoadImageInternal(string filePath)
    {
        using var tiff = Tiff.Open(filePath, "r");
        
        if (tiff == null)
            throw new InvalidOperationException($"Failed to open TIFF file: {filePath}");

        // Get image dimensions
        var widthField = tiff.GetField(TiffTag.IMAGEWIDTH);
        var heightField = tiff.GetField(TiffTag.IMAGELENGTH);
        
        if (widthField == null || heightField == null)
            throw new InvalidOperationException("Failed to read image dimensions from TIFF file");

        int width = widthField[0].ToInt();
        int height = heightField[0].ToInt();
        
        // Get bits per sample (should be 16 for 16-bit images)
        var bpsField = tiff.GetField(TiffTag.BITSPERSAMPLE);
        int bitsPerSample = bpsField != null ? bpsField[0].ToInt() : 8;

        // Validate grayscale
        var sppField = tiff.GetField(TiffTag.SAMPLESPERPIXEL);
        int samplesPerPixel = sppField != null ? sppField[0].ToInt() : 1;

        if (samplesPerPixel != 1)
            throw new NotSupportedException($"Only grayscale images supported. This image has {samplesPerPixel} samples per pixel.");

        ushort[] pixels = new ushort[width * height];

        if (bitsPerSample == 16)
        {
            // Read 16-bit data
            byte[] scanline = new byte[tiff.ScanlineSize()];
            
            for (int y = 0; y < height; y++)
            {
                tiff.ReadScanline(scanline, y);
                
                for (int x = 0; x < width; x++)
                {
                    // Little-endian: low byte first, then high byte
                    int byteIndex = x * 2;
                    pixels[y * width + x] = (ushort)(scanline[byteIndex] | (scanline[byteIndex + 1] << 8));
                }
            }
        }
        else if (bitsPerSample == 8)
        {
            // Read 8-bit data and scale to 16-bit
            byte[] scanline = new byte[tiff.ScanlineSize()];
            
            for (int y = 0; y < height; y++)
            {
                tiff.ReadScanline(scanline, y);
                
                for (int x = 0; x < width; x++)
                {
                    // Scale 8-bit (0-255) to 16-bit (0-65535)
                    pixels[y * width + x] = (ushort)(scanline[x] * 257);
                }
            }
        }
        else
        {
            throw new NotSupportedException($"Unsupported bit depth: {bitsPerSample}. Only 8-bit and 16-bit supported.");
        }

        var imageData = new ImageData(pixels, width, height);
        var metadata = _statisticsService.ComputeStatistics(imageData, filePath);

        return (imageData, metadata);
    }
}
