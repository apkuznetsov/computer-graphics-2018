using System.Collections.Generic;
using System.Linq;
using Web.Core.Raster;
using Xunit;

namespace Web.Core.Tests.Raster;

public class RasterDrawingTests
{
    [Fact]
    public void Line_Horizontal_ContainsBothEndpoints()
    {
        var pts = new List<(int, int)>();
        RasterDrawing.AddLine(pts, 0, 0, 5, 0);
        Assert.Equal(6, pts.Count);
        Assert.Equal((0, 0), pts.First());
        Assert.Equal((5, 0), pts.Last());
    }

    [Fact]
    public void Line_ReverseDirection_StillEndsAtTarget()
    {
        var pts = new List<(int, int)>();
        RasterDrawing.AddLine(pts, 5, 4, 0, 4);
        Assert.Equal((5, 4), pts.First());
        Assert.Equal((0, 4), pts.Last());
    }

    [Fact]
    public void Line_Diagonal_CoversEveryStep()
    {
        var pts = new List<(int, int)>();
        RasterDrawing.AddLine(pts, 0, 0, 3, 3);
        Assert.Equal([(0, 0), (1, 1), (2, 2), (3, 3)], pts);
    }

    [Fact]
    public void Line_Steep_NoYGap()
    {
        var pts = new List<(int, int)>();
        RasterDrawing.AddLine(pts, 0, 0, 1, 3);
        var ys = pts.Select(p => p.Item2).ToList();
        Assert.Equal([0, 1, 2, 3], ys); // y-dominant walk visits every row
    }

    [Fact]
    public void Circle_HasCardinalPointsAndSymmetry()
    {
        var pts = new List<(int, int)>();
        RasterDrawing.AddCircle(pts, 20, 20, 5);
        var set = pts.ToHashSet();

        Assert.Contains((25, 20), set);
        Assert.Contains((15, 20), set);
        Assert.Contains((20, 25), set);
        Assert.Contains((20, 15), set);

        foreach (var (x, y) in set)
        {
            Assert.Contains((20 + (y - 20), 20 + (x - 20)), set); // octant mirror
            Assert.Contains((20 - (x - 20), y), set);
        }
    }

    [Fact]
    public void Curve_ZeroFrequencies_CollapsesToOnePoint()
    {
        var pts = new List<(int, int)>();
        RasterDrawing.AddCurve(pts, 10, 10, 5, 5, 0, 0);
        Assert.All(pts, p => Assert.Equal((15, 10), p)); // cos0=1, sin0=0
    }
}
