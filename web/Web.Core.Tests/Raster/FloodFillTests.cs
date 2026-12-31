using Web.Core.Imaging;
using Web.Core.Raster;
using Xunit;

namespace Web.Core.Tests.Raster;

public class FloodFillTests
{
    private static readonly Rgb White = new(255, 255, 255);
    private static readonly Rgb Black = new(0, 0, 0);

    private static PixelImage Canvas(int w, int h)
    {
        var img = new PixelImage(w, h);
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                img[x, y] = (255, 255, 255, 255);
        return img;
    }

    private static int Count(PixelImage img, Rgb c)
    {
        int n = 0;
        for (int y = 0; y < img.Height; y++)
            for (int x = 0; x < img.Width; x++)
            {
                var (r, g, b, _) = img[x, y];
                if (r == c.R && g == c.G && b == c.B) n++;
            }
        return n;
    }

    [Fact]
    public void Safe_FillsEntireOpenCanvas()
    {
        var img = Canvas(5, 5);
        FloodFill.Safe(img, 2, 2, White, Black);
        Assert.Equal(25, Count(img, Black));
    }

    [Fact]
    public void Classic_PreservesOriginalEdgeQuirk_Col0Untouched()
    {
        // The 2018 recursion never expands into row/column 0 (bounds check
        // `x + i - 1 > 0`). The classic port keeps that documented behaviour.
        var img = Canvas(10, 10);
        FloodFill.Classic(img, 5, 5, White, Black);
        Assert.True(Count(img, Black) > 0);
        for (int y = 0; y < 10; y++)
            Assert.NotEqual(Black, new Rgb(img[0, y].R, img[0, y].G, img[0, y].B));
    }

    [Fact]
    public void Classic_StopsOnSinglePixelWhenAtCorner()
    {
        var img = Canvas(6, 6);
        FloodFill.Classic(img, 0, 0, White, Black);
        Assert.Equal(1, Count(img, Black)); // no expansion possible from (0,0)
    }

    [Fact]
    public void InsideWalls_ClassicAndSafeAgree()
    {
        var img = Canvas(20, 20);
        for (int i = 2; i <= 11; i++)
        {
            img[i, 2] = (0, 0, 0, 255);
            img[i, 11] = (0, 0, 0, 255);
            img[2, i] = (0, 0, 0, 255);
            img[11, i] = (0, 0, 0, 255);
        }

        var classic = img.Clone();
        var safe = img.Clone();
        FloodFill.Classic(classic, 5, 5, White, Black);
        FloodFill.Safe(safe, 5, 5, White, Black);

        for (int y = 3; y <= 10; y++)
            for (int x = 3; x <= 10; x++)
            {
                var c = classic[x, y];
                var s = safe[x, y];
                Assert.Equal((c.R, c.G, c.B), (s.R, s.G, s.B));
            }
    }

    [Fact]
    public void Safe_LargeArea_CompletesIteratively()
    {
        var img = Canvas(200, 200);
        FloodFill.Safe(img, 100, 100, White, Black);
        Assert.Equal(200 * 200, Count(img, Black));
    }
}
