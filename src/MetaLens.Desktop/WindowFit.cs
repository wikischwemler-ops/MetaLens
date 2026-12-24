namespace MetaLens.Desktop;

/// <summary>Rectangle in screen pixels.</summary>
public readonly record struct PixelRect(int X, int Y, int Width, int Height)
{
    public int Right => X + Width;
    public int Bottom => Y + Height;
}

/// <summary>Size a window was designed for, in device-independent units.</summary>
public readonly record struct DesignSize(double Width, double Height);

/// <summary>Calculates window size and content scale so that a window always lies completely on the display.</summary>
public static class WindowFit
{
    public const double MinZoom = 0.75, MaxZoom = 1.4;

    /// <summary>Largest share of the work area a window takes: a margin stays visible on every side.</summary>
    private const double Share = 0.94;

    /// <summary>Scale of the content: in proportion to the display, limited so that text stays readable.</summary>
    /// <param name="work">display without the taskbar, in screen pixels</param>
    /// <param name="dpiScale">Windows scaling, 1.5 = 150 %</param>
    public static double Zoom(PixelRect work, double dpiScale, DesignSize design)
    {
        var fit = Math.Min(work.Width / dpiScale / design.Width, work.Height / dpiScale / design.Height) * Share;
        // Large displays grow at half the rate: they should also show more content, not only larger text.
        if (fit > 1)
            fit = 1 + (fit - 1) / 2;
        return Math.Round(Math.Clamp(fit, MinZoom, MaxZoom), 2);
    }

    /// <summary>Start rectangle: centred, with a margin on every side.</summary>
    public static PixelRect Start(PixelRect work, double dpiScale, DesignSize design)
    {
        var zoom = Zoom(work, dpiScale, design);
        var w = (int)Math.Min(design.Width * zoom * dpiScale, work.Width * Share);
        var h = (int)Math.Min(design.Height * zoom * dpiScale, work.Height * Share);
        return new PixelRect(work.X + (work.Width - w) / 2, work.Y + (work.Height - h) / 2, w, h);
    }

    /// <summary>Shrinks and moves a window only as far as needed to lie completely inside the area.</summary>
    public static PixelRect Inside(PixelRect window, PixelRect work)
    {
        int w = Math.Min(window.Width, work.Width), h = Math.Min(window.Height, work.Height);
        return new PixelRect(Math.Clamp(window.X, work.X, work.Right - w), Math.Clamp(window.Y, work.Y, work.Bottom - h), w, h);
    }
}
