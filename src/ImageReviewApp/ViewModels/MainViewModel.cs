using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ImageReviewApp.Core.Interfaces;
using ImageReviewApp.Core.Models;
using ImageReviewApp.Processing.Filters;
using Microsoft.Win32;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using CoreImageMetadata = ImageReviewApp.Core.Models.ImageMetadata;

namespace ImageReviewApp.ViewModels;

/// <summary>
/// Main ViewModel for the Image Review Application.
/// </summary>
public partial class MainViewModel : ViewModelBase
{
    private readonly IImageLoaderService _imageLoaderService;
    private readonly IImageSaverService _imageSaverService;
    private readonly IStatisticsService _statisticsService;
    private readonly List<IImageFilter> _filters;

    private CancellationTokenSource? _cts;

    // Histogram
    [ObservableProperty]
    private ISeries[] _histogramSeries = Array.Empty<ISeries>();

    [ObservableProperty]
    private Axis[] _histogramXAxes = new Axis[] { new Axis { IsVisible = false, ShowSeparatorLines = false } };

    [ObservableProperty]
    private Axis[] _histogramYAxes = new Axis[] { new Axis { IsVisible = false, ShowSeparatorLines = false } };

    // ROI Selection
    [ObservableProperty]
    private bool _isRoiSelectionMode;

    [ObservableProperty]
    private RoiSelection? _currentRoi;

    [ObservableProperty]
    private RoiStatistics? _roiStatistics;

    // Image Data
    [ObservableProperty]
    private ImageData? _originalImageData;

    [ObservableProperty]
    private ImageData? _processedImageData;

    [ObservableProperty]
    private CoreImageMetadata? _imageMetadata;

    // Display Images
    [ObservableProperty]
    private BitmapSource? _originalDisplayImage;

    [ObservableProperty]
    private BitmapSource? _processedDisplayImage;

    // Window/Level parameters for display
    [ObservableProperty]
    private double _windowWidth = 65535;

    [ObservableProperty]
    private double _windowCenter = 32767;

    // Filter parameters
    [ObservableProperty]
    private double _gammaValue = 1.0;

    [ObservableProperty]
    private int _gaussianKernelSize = 3;

    [ObservableProperty]
    private int _medianKernelSize = 3;

    // Progress
    [ObservableProperty]
    private int _progressValue;

    // Histogram data
    [ObservableProperty]
    private int[]? _histogramData;

    // View mode
    [ObservableProperty]
    private bool _showSideBySide = true;

    // Selected filter
    [ObservableProperty]
    private IImageFilter? _selectedFilter;

    public IReadOnlyList<IImageFilter> AvailableFilters => _filters;

    public bool HasImage => OriginalImageData != null;
    public bool HasRoi => CurrentRoi != null;

    public MainViewModel(
        IImageLoaderService imageLoaderService,
        IImageSaverService imageSaverService,
        IStatisticsService statisticsService,
        IEnumerable<IImageFilter> filters)
    {
        _imageLoaderService = imageLoaderService;
        _imageSaverService = imageSaverService;
        _statisticsService = statisticsService;
        _filters = filters.ToList();
    }

    partial void OnWindowWidthChanged(double value) => UpdateDisplayImages();
    partial void OnWindowCenterChanged(double value) => UpdateDisplayImages();

    partial void OnOriginalImageDataChanged(ImageData? value)
    {
        OnPropertyChanged(nameof(HasImage));
        NotifyCommandsCanExecuteChanged();
        if (value != null)
        {
            ProcessedImageData = value.Clone();
            UpdateDisplayImages();
            HistogramData = _statisticsService.ComputeHistogram(value);
            UpdateHistogramChart();
        }
    }

    partial void OnProcessedImageDataChanged(ImageData? value)
    {
        UpdateDisplayImages();
        NotifyCommandsCanExecuteChanged();
        if (value != null)
        {
            HistogramData = _statisticsService.ComputeHistogram(value);
            UpdateHistogramChart();
        }
    }

    /// <summary>
    /// Override IsBusy to notify commands when busy state changes.
    /// </summary>
    public new bool IsBusy
    {
        get => base.IsBusy;
        set
        {
            if (base.IsBusy != value)
            {
                base.IsBusy = value;
                NotifyCommandsCanExecuteChanged();
            }
        }
    }

    private void NotifyCommandsCanExecuteChanged()
    {
        LoadImageCommand.NotifyCanExecuteChanged();
        SaveAsPngCommand.NotifyCanExecuteChanged();
        SaveAsTiffCommand.NotifyCanExecuteChanged();
        ResetCommand.NotifyCanExecuteChanged();
        ApplyFilterCommand.NotifyCanExecuteChanged();
        ApplyGammaCommand.NotifyCanExecuteChanged();
        ApplyGaussianBlurCommand.NotifyCanExecuteChanged();
        ApplyMedianFilterCommand.NotifyCanExecuteChanged();
    }

    partial void OnCurrentRoiChanged(RoiSelection? value)
    {
        OnPropertyChanged(nameof(HasRoi));
        ClearRoiCommand.NotifyCanExecuteChanged();
        if (value != null && ProcessedImageData != null)
        {
            RoiStatistics = _statisticsService.ComputeRoiStatistics(ProcessedImageData, value);
        }
        else
        {
            RoiStatistics = null;
        }
    }

    private void UpdateHistogramChart()
    {
        if (HistogramData == null || HistogramData.Length == 0)
        {
            HistogramSeries = Array.Empty<ISeries>();
            return;
        }

        var values = HistogramData.Select(v => (double)v).ToArray();

        HistogramSeries = new ISeries[]
        {
            new ColumnSeries<double>
            {
                Values = values,
                Fill = new SolidColorPaint(new SKColor(30, 136, 229, 200)),
                Stroke = null,
                Padding = 0,
                MaxBarWidth = double.MaxValue
            }
        };
    }

    [RelayCommand(CanExecute = nameof(CanLoadImage))]
    private async Task LoadImageAsync()
    {
        var dialog = new OpenFileDialog
        {
            Filter = "TIFF Images (*.tif;*.tiff)|*.tif;*.tiff|All Files (*.*)|*.*",
            Title = "Open 16-bit Grayscale TIFF Image"
        };

        if (dialog.ShowDialog() != true)
            return;

        await LoadImageFromPathAsync(dialog.FileName);
    }

    private bool CanLoadImage() => !IsBusy;

    public async Task LoadImageFromPathAsync(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            return;

        try
        {
            IsBusy = true;
            StatusMessage = "Loading image...";
            _cts = new CancellationTokenSource();

            var (data, metadata) = await _imageLoaderService.LoadImageAsync(filePath, _cts.Token);

            OriginalImageData = data;
            ImageMetadata = metadata;

            // Set initial window/level based on image statistics
            WindowCenter = (metadata.MinIntensity + metadata.MaxIntensity) / 2.0;
            WindowWidth = metadata.MaxIntensity - metadata.MinIntensity;

            StatusMessage = $"Loaded: {metadata.FileName} ({metadata.Width}x{metadata.Height}, {metadata.BitDepth}-bit)";
        }
        catch (OperationCanceledException)
        {
            StatusMessage = "Load cancelled";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
            MessageBox.Show($"Failed to load image: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            IsBusy = false;
            _cts?.Dispose();
            _cts = null;
        }
    }

    [RelayCommand(CanExecute = nameof(CanSaveImage))]
    private async Task SaveAsPngAsync()
    {
        if (ProcessedImageData == null) return;

        var dialog = new SaveFileDialog
        {
            Filter = "PNG Image (*.png)|*.png",
            Title = "Save Processed Image as PNG",
            FileName = Path.GetFileNameWithoutExtension(ImageMetadata?.FileName ?? "image") + "_processed.png"
        };

        if (dialog.ShowDialog() != true)
            return;

        try
        {
            IsBusy = true;
            StatusMessage = "Saving PNG...";
            _cts = new CancellationTokenSource();

            await _imageSaverService.SaveAsPngAsync(ProcessedImageData, dialog.FileName, _cts.Token);

            StatusMessage = $"Saved: {Path.GetFileName(dialog.FileName)}";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Save error: {ex.Message}";
            MessageBox.Show($"Failed to save image: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            IsBusy = false;
            _cts?.Dispose();
            _cts = null;
        }
    }

    [RelayCommand(CanExecute = nameof(CanSaveImage))]
    private async Task SaveAsTiffAsync()
    {
        if (ProcessedImageData == null) return;

        var dialog = new SaveFileDialog
        {
            Filter = "TIFF Image (*.tiff)|*.tiff",
            Title = "Save Processed Image as 16-bit TIFF",
            FileName = Path.GetFileNameWithoutExtension(ImageMetadata?.FileName ?? "image") + "_processed.tiff"
        };

        if (dialog.ShowDialog() != true)
            return;

        try
        {
            IsBusy = true;
            StatusMessage = "Saving TIFF...";
            _cts = new CancellationTokenSource();

            await _imageSaverService.SaveAsTiffAsync(ProcessedImageData, dialog.FileName, _cts.Token);

            StatusMessage = $"Saved: {Path.GetFileName(dialog.FileName)}";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Save error: {ex.Message}";
            MessageBox.Show($"Failed to save image: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            IsBusy = false;
            _cts?.Dispose();
            _cts = null;
        }
    }

    private bool CanSaveImage() => !IsBusy && ProcessedImageData != null;

    [RelayCommand(CanExecute = nameof(CanApplyFilter))]
    private async Task ApplyFilterAsync(IImageFilter filter)
    {
        if (OriginalImageData == null) return;

        try
        {
            IsBusy = true;
            StatusMessage = $"Applying {filter.Name}...";
            ProgressValue = 0;
            _cts = new CancellationTokenSource();

            var progress = new Progress<int>(p => ProgressValue = p);

            // Apply filter on background thread
            var result = await Task.Run(() => 
                filter.Apply(OriginalImageData!, _cts.Token, progress), 
                _cts.Token);

            ProcessedImageData = result;
            HistogramData = _statisticsService.ComputeHistogram(result);

            StatusMessage = $"Applied: {filter.Name}";
        }
        catch (OperationCanceledException)
        {
            StatusMessage = "Filter cancelled";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Filter error: {ex.Message}";
            MessageBox.Show($"Failed to apply filter: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            IsBusy = false;
            ProgressValue = 0;
            _cts?.Dispose();
            _cts = null;
        }
    }

    private bool CanApplyFilter(IImageFilter? filter) => !IsBusy && OriginalImageData != null && filter != null;

    private bool CanApplyAnyFilter() => !IsBusy && OriginalImageData != null;

    [RelayCommand(CanExecute = nameof(CanApplyAnyFilter))]
    private async Task ApplyGammaAsync()
    {
        var filter = _filters.OfType<GammaFilter>().FirstOrDefault();
        if (filter != null)
        {
            filter.Gamma = GammaValue;
            await ApplyFilterAsync(filter);
        }
    }

    [RelayCommand(CanExecute = nameof(CanApplyAnyFilter))]
    private async Task ApplyGaussianBlurAsync()
    {
        var filter = _filters.OfType<GaussianBlurFilter>().FirstOrDefault();
        if (filter != null)
        {
            filter.KernelSize = GaussianKernelSize;
            await ApplyFilterAsync(filter);
        }
    }

    [RelayCommand(CanExecute = nameof(CanApplyAnyFilter))]
    private async Task ApplyMedianFilterAsync()
    {
        var filter = _filters.OfType<MedianFilter>().FirstOrDefault();
        if (filter != null)
        {
            filter.KernelSize = MedianKernelSize;
            await ApplyFilterAsync(filter);
        }
    }

    [RelayCommand(CanExecute = nameof(CanReset))]
    private void Reset()
    {
        if (OriginalImageData == null) return;

        ProcessedImageData = OriginalImageData.Clone();
        GammaValue = 1.0;
        
        if (ImageMetadata != null)
        {
            WindowCenter = (ImageMetadata.MinIntensity + ImageMetadata.MaxIntensity) / 2.0;
            WindowWidth = ImageMetadata.MaxIntensity - ImageMetadata.MinIntensity;
        }

        HistogramData = _statisticsService.ComputeHistogram(ProcessedImageData);
        StatusMessage = "Reset to original";
    }

    private bool CanReset() => !IsBusy && OriginalImageData != null;

    [RelayCommand]
    private void CancelOperation()
    {
        _cts?.Cancel();
        StatusMessage = "Cancelling...";
    }

    [RelayCommand]
    private void ToggleViewMode()
    {
        ShowSideBySide = !ShowSideBySide;
    }

    [RelayCommand]
    private void ToggleRoiSelection()
    {
        IsRoiSelectionMode = !IsRoiSelectionMode;
        if (!IsRoiSelectionMode)
        {
            StatusMessage = "ROI selection disabled";
        }
        else
        {
            StatusMessage = "Click and drag on the image to select ROI";
        }
    }

    [RelayCommand(CanExecute = nameof(HasRoi))]
    private void ClearRoi()
    {
        CurrentRoi = null;
        StatusMessage = "ROI cleared";
    }

    public void SetRoi(int x, int y, int width, int height)
    {
        if (ProcessedImageData == null || width <= 0 || height <= 0) return;

        var roi = new RoiSelection { X = x, Y = y, Width = width, Height = height };
        CurrentRoi = roi.ClampToImage(ProcessedImageData.Width, ProcessedImageData.Height);
        IsRoiSelectionMode = false;
        StatusMessage = $"ROI selected: {CurrentRoi.Width}x{CurrentRoi.Height} at ({CurrentRoi.X}, {CurrentRoi.Y})";
    }

    private void UpdateDisplayImages()
    {
        if (OriginalImageData != null && ImageMetadata != null)
        {
            // Original image uses fixed display parameters based on its own statistics
            // This keeps Original unchanged when Window/Level sliders change
            double origWindowCenter = (ImageMetadata.MinIntensity + ImageMetadata.MaxIntensity) / 2.0;
            double origWindowWidth = ImageMetadata.MaxIntensity - ImageMetadata.MinIntensity;
            if (origWindowWidth <= 0) origWindowWidth = 65535;
            OriginalDisplayImage = ConvertToBitmapSource(OriginalImageData, origWindowWidth, origWindowCenter);
        }

        if (ProcessedImageData != null)
        {
            // Processed image uses adjustable Window/Level parameters
            ProcessedDisplayImage = ConvertToBitmapSource(ProcessedImageData, WindowWidth, WindowCenter);
        }
    }

    /// <summary>
    /// Converts 16-bit image data to 8-bit BitmapSource for WPF display using Window/Level.
    /// </summary>
    private static BitmapSource ConvertToBitmapSource(ImageData imageData, double windowWidth, double windowCenter)
    {
        int width = imageData.Width;
        int height = imageData.Height;
        byte[] pixels8bit = new byte[width * height];

        double minValue = windowCenter - windowWidth / 2;
        double maxValue = windowCenter + windowWidth / 2;
        double range = maxValue - minValue;

        if (range <= 0) range = 1; // Prevent division by zero

        for (int i = 0; i < imageData.Pixels.Length; i++)
        {
            double value = imageData.Pixels[i];
            
            if (value <= minValue)
                pixels8bit[i] = 0;
            else if (value >= maxValue)
                pixels8bit[i] = 255;
            else
                pixels8bit[i] = (byte)(((value - minValue) / range) * 255);
        }

        return BitmapSource.Create(
            width, height,
            96, 96, // DPI
            PixelFormats.Gray8,
            null, // No palette for grayscale
            pixels8bit,
            width); // Stride = width for 8-bit grayscale
    }
}
