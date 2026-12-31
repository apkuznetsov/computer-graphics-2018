namespace Web.Core.Imaging;

/// <summary>Row-major RGBA buffer, the layout produced by canvas getImageData.</summary>
public sealed class PixelImage
{
    public PixelImage(int width, int height)
    {
        Width = width;
        Height = height;
        Rgba = new byte[checked(width * height * 4)];
    }

    public PixelImage(int width, int height, byte[] rgba)
    {
        Width = width;
        Height = height;
        Rgba = rgba;
    }

    public int Width { get; }
    public int Height { get; }
    public byte[] Rgba { get; }

    public PixelImage Clone()
    {
        var copy = new byte[Rgba.Length];
        System.Array.Copy(Rgba, copy, Rgba.Length);
        return new PixelImage(Width, Height, copy);
    }

    public (byte R, byte G, byte B, byte A) this[int x, int y]
    {
        get
        {
            int i = (y * Width + x) * 4;
            return (Rgba[i], Rgba[i + 1], Rgba[i + 2], Rgba[i + 3]);
        }
        set
        {
            int i = (y * Width + x) * 4;
            Rgba[i] = value.R;
            Rgba[i + 1] = value.G;
            Rgba[i + 2] = value.B;
            Rgba[i + 3] = value.A;
        }
    }
}
