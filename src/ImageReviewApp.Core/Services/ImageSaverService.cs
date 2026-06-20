using BitMiracle.LibTiff.Classic;
using ImageReviewApp.Core.Interfaces;
using ImageReviewApp.Core.Models;
using System.Drawing;
using System.Drawing.Imaging;

namespace ImageReviewApp.Core.Services;

/// <summary>
/// Service for saving images to various formats.
/// </summary>
public class ImageSaverService : IImageSaverService
{
    public async Task SaveAsPngAsync(ImageData imageData, string filePath, CancellationToken cancellationToken = default)
    {
        if (imageData == null)
            throw new ArgumentNullException(nameof(imageData));
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("File path cannot be null or empty", nameof(filePath));

        await Task.Run(() =>
        {
            // Convert to 8-bit grayscale PNG using System.Drawing
            using var bitmap = new Bitmap(imageData.Width, imageData.Height, PixelFormat.Format8bppIndexed);

            // Create grayscale palette
            var palette = bitmap.Palette;
            for (int i = 0; i < 256; i++)
            {
                palette.Entries[i] = Color.FromArgb(i, i, i);
            }
            bitmap.Palette = palette;

            // Lock bits for fast access
            var bmpData = bitmap.LockBits(
                new Rectangle(0, 0, imageData.Width, imageData.Height),
                ImageLockMode.WriteOnly,
                bitmap.PixelFormat);

            try
            {
                unsafe
                {
                    byte* ptr = (byte*)bmpData.Scan0;
                    for (int y = 0; y < imageData.Height; y++)
                    {
                        for (int x = 0; x < imageData.Width; x++)
                        {
                            // Convert 16-bit to 8-bit
                            ushort pixel16 = imageData.GetPixel(x, y);
                            byte pixel8 = (byte)(pixel16 >> 8);
                            ptr[y * bmpData.Stride + x] = pixel8;
                        }
                    }
                }
            }
            finally
            {
                bitmap.UnlockBits(bmpData);
            }

            bitmap.Save(filePath, ImageFormat.Png);
        }, cancellationToken);
    }

    public async Task SaveAsTiffAsync(ImageData imageData, string filePath, CancellationToken cancellationToken = default)
    {
        if (imageData == null)
            throw new ArgumentNullException(nameof(imageData));
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("File path cannot be null or empty", nameof(filePath));

        await Task.Run(() =>
        {
            using var tiff = Tiff.Open(filePath, "w");
            
            if (tiff == null)
                throw new InvalidOperationException($"Failed to create TIFF file: {filePath}");

            tiff.SetField(TiffTag.IMAGEWIDTH, imageData.Width);
            tiff.SetField(TiffTag.IMAGELENGTH, imageData.Height);
            tiff.SetField(TiffTag.SAMPLESPERPIXEL, 1);
            tiff.SetField(TiffTag.BITSPERSAMPLE, 16);
            tiff.SetField(TiffTag.PHOTOMETRIC, Photometric.MINISBLACK);
            tiff.SetField(TiffTag.PLANARCONFIG, PlanarConfig.CONTIG);
            tiff.SetField(TiffTag.ROWSPERSTRIP, imageData.Height);
            tiff.SetField(TiffTag.COMPRESSION, Compression.NONE);

            byte[] scanline = new byte[imageData.Width * 2]; // 2 bytes per 16-bit pixel

            for (int y = 0; y < imageData.Height; y++)
            {
                for (int x = 0; x < imageData.Width; x++)
                {
                    ushort pixel = imageData.GetPixel(x, y);
                    int byteIndex = x * 2;
                    // Little-endian
                    scanline[byteIndex] = (byte)(pixel & 0xFF);
                    scanline[byteIndex + 1] = (byte)(pixel >> 8);
                }
                tiff.WriteScanline(scanline, y);
            }
        }, cancellationToken);
    }
}
