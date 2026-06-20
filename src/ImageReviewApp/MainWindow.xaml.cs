using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Shapes;
using ImageReviewApp.ViewModels;

namespace ImageReviewApp;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private Point _roiStartPoint;
    private bool _isDrawingRoi;
    private Image? _currentImage;
    private Rectangle? _activeSelectionRect;

    public MainWindow()
    {
        InitializeComponent();
    }

    private MainViewModel? ViewModel => DataContext as MainViewModel;

    private Rectangle GetSelectionRectForImage(Image image)
    {
        if (image == SideBySideImage)
            return SideBySideSelectionRect;
        return SelectionRectangle;
    }

    private void ProcessedImage_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (ViewModel?.IsRoiSelectionMode != true) return;

        var image = sender as Image;
        if (image == null) return;

        _isDrawingRoi = true;
        _currentImage = image;
        _roiStartPoint = e.GetPosition(image);
        _activeSelectionRect = GetSelectionRectForImage(image);
        image.CaptureMouse();

        // Show and position selection rectangle
        _activeSelectionRect.Visibility = Visibility.Visible;
        Canvas.SetLeft(_activeSelectionRect, _roiStartPoint.X);
        Canvas.SetTop(_activeSelectionRect, _roiStartPoint.Y);
        _activeSelectionRect.Width = 0;
        _activeSelectionRect.Height = 0;
    }

    private void ProcessedImage_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (!_isDrawingRoi) return;

        var image = sender as Image;
        if (image == null) return;

        image.ReleaseMouseCapture();
        _isDrawingRoi = false;
        _currentImage = null;

        // Hide selection rectangle
        if (_activeSelectionRect != null)
        {
            _activeSelectionRect.Visibility = Visibility.Collapsed;
            _activeSelectionRect = null;
        }

        var endPoint = e.GetPosition(image);
        
        var imageSource = image.Source as System.Windows.Media.Imaging.BitmapSource;
        if (imageSource == null || ViewModel == null) return;

        int imageWidth = imageSource.PixelWidth;
        int imageHeight = imageSource.PixelHeight;

        double displayWidth = image.ActualWidth;
        double displayHeight = image.ActualHeight;

        double scaleX = imageWidth / displayWidth;
        double scaleY = imageHeight / displayHeight;

        int x1 = (int)(_roiStartPoint.X * scaleX);
        int y1 = (int)(_roiStartPoint.Y * scaleY);
        int x2 = (int)(endPoint.X * scaleX);
        int y2 = (int)(endPoint.Y * scaleY);

        int roiX = System.Math.Min(x1, x2);
        int roiY = System.Math.Min(y1, y2);
        int roiWidth = System.Math.Abs(x2 - x1);
        int roiHeight = System.Math.Abs(y2 - y1);

        if (roiWidth > 5 && roiHeight > 5)
        {
            ViewModel.SetRoi(roiX, roiY, roiWidth, roiHeight);
        }
    }

    private void ProcessedImage_MouseMove(object sender, MouseEventArgs e)
    {
        if (!_isDrawingRoi || _currentImage == null || _activeSelectionRect == null) return;

        var currentPoint = e.GetPosition(_currentImage);

        double x = System.Math.Min(_roiStartPoint.X, currentPoint.X);
        double y = System.Math.Min(_roiStartPoint.Y, currentPoint.Y);
        double width = System.Math.Abs(currentPoint.X - _roiStartPoint.X);
        double height = System.Math.Abs(currentPoint.Y - _roiStartPoint.Y);

        Canvas.SetLeft(_activeSelectionRect, x);
        Canvas.SetTop(_activeSelectionRect, y);
        _activeSelectionRect.Width = width;
        _activeSelectionRect.Height = height;
    }
}
