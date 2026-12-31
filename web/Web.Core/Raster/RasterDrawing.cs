using System;
using System.Collections.Generic;

namespace Web.Core.Raster;

/// <summary>
/// Raster primitives ported from the 2018 coursework Lab 3
/// (03-painting/Drawing.cs). Algorithms return pixel coordinates;
/// stamping with a pixel size and clipping is handled by PaintCanvas.
/// </summary>
public static class RasterDrawing
{
    /// <summary>Bresenham line, matching the original walk (dominant axis + error term).</summary>
    public static void AddLine(ICollection<(int X, int Y)> points, int x1, int y1, int x2, int y2)
    {
        int dx = x2 - x1;
        int dy = y2 - y1;

        int sx = Math.Sign(dx);
        int sy = Math.Sign(dy);

        dx = Math.Abs(dx);
        dy = Math.Abs(dy);

        int moveByDx, moveByDy, corrErr, until;
        if (dx > dy)
        {
            moveByDx = sx;
            moveByDy = 0;
            corrErr = dy;
            until = dx;
        }
        else
        {
            moveByDx = 0;
            moveByDy = sy;
            corrErr = dx;
            until = dy;
        }

        int x = x1;
        int y = y1;
        int err = until / 2;

        points.Add((x, y));
        for (int i = 0; i < until; i++)
        {
            err -= corrErr;
            if (err < 0)
            {
                err += until;
                x += sx;
                y += sy;
            }
            else
            {
                x += moveByDx;
                y += moveByDy;
            }
            points.Add((x, y));
        }
    }

    /// <summary>Bresenham circle using 8-way symmetry, same error recurrence as the original.</summary>
    public static void AddCircle(ICollection<(int X, int Y)> points, int x0, int y0, int r)
    {
        int x = 0;
        int y = r;
        int d = 3 - 3 * r;

        while (y >= x)
        {
            points.Add((x + x0, y + y0));
            points.Add((x + x0, -y + y0));
            points.Add((-x + x0, y + y0));
            points.Add((-x + x0, -y + y0));
            points.Add((y + x0, x + y0));
            points.Add((y + x0, -x + y0));
            points.Add((-y + x0, x + y0));
            points.Add((-y + x0, -x + y0));

            if (d > 0)
            {
                d = d + 4 * (x - y) + 10;
                y = y - 1;
            }
            else
            {
                d = d + 4 * x + 6;
            }
            x = x + 1;
        }
    }

    /// <summary>
    /// Parametric curve x = x0 + r1*cos(w1*t), y = y0 + r2*sin(w2*t), t in degrees
    /// sampled over [1..361] with straight segments — as in the original DrawCurveInParamWay.
    /// </summary>
    public static void AddCurve(ICollection<(int X, int Y)> points, int x0, int y0, int r1, int r2, int w1, int w2)
    {
        int px = Convert.ToInt32(x0 + r1 * Math.Cos(w1 * 1 * Math.PI / 180));
        int py = Convert.ToInt32(y0 + r2 * Math.Sin(w2 * 1 * Math.PI / 180));

        for (int t = 2; t <= 361; t++)
        {
            int qx = Convert.ToInt32(x0 + r1 * Math.Cos(w1 * t * Math.PI / 180));
            int qy = Convert.ToInt32(y0 + r2 * Math.Sin(w2 * t * Math.PI / 180));
            AddLine(points, px, py, qx, qy);
            px = qx;
            py = qy;
        }
    }
}
