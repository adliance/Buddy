using System;
using System.Collections.Generic;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using ZXing;
using ZXing.QrCode.Internal;

namespace Adliance.Buddy.QrCode;

/// <summary>
/// A simple-to-use fluent builder to render fancy QR codes (rounded or squircle dots, custom brushes, center logo) as
/// ImageSharp images. The QR matrix is encoded with ZXing.Net (UTF-8); drawing uses ImageSharp.Drawing.
/// Configure with the <c>With...</c> methods and call <see cref="Render"/>. Not thread-safe; use one instance per QR code.
/// </summary>
/// <param name="content">The content encoded in the QR code, e.g. a URL. Encoded as UTF-8.</param>
/// <typeparam name="TPixel">The pixel format of the resulting <see cref="SixLabors.ImageSharp.Image{TPixel}"/>, e.g. <c>Rgba32</c>.</typeparam>
/// <example>
/// <code>
/// using Image&lt;Rgba32&gt; qrCode = new QrCodeBuilder&lt;Rgba32&gt;("https://adliance.net")
///     .WithDimensions(500, 500)
///     .Rounded()
///     .Render();
/// qrCode.SaveAsPng("qr.png");
/// </code>
/// </example>
public class QrCodeBuilder<TPixel>(string content)
    where TPixel : unmanaged, IPixel<TPixel>
{
    private int _width = 250;
    private int _height = 250;
    private int _margin = 4;

    private ErrorCorrectionLevel _errorCorrectionLevel = ErrorCorrectionLevel.L;

    private bool _roundedFinderPattern;
    private bool _roundedContentDots;
    private bool _squircleFinderPattern;
    private bool _squircleContentDots;
    private float _squircleContentDotsSizeFactor = 0.96f;

    private Brush _backgroundBrush = Brushes.Solid(Color.White);
    private Brush _finderPatternBrush = Brushes.Solid(Color.Black);
    private Brush _contentBrush = Brushes.Solid(Color.Black);

    private Image? _overlayImage;
    private int _overlayMargin;

    /// <summary>
    /// Sets the dimensions of the generated QR code image. Default: 250 × 250 pixels.
    /// The QR code is scaled to fit (modules stay square, starting at the top-left margin); if the size is smaller than the number of modules (plus margin),
    /// the code is drawn at one pixel per module and gets clipped.
    /// </summary>
    /// <param name="width">In pixels</param>
    /// <param name="height">In Pixels</param>
    /// <returns><see cref="QrCodeBuilder{TPixel}"/> for further calls</returns>
    /// <exception cref="ArgumentException">If one of the parameters is below 0</exception>
    public QrCodeBuilder<TPixel> WithDimensions(int width, int height)
    {
        if (width < 0 || height < 0)
        {
            throw new ArgumentException("Height and width must be greater than 0.");
        }

        _width = width;
        _height = height;

        return this;
    }

    /// <summary>
    /// Sets the error correction level of the QR code.
    /// Default: low (<c>L</c>). Note that <see cref="WithOverlayImage"/> and <see cref="WithOverlayMargin"/> raise the level;
    /// a later call to this method overrides that.
    /// </summary>
    /// <param name="level">The error correction level</param>
    /// <returns><see cref="QrCodeBuilder{TPixel}"/> for further calls</returns>
    public QrCodeBuilder<TPixel> WithErrorCorrectionLevel(ErrorCorrectionLevel level)
    {
        _errorCorrectionLevel = level;
        return this;
    }

    /// <summary>
    /// Set the brush to paint the background. Default: solid white.
    /// </summary>
    /// <param name="brush">The ImageSharp brush</param>
    /// <returns><see cref="QrCodeBuilder{TPixel}"/> for further calls</returns>
    public QrCodeBuilder<TPixel> WithBackgroundBrush(Brush brush)
    {
        _backgroundBrush = brush;
        return this;
    }

    /// <summary>
    /// Sets the background to be transparent (overrides <see cref="WithBackgroundBrush"/>). The inner ring of the finder
    /// patterns stays solid white.
    /// </summary>
    /// <returns><see cref="QrCodeBuilder{TPixel}"/> for further calls</returns>
    public QrCodeBuilder<TPixel> Transparent()
    {
        _backgroundBrush = Brushes.Solid(Color.Transparent);
        return this;
    }

    /// <summary>
    /// Sets the brush to paint the finder patterns in the corners.
    /// Default: solid black. The ring between the outer and inner part of a finder pattern is always solid white.
    /// </summary>
    /// <param name="brush">The ImageSharp brush</param>
    /// <returns><see cref="QrCodeBuilder{TPixel}"/> for further calls</returns>
    public QrCodeBuilder<TPixel> WithFinderPatternBrush(Brush brush)
    {
        _finderPatternBrush = brush;
        return this;
    }

    /// <summary>
    /// Sets the brush to paint the data content.
    /// Default: solid black.
    /// </summary>
    /// <param name="brush">The ImageSharp brush</param>
    /// <returns><see cref="QrCodeBuilder{TPixel}"/> for further calls</returns>
    public QrCodeBuilder<TPixel> WithContentBrush(Brush brush)
    {
        _contentBrush = brush;
        return this;
    }

    /// <summary>
    /// Sets the finder patterns and content to be rendered rounded. Shortcut for <see cref="WithRoundedFinderPattern"/> and
    /// <see cref="WithRoundedContentDots"/>. Rounded takes precedence over squircle if both are set.
    /// </summary>
    /// <returns><see cref="QrCodeBuilder{TPixel}"/> for further calls</returns>
    public QrCodeBuilder<TPixel> Rounded()
    {
        WithRoundedFinderPattern();
        return WithRoundedContentDots();
    }

    /// <summary>
    /// Sets the finder patterns and content to be rendered in a squircle shape. Shortcut for <see cref="WithSquircleFinderPattern"/>
    /// and <see cref="WithSquircleContentDots"/>.
    /// </summary>
    /// <returns><see cref="QrCodeBuilder{TPixel}"/> for further calls</returns>
    public QrCodeBuilder<TPixel> Squircle()
    {
        WithSquircleFinderPattern();
        return WithSquircleContentDots();
    }

    /// <summary>
    /// Sets the finder patterns in the corners to be rendered rounded.
    /// </summary>
    /// <returns><see cref="QrCodeBuilder{TPixel}"/> for further calls</returns>
    public QrCodeBuilder<TPixel> WithRoundedFinderPattern()
    {
        _roundedFinderPattern = true;
        return this;
    }

    /// <summary>
    /// Sets the content dots to be rendered rounded.
    /// </summary>
    /// <returns><see cref="QrCodeBuilder{TPixel}"/> for further calls</returns>
    public QrCodeBuilder<TPixel> WithRoundedContentDots()
    {
        _roundedContentDots = true;
        return this;
    }

    /// <summary>
    /// Sets the finder patterns in the corners to be rendered in a squircle shape.
    /// </summary>
    /// <returns><see cref="QrCodeBuilder{TPixel}"/> for further calls</returns>
    public QrCodeBuilder<TPixel> WithSquircleFinderPattern()
    {
        _squircleFinderPattern = true;
        return this;
    }

    /// <summary>
    /// Sets the content dots to be rendered in a squircle shape.
    /// </summary>
    /// <returns><see cref="QrCodeBuilder{TPixel}"/> for further calls</returns>
    public QrCodeBuilder<TPixel> WithSquircleContentDots()
    {
        _squircleContentDots = true;
        return this;
    }

    /// <summary>
    /// Sets the size of squircle content dots relative to a module, to control the gap between dots.
    /// Default: <c>0.96</c>. Only used together with <see cref="WithSquircleContentDots"/>.
    /// </summary>
    /// <param name="factor">The size factor; <c>1</c> means dots touch each other.</param>
    /// <returns><see cref="QrCodeBuilder{TPixel}"/> for further calls</returns>
    public QrCodeBuilder<TPixel> WithSquircleContentDotsSize(float factor)
    {
        _squircleContentDotsSizeFactor = factor;
        return this;
    }

    /// <summary>
    /// Sets the margin (quiet zone) around the QR code. Default: 4 modules.
    /// </summary>
    /// <param name="numberOfDataPoints">The margin measured in the number of content dots.</param>
    /// <returns><see cref="QrCodeBuilder{TPixel}"/> for further calls</returns>
    public QrCodeBuilder<TPixel> WithMargin(int numberOfDataPoints)
    {
        _margin = numberOfDataPoints;
        return this;
    }

    /// <summary>
    /// Sets the image to be rendered over the center of the QR code. The dots behind it are cleared (filled with the background
    /// brush). Raises the error correction level to <c>Q</c> if it is currently <c>L</c> or <c>M</c>.
    /// </summary>
    /// <param name="image">An ImageSharp image. It is resized in place by <see cref="Render"/>, so pass a copy if you still need the original.</param>
    /// <returns><see cref="QrCodeBuilder{TPixel}"/> for further calls</returns>
    public QrCodeBuilder<TPixel> WithOverlayImage(Image image)
    {
        _overlayImage = image;
        if (_errorCorrectionLevel.ordinal() <= 1)
        {
            _errorCorrectionLevel = ErrorCorrectionLevel.Q;
        }

        return this;
    }

    /// <summary>
    /// Sets a margin for the overlay image, i.e. how many additional modules around the image are cleared.
    /// Used in combination with <see cref="WithOverlayImage"/>. Always sets the error correction level to <c>H</c>.
    /// </summary>
    /// <param name="numberOfDataPoints">The margin measured in the number of content dots.</param>
    /// <returns><see cref="QrCodeBuilder{TPixel}"/> for further calls</returns>
    public QrCodeBuilder<TPixel> WithOverlayMargin(int numberOfDataPoints)
    {
        _overlayMargin = numberOfDataPoints;
        _errorCorrectionLevel = ErrorCorrectionLevel.H;
        return this;
    }

    /// <summary>
    /// Encodes the content and renders the final QR code image. Each call creates a new image.
    /// </summary>
    /// <returns>the resulting QR code image; the caller owns and should dispose it</returns>
    /// <exception cref="ZXing.WriterException">The content is too long for a QR code at the chosen error correction level.</exception>
    public Image<TPixel> Render()
    {
        Dictionary<EncodeHintType, object> encodingHints = new Dictionary<EncodeHintType, object>
        {
            { EncodeHintType.CHARACTER_SET, "UTF-8" }
        };

        var code = Encoder.encode(content, _errorCorrectionLevel, encodingHints);

        var renderConfig = new RenderConfiguration()
        {
            Matrix = code.Matrix,
            Height = _height,
            Width = _width,
            Margin = _margin
        };

        var image = new Image<TPixel>(_width, _height);

        image.Mutate(x => x.Paint(canvas => { canvas.Fill(_backgroundBrush); }));

        RenderContent(renderConfig, image);
        RenderFinderPattern(renderConfig, image);
        RenderOverlayImage(renderConfig, image);

        return image;
    }

    private void RenderContent(RenderConfiguration configuration, Image<TPixel> image)
    {
        float outputY = configuration.TopPadding;
        for (var inputY = 0;
             inputY < configuration.Matrix.Height;
             inputY++, outputY += configuration.PixelRatio)
        {
            float outputX = configuration.LeftPadding;
            for (var inputX = 0;
                 inputX < configuration.Matrix.Width;
                 inputX++, outputX += configuration.PixelRatio)
            {
                if (configuration.Matrix[inputX, inputY] != 1)
                {
                    continue;
                }

                if (configuration.InFinderPatternRegion(inputX, inputY))
                {
                    continue;
                }

                if (_roundedContentDots)
                {
                    var circle = new EllipsePolygon(outputX + configuration.DotSize, outputY + configuration.DotSize, configuration.DotSize);
                    image.Mutate(x => x.Paint(canvas => { canvas.Fill(_contentBrush, circle); }));
                }
                else if (_squircleContentDots)
                {
                    var squircle = new Squircle(outputX, outputY,
                        configuration.PixelSize * _squircleContentDotsSizeFactor,
                        configuration.PixelSize * _squircleContentDotsSizeFactor);
                    image.Mutate(x => x.Paint(canvas => { canvas.Fill(_contentBrush, squircle); }));
                }
                else
                {
                    var rect = new RectanglePolygon(outputX, outputY, configuration.PixelSize,
                        configuration.PixelSize);
                    image.Mutate(x => x.Paint(canvas => { canvas.Fill(_contentBrush, rect); }));
                }
            }
        }
    }

    private void RenderFinderPattern(RenderConfiguration configuration, Image<TPixel> image)
    {
        if (_roundedFinderPattern)
        {
            DrawFinderPatternCircleStyle(image, configuration.LeftTopFinderPatternX,
                configuration.LeftTopFinderPatternY, configuration.FinderPatternDiameter);
            DrawFinderPatternCircleStyle(image, configuration.RightTopFinderPatternX,
                configuration.RightTopFinderPatternY, configuration.FinderPatternDiameter);
            DrawFinderPatternCircleStyle(image, configuration.LeftBottomFinderPatternX,
                configuration.LeftBottomFinderPatternY, configuration.FinderPatternDiameter);
        }
        else if (_squircleFinderPattern)
        {
            DrawFinderPatternSquircleStyle(image, configuration.LeftTopFinderPatternX,
                configuration.LeftTopFinderPatternY, configuration.FinderPatternOutputSize, configuration.PixelRatio);
            DrawFinderPatternSquircleStyle(image, configuration.RightTopFinderPatternX,
                configuration.RightTopFinderPatternY, configuration.FinderPatternOutputSize, configuration.PixelRatio);
            DrawFinderPatternSquircleStyle(image, configuration.LeftBottomFinderPatternX,
                configuration.LeftBottomFinderPatternY, configuration.FinderPatternOutputSize,
                configuration.PixelRatio);
        }
        else
        {
            DrawFinderPatternRectangleStyle(image, configuration.LeftTopFinderPatternX,
                configuration.LeftTopFinderPatternY, configuration.FinderPatternOutputSize, configuration.PixelRatio);
            DrawFinderPatternRectangleStyle(image, configuration.RightTopFinderPatternX,
                configuration.RightTopFinderPatternY, configuration.FinderPatternOutputSize, configuration.PixelRatio);
            DrawFinderPatternRectangleStyle(image, configuration.LeftBottomFinderPatternX,
                configuration.LeftBottomFinderPatternY, configuration.FinderPatternOutputSize,
                configuration.PixelRatio);
        }
    }

    private void DrawFinderPatternCircleStyle(Image<TPixel> image, int x, int y, float circleDiameter)
    {
        var whiteCircleDiameter = 5 * circleDiameter / 7;
        var middleDotDiameter = 3 * circleDiameter / 7;

        image.Mutate(img => img.Paint(canvas =>
        {
            var circle = new EllipsePolygon(x + circleDiameter, y + circleDiameter, circleDiameter);
            canvas.Fill(_finderPatternBrush, circle);
            circle = new EllipsePolygon(x + circleDiameter, y + circleDiameter, whiteCircleDiameter);
            canvas.Fill(Brushes.Solid(Color.White), circle);
            circle = new EllipsePolygon(x + circleDiameter, y + circleDiameter, middleDotDiameter);
            canvas.Fill(_finderPatternBrush, circle);
        }));
    }

    private void DrawFinderPatternSquircleStyle(Image<TPixel> image, int x, int y, float size, float offset)
    {
        var whiteRectangleSize = 5 * size / 7;
        var centerRectangleSize = 3 * size / 7;

        image.Mutate(img => img.Paint(canvas =>
        {
            var squircle = new Squircle(x, y, size, size);
            canvas.Fill(_finderPatternBrush, squircle);
            squircle = new Squircle(x + offset, y + offset, whiteRectangleSize, whiteRectangleSize);
            canvas.Fill(Brushes.Solid(Color.White), squircle);
            squircle = new Squircle(x + 2 * offset, y + 2 * offset, centerRectangleSize, centerRectangleSize);
            canvas.Fill(_finderPatternBrush, squircle);
        }));
    }

    private void DrawFinderPatternRectangleStyle(Image<TPixel> image, int x, int y, float size, float offset)
    {
        var whiteRectangleSize = 5 * size / 7;
        var centerRectangleSize = 3 * size / 7;

        image.Mutate(img => img.Paint(canvas =>
        {
            var circle = new RectanglePolygon(x, y, size, size);
            canvas.Fill(_finderPatternBrush, circle);
            circle = new RectanglePolygon(x + offset, y + offset, whiteRectangleSize, whiteRectangleSize);
            canvas.Fill(Brushes.Solid(Color.White), circle);
            circle = new RectanglePolygon(x + 2 * offset, y + 2 * offset, centerRectangleSize, centerRectangleSize);
            canvas.Fill(_finderPatternBrush, circle);
        }));
    }

    private void RenderOverlayImage(RenderConfiguration configuration, Image<TPixel> image)
    {
        if (_overlayImage == null)
        {
            return;
        }

        var cutoutSize = configuration.GetCutoutSize(_overlayMargin);
        var overlayImageSize = configuration.GetOverlayImageSize();
        _overlayImage.Mutate(x => x.Resize(overlayImageSize));
        var cutoutLocation = new Point((_width - cutoutSize.Width) / 2, (_height - cutoutSize.Height) / 2);
        var overlayImageLocation = new Point((_width - overlayImageSize.Width) / 2, (_height - overlayImageSize.Height) / 2);
        var cutout = new Rectangle(cutoutLocation, cutoutSize);
        image.Mutate(img =>
        {
            img.Paint(canvas => { canvas.Clear(_backgroundBrush, cutout); });
            img.DrawImage(_overlayImage, overlayImageLocation, 1f);
        });
    }
}
