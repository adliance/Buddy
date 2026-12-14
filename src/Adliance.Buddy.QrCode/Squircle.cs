using System.Linq;
using System.Numerics;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing;

namespace Adliance.Buddy.QrCode;

/// <summary>
/// An ImageSharp <see cref="Polygon"/> in the shape of a squircle (a square with strongly rounded, continuous corners),
/// built from cubic Bézier curves. Used by <see cref="QrCodeBuilder{TPixel}"/> for squircle-shaped dots and finder patterns,
/// and usable on its own with ImageSharp.Drawing (e.g. <c>canvas.Fill(brush, new Squircle(10, 10, 50, 50))</c>).
/// </summary>
/// <param name="location">The top-left corner of the bounding box, in pixels.</param>
/// <param name="height">The height of the bounding box, in pixels.</param>
/// <param name="width">The width of the bounding box, in pixels.</param>
/// <param name="cornerFactor">Position of the Bézier handles near the corners, relative to the size (0–1). Higher values make the corners sharper. Default <c>0.98</c>.</param>
/// <param name="straightsFactor">Position of the Bézier handles along the edges, relative to the size (0–1). Higher values make the edges straighter. Default <c>0.99</c>.</param>
public class Squircle(
    Vector2 location,
    float height,
    float width,
    float cornerFactor = 0.98f,
    float straightsFactor = 0.99f) : Polygon(CreateSegment(location, height, width, cornerFactor, straightsFactor))
{
    /// <summary>
    /// Creates a squircle with the given size at the origin (0, 0), using the default corner and straights factors.
    /// </summary>
    /// <param name="height">The height, in pixels.</param>
    /// <param name="width">The width, in pixels.</param>
    public Squircle(float height, float width) : this(Vector2.Zero, height, width)
    {
    }

    /// <summary>
    /// Creates a squircle with the given size at (<paramref name="x"/>, <paramref name="y"/>), using the default corner and straights factors.
    /// </summary>
    /// <param name="x">The left edge of the bounding box, in pixels.</param>
    /// <param name="y">The top edge of the bounding box, in pixels.</param>
    /// <param name="height">The height, in pixels.</param>
    /// <param name="width">The width, in pixels.</param>
    public Squircle(float x, float y, float height, float width) : this(new Vector2(x, y), height, width)
    {
    }

    private static CubicBezierLineSegment CreateSegment(Vector2 location, float height, float width, float cornerFactor, float straightsFactor)
    {
        var inverseCornerFactor = 1 - cornerFactor;
        var inverseStraightsFactor = 1 - straightsFactor;

        var points = new PointF[]
        {
            // top center
            new(width / 2, 0f),
            // handle to the right of top center
            new Vector2(width * cornerFactor, height * inverseStraightsFactor),
            // handle above the right center
            new Vector2(width * straightsFactor, height * inverseCornerFactor),
            // right center
            new Vector2(width, height / 2),
            // handle below the right center
            new Vector2(width * straightsFactor, height * cornerFactor),
            // handle to the right of bottom center
            new Vector2(width * cornerFactor, height * straightsFactor),
            // bottom center
            new Vector2(width / 2, height),
            // handle to the left of bottom center
            new Vector2(width * inverseCornerFactor, height * straightsFactor),
            // handle below the left center
            new Vector2(width * inverseStraightsFactor, height * cornerFactor),
            // left center
            new Vector2(0f, height / 2),
            // handle above the left center
            new Vector2(width * inverseStraightsFactor, height * inverseCornerFactor),
            // handle to the left of top center
            new Vector2(width * inverseCornerFactor, height * inverseStraightsFactor),
            // top center
            new Vector2(width / 2, 0f)
        };

        points = points.Select(x => PointF.Add(x, location)).ToArray();

        return new CubicBezierLineSegment(points);
    }
}
