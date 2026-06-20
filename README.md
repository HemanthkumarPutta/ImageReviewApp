# Image Review Desktop Application

A professional Windows desktop application for loading, displaying, and processing **16-bit grayscale TIFF images**. Built with WPF and .NET 8, following clean MVVM architecture with comprehensive image processing capabilities.

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4)
![WPF](https://img.shields.io/badge/WPF-Desktop-blue)
![License](https://img.shields.io/badge/License-MIT-green)

---

## Features Overview

### Image Loading & Display
- **16-bit TIFF Support**: Load high dynamic range grayscale images (0-65535 intensity range)
- **Full Resolution Display**: View images at actual size with scroll support
- **Toggle View Mode**: Switch between side-by-side (Original vs Processed) and single processed view
- **Real-time Metadata**: Display image dimensions, bit depth, min/max/mean intensity values

### Image Processing Filters

| Filter | Description | Parameters |
|--------|-------------|------------|
| **Window/Level** | Adjust brightness and contrast by mapping intensity range | Window Width (1-65535), Window Center (0-65535) |
| **Gamma Correction** | Non-linear intensity adjustment; <1 brightens, >1 darkens | Gamma (0.1-5.0) |
| **Gaussian Blur** | Smooth image using Gaussian convolution kernel | Kernel Size (3-15, odd values) |
| **Median Filter** | Noise reduction preserving edges; effective for salt-and-pepper noise | Kernel Size (3-11, odd values) |

### Display Controls
- **Window Width (Contrast)**: Controls the range of intensities mapped to display (narrow = high contrast)
- **Window Center (Brightness)**: Sets the center point of the intensity window (higher = brighter midtones)
- Real-time preview as sliders are adjusted

### Region of Interest (ROI)
- **Interactive Selection**: Click and drag on image to select rectangular region
- **Visual Feedback**: Black dotted rectangle shows selection during drag
- **ROI Statistics**: Automatically calculates min, max, mean, and standard deviation for selected region
- **Clear ROI**: Reset selection to analyze full image

### Export Options
- **Save as PNG**: Export processed image as 8-bit PNG
- **Save as TIFF**: Export processed image preserving 16-bit depth
- **Reset**: Restore image to original unprocessed state

### Histogram Visualization
- Real-time histogram display of pixel intensity distribution
- Updates automatically when image is loaded or filters are applied
- Helps visualize the effect of window/level adjustments

---

## Tech Stack

| Component | Technology | Purpose |
|-----------|------------|---------|
| Framework | WPF (.NET 8) | Windows desktop UI framework |
| Language | C# 12 | Primary development language |
| Architecture | MVVM | Clean separation of concerns |
| TIFF Handling | BitMiracle.LibTiff.NET 2.4.660 | 16-bit TIFF reading/writing |
| PNG Export | System.Drawing.Common 10.0.9 | 8-bit PNG export |
| MVVM Toolkit | CommunityToolkit.Mvvm 8.4.2 | ViewModels, Commands, ObservableObject |
| Charts | LiveChartsCore.SkiaSharpView.WPF 2.0.4 | Histogram visualization |
| DI | Microsoft.Extensions.DependencyInjection 10.0.9 | Dependency injection |
| Testing | xUnit + Moq | Unit testing |

---

## Architecture Overview

```
┌─────────────────────────────────────────────────────────────┐
│                    ImageReviewApp (WPF)                      │
│                    Views, ViewModels, Converters             │
│                    References: Core, Processing              │
└─────────────────────────────────────────────────────────────┘
                              │
                ┌─────────────┴─────────────┐
                ▼                           ▼
┌─────────────────────────┐    ┌─────────────────────────────┐
│  ImageReviewApp.Core    │    │  ImageReviewApp.Processing  │
│  ├── Models/            │◄───│  ├── Filters/               │
│  │   ├── ImageData      │    │  │   ├── WindowLevelFilter  │
│  │   ├── ImageMetadata  │    │  │   ├── GammaFilter        │
│  │   ├── RoiSelection   │    │  │   ├── GaussianBlurFilter │
│  │   └── RoiStatistics  │    │  │   └── MedianFilter       │
│  ├── Interfaces/        │    │  └── FilterBase             │
│  │   ├── IImageLoader   │    └─────────────────────────────┘
│  │   ├── IImageSaver    │
│  │   ├── IStatistics    │
│  │   └── IImageFilter   │
│  └── Services/          │
│      ├── ImageLoader    │
│      ├── ImageSaver     │
│      └── Statistics     │
└─────────────────────────┘
```

### Project Structure

```
ImageReviewApp/
├── src/
│   ├── ImageReviewApp/                 # WPF Application (Presentation Layer)
│   │   ├── Views/                      # XAML Views
│   │   │   └── HistogramControl.xaml   # Reusable histogram component
│   │   ├── ViewModels/                 # MVVM ViewModels
│   │   │   ├── MainViewModel.cs        # Main application logic
│   │   │   ├── ViewModelBase.cs        # Base class with IsBusy, StatusMessage
│   │   │   ├── HistogramViewModel.cs   # Histogram display logic
│   │   │   └── RoiViewModel.cs         # ROI handling logic
│   │   ├── Converters/                 # Value Converters
│   │   │   ├── BoolToVisibilityConverter.cs
│   │   │   └── BoolToRoiButtonTextConverter.cs
│   │   ├── Styles/                     # UI Styles
│   │   │   └── ButtonStyles.xaml       # Consistent button styling
│   │   ├── Services/                   # DI Configuration
│   │   │   └── ServiceCollectionExtensions.cs
│   │   ├── MainWindow.xaml             # Main application window
│   │   └── App.xaml                    # Application entry point
│   │
│   ├── ImageReviewApp.Core/            # Business Logic Layer
│   │   ├── Models/
│   │   │   ├── ImageData.cs            # 16-bit pixel data container
│   │   │   ├── ImageMetadata.cs        # Image statistics
│   │   │   ├── RoiSelection.cs         # ROI coordinates
│   │   │   └── RoiStatistics.cs        # ROI statistical data
│   │   ├── Interfaces/
│   │   │   ├── IImageLoaderService.cs  # Image loading contract
│   │   │   ├── IImageSaverService.cs   # Image saving contract
│   │   │   ├── IStatisticsService.cs   # Statistics computation contract
│   │   │   └── IImageFilter.cs         # Filter interface
│   │   └── Services/
│   │       ├── ImageLoaderService.cs   # TIFF loading implementation
│   │       ├── ImageSaverService.cs    # PNG/TIFF saving implementation
│   │       └── StatisticsService.cs    # Histogram & ROI statistics
│   │
│   └── ImageReviewApp.Processing/      # Image Processing Layer
│       └── Filters/
│           ├── FilterBase.cs           # Abstract base with common utilities
│           ├── WindowLevelFilter.cs    # Brightness/contrast adjustment
│           ├── GammaFilter.cs          # Non-linear gamma correction
│           ├── GaussianBlurFilter.cs   # Gaussian smoothing
│           └── MedianFilter.cs         # Median noise reduction
│
└── tests/
    ├── ImageReviewApp.Core.Tests/      # Core layer unit tests
    └── ImageReviewApp.Processing.Tests/ # Filter unit tests
```

---

## User Interface

### Main Window Layout

```
┌────────────────────────────────────────────────────────────────────────┐
│ [Load Image] [Save PNG] [Save TIFF] [Reset] │ [Toggle View] [Cancel]   │
├──────────────────────────────────────────┬─────────────────────────────┤
│                                          │  📊 Image Information       │
│                                          │  ├── Dimensions: WxH        │
│                                          │  ├── Bit Depth: 16          │
│                                          │  ├── Min/Max Intensity      │
│         Image Display Area               │  └── Mean Intensity         │
│    (Side-by-side or Single view)         │                             │
│                                          │  🎚️ Window/Level (Display)  │
│    - Scrollable for large images         │  ├── Window Width slider    │
│    - Click+drag for ROI selection        │  └── Window Center slider   │
│                                          │                             │
│                                          │  🔧 Image Filters           │
│                                          │  ├── Gamma Correction       │
│                                          │  │   └── [Apply Gamma]      │
│                                          │  ├── Gaussian Blur          │
│                                          │  │   └── [Apply Gaussian]   │
│                                          │  └── Median Filter          │
│                                          │      └── [Apply Median]     │
│                                          │                             │
│                                          │  📈 Histogram               │
│                                          │  └── [Interactive chart]    │
│                                          │                             │
│                                          │  🔲 Region of Interest      │
│                                          │  ├── [Select ROI] [Clear]   │
│                                          │  └── ROI Statistics         │
├──────────────────────────────────────────┴─────────────────────────────┤
│ Status: Ready │ Progress: ░░░░░░░░░░                                   │
└────────────────────────────────────────────────────────────────────────┘
```

---

## How to Use

### 1. Load an Image
- Click **"Load Image"** button
- Select a 16-bit grayscale TIFF file
- Image displays with metadata populated automatically

### 2. Adjust Display (Window/Level)
- **Window Width**: Drag slider to adjust contrast (narrow = high contrast)
- **Window Center**: Drag slider to adjust brightness
- Changes apply immediately to the display

### 3. Apply Filters
1. Adjust filter parameter using the slider
2. Click the corresponding **"Apply"** button
3. Filter is applied to the processed image
4. Histogram updates to reflect changes

### 4. Compare Original vs Processed
- Click **"Toggle View"** to switch between:
  - **Side-by-side**: Original (left) and Processed (right)
  - **Single view**: Processed image only (larger view)
- Original image remains unchanged regardless of filter operations

### 5. Select Region of Interest
1. Click **"Select ROI"** button (turns into "Cancel Selection")
2. Click and drag on the image to draw selection rectangle
3. ROI statistics (min, max, mean, std dev) display automatically
4. Click **"Clear ROI"** to remove selection

### 6. Save Results
- **Save PNG**: Export as 8-bit PNG (for sharing/viewing)
- **Save TIFF**: Export as 16-bit TIFF (preserves full depth)

### 7. Reset
- Click **"Reset"** to restore original image and default filter values

---

## Build & Run

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Windows 10/11

### Build
```bash
cd G:\ImageProcessing
dotnet build
```

### Run
```bash
dotnet run --project src/ImageReviewApp
```

### Run Tests
```bash
dotnet test
```

### Create Release Build
```bash
dotnet publish -c Release -r win-x64 --self-contained
```

---

## Key Design Decisions

### 16-bit Image Handling
- Raw pixel data stored as `ushort[]` (0-65535) to preserve full 16-bit depth
- Window/Level applied during display conversion to 8-bit for WPF rendering
- All processing operates on original 16-bit data
- `ImageData.Clone()` creates deep copies to prevent unintended modifications

### UI Responsiveness
- All image operations run on background threads via `Task.Run`
- `CancellationToken` support for cancellable operations
- `IProgress<int>` for progress reporting
- `IsBusy` state disables buttons during operations

### Filter Architecture
- `IImageFilter` interface enables plug-in filter architecture
- Filters return new `ImageData` instances (immutable pattern)
- Base class `FilterBase` provides common utilities
- Each filter has configurable parameters with sensible defaults

### MVVM Pattern
- ViewModels use `CommunityToolkit.Mvvm` for:
  - `ObservableProperty` attribute for automatic property notification
  - `RelayCommand` attribute for command generation
  - `CanExecute` predicates for button state management
- Clean separation between UI (XAML) and logic (ViewModels)

---

## Filter Details

### Window/Level Filter
Maps a range of input intensities to the full output range.
- **Window Width**: Range of intensities to display (contrast)
- **Window Center**: Midpoint of the intensity window (brightness)
- Formula: `output = (input - (center - width/2)) * 65535 / width`

### Gamma Correction
Applies power-law transformation to pixel intensities.
- **Gamma < 1**: Brightens dark regions (useful for underexposed images)
- **Gamma > 1**: Darkens bright regions (useful for overexposed images)
- Formula: `output = 65535 * (input / 65535)^gamma`

### Gaussian Blur
Smooths image using a 2D Gaussian kernel.
- **Kernel Size**: Larger = more blur (must be odd: 3, 5, 7, etc.)
- Uses separable convolution for performance (horizontal + vertical passes)
- Effective for reducing Gaussian noise

### Median Filter
Replaces each pixel with the median of its neighborhood.
- **Kernel Size**: Larger = stronger effect (must be odd)
- Excellent for removing salt-and-pepper noise
- Preserves edges better than linear filters

---

## Assumptions & Trade-offs

1. **Grayscale Only**: Application supports single-channel grayscale images only
2. **Windows Only**: Uses System.Drawing.Common for PNG export (Windows-specific)
3. **Memory**: Entire image loaded into memory; not suitable for images >100MP without optimization
4. **Single Image**: One image at a time; no batch processing

---

## Future Improvements

- [ ] GPU acceleration using compute shaders for large images
- [ ] Streaming/tiled processing for 4000x4000+ images
- [ ] Multi-threaded filter execution using `Parallel.For`
- [ ] Memory-mapped files for huge images
- [ ] Support for additional formats (DICOM, RAW, PNG input)
- [ ] Undo/Redo functionality
- [ ] Filter presets and favorites
- [ ] Zoom and pan controls
- [ ] Measurement tools (distance, angle)
- [ ] Export filter settings

---

## License

MIT License

---

## Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit changes (`git commit -m 'Add amazing feature'`)
4. Push to branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request
