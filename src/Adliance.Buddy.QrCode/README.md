# Adliance.Buddy.QrCode

The QR Code Buddy makes generating QR Codes with images and special colors easy.

It uses the [ImageSharp](https://sixlabors.com/products/imagesharp/) and the [ZXing.Net](https://github.com/micjahn/ZXing.Net/)
libraries internally, and can be used in device and cloud scenarios.

**Note:** make sure to buy a [license for ImageSharp](https://sixlabors.com/pricing/), when you meet their criteria.

![Example QR code](https://raw.githubusercontent.com/adliance/Buddy/master/test/Adliance.Buddy.QrCode.Tests/GoldenImages/complex-adliance.png)

## Installation

```
dotnet add package Adliance.Buddy.QrCode
```

Target framework: `net10.0`. Depends on: `SixLabors.ImageSharp` 4.x, `SixLabors.ImageSharp.Drawing` 3.x and `ZXing.Net` 0.16.x.

## Setup

No setup or dependency injection is needed; create a `QrCodeBuilder<TPixel>` wherever you need a QR code. The examples use these namespaces:

```csharp
using Adliance.Buddy.QrCode;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.PixelFormats;
using ZXing.QrCode.Internal; // ErrorCorrectionLevel
```

## Usage

Let's start with the most simple example:

```csharp
var qrCode = new QrCodeBuilder<Rgba32>("https://adliance.net")
    .Render();
qrCode.SaveAsPng("qr-adliance.png");
```

### Rounded

To create the same QR code, but with rounded markers and content dots just add one line:

```csharp
var qrCode = new QrCodeBuilder<Rgba32>("https://adliance.net")
    .Rounded()
    .Render();
qrCode.SaveAsPng("qr-adliance.png");
```

### Overlay image

Adding a logo image in the center is as simple as adding another line:

```csharp
var qrCode = new QrCodeBuilder<Rgba32>("https://adliance.net")
    .Rounded()
    .WithOverlayImage(Image.Load("logo.png"))
    .WithOverlayMargin(2) // optional margin around the image
    .Render();
qrCode.SaveAsPng("qr-adliance.png");
```

### Colors

The background, finder patterns and content dots are individually configurable with [ImageSharp Brushes](https://docs.sixlabors.com/api/ImageSharp.Drawing/SixLabors.ImageSharp.Drawing.Processing.Brushes.html):

```csharp
var finderBrush = Brushes.Solid(Color.Gold);
var backgroundBrush = Brushes.Solid(Color.Black);

var topCenter = new PointF(125, 0);
var bottomCenter = new PointF(125, 250);
var repetitionMode = GradientRepetitionMode.None;
// approximating the QR code margin by setting the color stops at 10% and 90%
var topColor = new ColorStop(0.1f, Color.Yellow);
var bottomColor = new ColorStop(0.9f, Color.LimeGreen);

var contentBrush = new LinearGradientBrush(topCenter, bottomCenter,
                repetitionMode, topColor, bottomColor);

var qrCode = new QrCodeBuilder<Rgba32>("https://adliance.net")
    .WithContentBrush(contentBrush)
    .WithFinderPatternBrush(finderBrush)
    .WithBackgroundBrush(backgroundBrush)
    .Render();
qrCode.SaveAsPng("qr-adliance.png");
```

### Transparent background

```csharp
var qrCode = new QrCodeBuilder<Rgba32>("https://adliance.net")
    .Transparent()
    .Render();
qrCode.SaveAsPng("qr-adliance-transparent.png");
```

### QR Code settings

Other information, like the error correction level and margins can also be set:

```csharp
var qrCode = new QrCodeBuilder<Rgba32>("https://adliance.net")
    .WithDimensions(500, 500)
    .WithMargin(3)
    .WithErrorCorrectionLevel(ErrorCorrectionLevel.H)
    .Render();
qrCode.SaveAsPng("qr-adliance.png");
```

### Squircle

Finder patterns and content dots can also be drawn as squircles (squares with continuous rounded corners):

```csharp
var qrCode = new QrCodeBuilder<Rgba32>("https://adliance.net")
    .Squircle()
    .WithSquircleContentDotsSize(0.9f) // optional, default 0.96; smaller values increase the gap between dots
    .Render();
qrCode.SaveAsPng("qr-adliance-squircle.png");
```

## API overview

Namespace `Adliance.Buddy.QrCode`:

- `QrCodeBuilder<TPixel>` – fluent builder; configure with `WithDimensions`, `WithMargin`, `WithErrorCorrectionLevel`,
  `WithBackgroundBrush`/`Transparent`, `WithFinderPatternBrush`, `WithContentBrush`, `Rounded`/`WithRoundedFinderPattern`/`WithRoundedContentDots`,
  `Squircle`/`WithSquircleFinderPattern`/`WithSquircleContentDots`/`WithSquircleContentDotsSize`, `WithOverlayImage`, `WithOverlayMargin`,
  then call `Render()` to get an `Image<TPixel>`.
- `Squircle` – an ImageSharp `Polygon` in squircle shape, usable on its own with ImageSharp.Drawing.

## Notes

- Defaults: 250 × 250 pixels, margin of 4 modules, error correction level `L`, white background, black finder patterns and content.
- The content is encoded as UTF-8. `Render()` throws `ZXing.WriterException` if the content doesn't fit into a QR code.
- `WithOverlayImage` raises the error correction level to `Q` (if it was `L` or `M`), and `WithOverlayMargin` sets it to `H`, so the code stays readable. Calling `WithErrorCorrectionLevel` afterwards overrides this.
- The overlay image is resized in place when rendering; pass a clone if you still need the original image.
- If the requested dimensions are smaller than the QR code's module count plus margin, the code is drawn with one pixel per module and gets clipped. Non-square dimensions keep the modules square; the code starts at the top-left margin.
- The ring inside the finder patterns is always solid white, also with `Transparent()` or a custom background.
- Rounded shapes take precedence over squircle shapes if both are configured.
- `Render()` returns a new `Image<TPixel>` that you own; dispose it when you're done.
