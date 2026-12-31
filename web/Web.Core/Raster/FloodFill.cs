using System;
using System.Collections.Generic;
using Web.Core.Imaging;

namespace Web.Core.Raster;

public readonly record struct Rgb(byte R, byte G, byte B);

/// <summary>
/// Flood fills ported from the 2018 coursework Lab 3 (03-painting/Painting.cs).
/// Classic reproduces the original recursive 4-neighbour algorithm including its
/// conservative bounds (row/column 0 and the last row/column are never filled).
/// Safe is an iterative scanline-free BFS that respects the real canvas edges.
/// </summary>
public static class FloodFill
{
    public static void Classic(PixelImage image, int x, int y, Rgb oldColor, Rgb newColor)
    {
        if (IsClosed(image, x, y)) return;
        if (At(image, x, y) != oldColor) return;

        var stack = new Stack<(int X, int Y)>();
        stack.Push((x, y));
        while (stack.Count > 0)
        {
            var (cx, cy) = stack.Pop();
            Set(image, cx, cy, newColor);

            for (int i = -1; i <= 1; i += 2)
            {
                if (cx + i - 1 > 0 && cx + i + 1 < image.Width &&
                    cy + i - 1 > 0 && cy + i + 1 < image.Height)
                {
                    if (At(image, cx + i, cy) == oldColor) stack.Push((cx + i, cy));
                    if (At(image, cx, cy + i) == oldColor) stack.Push((cx, cy + i));
                }
            }
        }
    }

    public static void Safe(PixelImage image, int x, int y, Rgb oldColor, Rgb newColor)
    {
        if (IsClosed(image, x, y) || At(image, x, y) != oldColor) return;
        if (oldColor == newColor) return;

        var stack = new Stack<(int X, int Y)>();
        stack.Push((x, y));
        while (stack.Count > 0)
        {
            var (cx, cy) = stack.Pop();
            if (At(image, cx, cy) != oldColor) continue;
            Set(image, cx, cy, newColor);

            if (cx > 0 && At(image, cx - 1, cy) == oldColor) stack.Push((cx - 1, cy));
            if (cx + 1 < image.Width && At(image, cx + 1, cy) == oldColor) stack.Push((cx + 1, cy));
            if (cy > 0 && At(image, cx, cy - 1) == oldColor) stack.Push((cx, cy - 1));
            if (cy + 1 < image.Height && At(image, cx, cy + 1) == oldColor) stack.Push((cx, cy + 1));
        }
    }

    private static bool IsClosed(PixelImage image, int x, int y) =>
        x < 0 || y < 0 || x >= image.Width || y >= image.Height;

    private static Rgb At(PixelImage image, int x, int y)
    {
        var (r, g, b, _) = image[x, y];
        return new Rgb(r, g, b);
    }

    private static void Set(PixelImage image, int x, int y, Rgb c)
    {
        var (_, _, _, a) = image[x, y];
        image[x, y] = (c.R, c.G, c.B, a);
    }
}
