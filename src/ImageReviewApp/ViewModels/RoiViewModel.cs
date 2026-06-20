using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ImageReviewApp.Core.Interfaces;
using ImageReviewApp.Core.Models;

namespace ImageReviewApp.ViewModels;

/// <summary>
/// ViewModel for ROI (Region of Interest) selection and statistics.
/// </summary>
public partial class RoiViewModel : ObservableObject
{
    private readonly IStatisticsService _statisticsService;

    [ObservableProperty]
    private bool _isSelecting;

    [ObservableProperty]
    private RoiSelection? _currentRoi;

    [ObservableProperty]
    private RoiStatistics? _roiStatistics;

    // ROI bounds
    [ObservableProperty]
    private int _roiX;

    [ObservableProperty]
    private int _roiY;

    [ObservableProperty]
    private int _roiWidth;

    [ObservableProperty]
    private int _roiHeight;

    public bool HasRoi => CurrentRoi != null;

    public RoiViewModel(IStatisticsService statisticsService)
    {
        _statisticsService = statisticsService;
    }

    public void SetRoi(int x, int y, int width, int height, ImageData imageData)
    {
        if (width <= 0 || height <= 0) return;

        CurrentRoi = new RoiSelection { X = x, Y = y, Width = width, Height = height };
        var clampedRoi = CurrentRoi.ClampToImage(imageData.Width, imageData.Height);

        RoiX = clampedRoi.X;
        RoiY = clampedRoi.Y;
        RoiWidth = clampedRoi.Width;
        RoiHeight = clampedRoi.Height;

        CurrentRoi = clampedRoi;
        ComputeRoiStatistics(imageData);
        OnPropertyChanged(nameof(HasRoi));
    }

    public void ComputeRoiStatistics(ImageData imageData)
    {
        if (CurrentRoi == null) return;
        RoiStatistics = _statisticsService.ComputeRoiStatistics(imageData, CurrentRoi);
    }

    [RelayCommand]
    private void ClearRoi()
    {
        CurrentRoi = null;
        RoiStatistics = null;
        RoiX = 0;
        RoiY = 0;
        RoiWidth = 0;
        RoiHeight = 0;
        OnPropertyChanged(nameof(HasRoi));
    }

    [RelayCommand]
    private void StartSelection()
    {
        IsSelecting = true;
    }
}
