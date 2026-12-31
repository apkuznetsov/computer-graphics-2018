using Web.Core.Imaging;
using Xunit;

namespace Web.Core.Tests.Imaging;

public class ImageOpsTests
{
    private static PixelImage Solid(int w, int h, (byte, byte, byte) rgb)
    {
        var img = new PixelImage(w, h);
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                img[x, y] = (rgb.Item1, rgb.Item2, rgb.Item3, 255);
        return img;
    }

    [Fact]
    public void Grayscale_Bt601_PrimaryColors()
    {
        var img = Solid(3, 1, (255, 0, 0));
        img[1, 0] = (0, 255, 0, 255);
        img[2, 0] = (0, 0, 255, 255);

        ImageOps.Grayscale(img);

        Assert.Equal((76, 76, 76, 255), img[0, 0]);   // .299*255 = 76.245
        Assert.Equal((150, 150, 150, 255), img[1, 0]); // .587*255 = 149.685
        Assert.Equal((29, 29, 29, 255), img[2, 0]);    // .114*255 = 29.01
    }

    [Fact]
    public void Grayscale_NeverWrapsAbove255()
    {
        // With the old (unfixed) formula R + .59G + .11B the value 433
        // wrapped to 177; the fixed BT.601 sum is capped by definition.
        var img = Solid(1, 1, (255, 255, 255));
        ImageOps.Grayscale(img);
        Assert.Equal((255, 255, 255, 255), img[0, 0]);
    }

    [Fact]
    public void Monochrome_ThresholdBoundary()
    {
        var img = Solid(2, 1, (100, 100, 100));
        ImageOps.Monochrome(img, 100);
        Assert.Equal(0, img[0, 0].R); // <= threshold -> black

        img = Solid(1, 1, (101, 101, 101));
        ImageOps.Monochrome(img, 100);
        Assert.Equal(255, img[0, 0].R); // above -> white
    }

    [Fact]
    public void DetectEdges_FlatImage_IsWhite()
    {
        var img = Solid(4, 4, (128, 128, 128));
        ImageOps.DetectEdges(img, 100);
        for (int y = 0; y < 3; y++)
            for (int x = 0; x < 3; x++)
                Assert.Equal((255, 255, 255, 255), img[x, y]);
    }

    [Fact]
    public void DetectEdges_VerticalStep_ProducesDarkColumn()
    {
        var img = new PixelImage(4, 2);
        for (int y = 0; y < 2; y++)
            for (int x = 0; x < 4; x++)
            {
                byte v = x < 2 ? (byte)0 : (byte)255;
                img[x, y] = (v, v, v, 255);
            }

        ImageOps.DetectEdges(img, 10);

        Assert.Equal(255, img[0, 0].R); // no horizontal neighbor delta
        Assert.Equal(0, img[1, 0].R);   // strong delta at the step
    }

    [Fact]
    public void DetectEdges_KeepsLastRowAndColumnUntouched()
    {
        // Original loops to Width-1/Height-1; the border pixels stay as source.
        var img = Solid(3, 3, (10, 20, 30));
        ImageOps.DetectEdges(img, 0);
        Assert.Equal((10, 20, 30, 255), img[2, 0]);
        Assert.Equal((10, 20, 30, 255), img[0, 2]);
    }
}
