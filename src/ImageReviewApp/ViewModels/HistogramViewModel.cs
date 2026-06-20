using CommunityToolkit.Mvvm.ComponentModel;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;

namespace ImageReviewApp.ViewModels;

/// <summary>
/// ViewModel for the histogram display.
/// </summary>
public partial class HistogramViewModel : ObservableObject
{
    [ObservableProperty]
    private ISeries[] _histogramSeries = Array.Empty<ISeries>();

    [ObservableProperty]
    private Axis[] _xAxes;

    [ObservableProperty]
    private Axis[] _yAxes;

    public bool HasNoHistogram => HistogramSeries.Length == 0;

    public HistogramViewModel()
    {
        _xAxes = new Axis[]
        {
            new Axis
            {
                IsVisible = false,
                ShowSeparatorLines = false
            }
        };

        _yAxes = new Axis[]
        {
            new Axis
            {
                IsVisible = false,
                ShowSeparatorLines = false
            }
        };
    }

    public void UpdateHistogram(int[]? histogramData)
    {
        if (histogramData == null || histogramData.Length == 0)
        {
            HistogramSeries = Array.Empty<ISeries>();
            OnPropertyChanged(nameof(HasNoHistogram));
            return;
        }

        // Convert to double array for LiveCharts
        var values = histogramData.Select(v => (double)v).ToArray();

        HistogramSeries = new ISeries[]
        {
            new ColumnSeries<double>
            {
                Values = values,
                Fill = new SolidColorPaint(new SKColor(30, 136, 229, 200)), // Blue with transparency
                Stroke = null,
                Padding = 0,
                MaxBarWidth = double.MaxValue
            }
        };

        OnPropertyChanged(nameof(HasNoHistogram));
    }
}
