using System;

namespace Web.Core.Imaging;

/// <summary>
/// Pixel operations ported from the 2018 coursework Lab 4
/// (04-image-processing/ImageConversion.cs). Grayscale uses the corrected
/// BT.601 luma formula (same fix applied to the desktop source); edge
/// detection is snapshot-based instead of in-place (the desktop original
/// re-read pixels it had already rewritten; see plan journal).
/// </summary>
public static class ImageOps
{
    public static void Grayscale(PixelImage image)
    {
        for (int y = 0; y < image.Height; y++)
        {
            for (int x = 0; x < image.Width; x++)
            {
                var (r, g, b, a) = image[x, y];
                byte gray = (byte)Math.Round(.299 * r + .587 * g + .114 * b);
                image[x, y] = (gray, gray, gray, a);
            }
        }
    }

    public static void Monochrome(PixelImage image, byte threshold)
    {
        Grayscale(image);

        for (int y = 0; y < image.Height; y++)
        {
            for (int x = 0; x < image.Width; x++)
            {
                var (r, _, _, a) = image[x, y];
                byte shade = r <= threshold ? byte.MinValue : byte.MaxValue;
                image[x, y] = (shade, shade, shade, a);
            }
        }
    }

    public static void DetectEdges(PixelImage image, byte threshold)
    {
        var source = image.Clone();

        for (int y = 0; y < image.Height - 1; y++)
        {
            for (int x = 0; x < image.Width - 1; x++)
            {
                var i0j0 = source[x, y];
                var i1j0 = source[x + 1, y];
                var i0j1 = source[x, y + 1];

                byte r = Graded(i0j0.R, i1j0.R, i0j1.R, threshold);
                byte g = Graded(i0j0.G, i1j0.G, i0j1.G, threshold);
                byte b = Graded(i0j0.B, i1j0.B, i0j1.B, threshold);
                image[x, y] = (r, g, b, i0j0.A);
            }
        }
    }

    private static byte Graded(byte i0j0, byte i1j0, byte i0j1, byte threshold)
    {
        int graded = (int)Math.Round(Math.Sqrt(Math.Pow(i1j0 - i0j0, 2) + Math.Pow(i0j1 - i0j0, 2)));
        return graded <= threshold ? byte.MaxValue : byte.MinValue;
    }
}
