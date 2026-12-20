using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

namespace War3ChatTranslator;

public sealed record OverlayChatLine(string DisplayText, string ColorHex, DateTime CreatedAtUtc)
{
    public OverlayChatLine(string displayText, string colorHex)
        : this(displayText, colorHex, DateTime.UtcNow)
    {
    }
}

public static class OverlayRenderer
{
    public const double HoldVisibleSeconds = 15.0;
    public const double FadeDurationSeconds = 2.5;
    public const double TotalLifetimeSeconds = HoldVisibleSeconds + FadeDurationSeconds;

    public static float ComputeOpacity(DateTime createdAtUtc, DateTime nowUtc)
    {
        var age = (nowUtc - createdAtUtc).TotalSeconds;
        if (age <= HoldVisibleSeconds) return 1f;
        if (age >= TotalLifetimeSeconds) return 0f;
        return (float)(1.0 - (age - HoldVisibleSeconds) / FadeDurationSeconds);
    }

    public static Bitmap RenderBitmap(
        IReadOnlyList<OverlayChatLine> lines,
        int width,
        int height,
        OverlayDisplayMode mode,
        bool isEnglish = false,
        DateTime? nowUtc = null)
    {
        var now = nowUtc ?? DateTime.UtcNow;
        var w = Math.Max(160, width);
        var h = Math.Max(80, height);
        var bitmap = new Bitmap(w, h, PixelFormat.Format32bppPArgb);

        using var g = Graphics.FromImage(bitmap);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        g.Clear(Color.Transparent);

        var visibleEntries = new List<(OverlayChatLine Line, float Opacity)>(lines.Count);
        float maxOpacity = 0f;
        foreach (var line in lines)
        {
            var opacity = ComputeOpacity(line.CreatedAtUtc, now);
            if (opacity > 0.01f)
            {
                visibleEntries.Add((line, opacity));
                if (opacity > maxOpacity) maxOpacity = opacity;
            }
        }

        if (visibleEntries.Count == 0)
        {
            return bitmap;
        }

        var padX = mode == OverlayDisplayMode.FrameAndText ? 14f : 4f;
        var topY = mode == OverlayDisplayMode.FrameAndText ? 10f : 4f;

        if (mode == OverlayDisplayMode.FrameAndText)
        {
            var rect = new RectangleF(1f, 1f, w - 2.5f, h - 2.5f);
            using var path = CreateRoundedRect(rect, 10f);
            using var bgBrush = new SolidBrush(Color.FromArgb((int)(214 * maxOpacity), 12, 15, 22));
            using var borderPen = new Pen(Color.FromArgb((int)(215 * maxOpacity), 168, 130, 52), 1.5f);
            g.FillPath(bgBrush, path);
            g.DrawPath(borderPen, path);

            using var headerFont = new Font("Segoe UI", 9.5f, FontStyle.Bold, GraphicsUnit.Point);
            using var headerBrush = new SolidBrush(Color.FromArgb((int)(235 * maxOpacity), 200, 155, 60));
            var headerText = isEnglish ? "WAR3 CHAT • CLICK-THROUGH" : "WAR3 CHAT • CLICK XUYÊN QUA";
            g.DrawString(headerText, headerFont, headerBrush, padX, topY);
            topY += 24f;
        }

        var fontSize = mode == OverlayDisplayMode.TextOnly ? 14.5f : 13.5f;
        using var textFont = CreateChatFont(fontSize);
        using var format = new StringFormat(StringFormatFlags.LineLimit)
        {
            Trimming = StringTrimming.EllipsisCharacter
        };

        var maxTextWidth = Math.Max(40f, w - padX * 2f);
        var measured = new List<(OverlayChatLine Line, float Opacity, float Height)>(visibleEntries.Count);
        var availableHeight = Math.Max(26f, h - topY - 8f);
        float usedHeight = 0f;

        for (var i = visibleEntries.Count - 1; i >= 0; i--)
        {
            var (line, opacity) = visibleEntries[i];
            var size = g.MeasureString(line.DisplayText, textFont, (int)maxTextWidth, format);
            var lineHeight = Math.Max(24f, size.Height + 4f);
            if (usedHeight + lineHeight > availableHeight && measured.Count > 0)
            {
                break;
            }
            measured.Add((line, opacity, lineHeight));
            usedHeight += lineHeight;
        }

        measured.Reverse();
        var cursorY = topY;
        var outlineOffsets = mode == OverlayDisplayMode.TextOnly
            ? new (float Dx, float Dy)[]
            {
                (-1.2f, -1.2f), (0f, -1.2f), (1.2f, -1.2f),
                (-1.2f, 0f),                 (1.2f, 0f),
                (-1.2f, 1.2f),  (0f, 1.2f),  (1.2f, 1.2f)
            }
            : new (float Dx, float Dy)[]
            {
                (-1.0f, -1.0f), (0f, -1.0f), (1.0f, -1.0f),
                (-1.0f, 0f),                 (1.0f, 0f),
                (-1.0f, 1.0f),  (0f, 1.0f),  (1.0f, 1.0f)
            };

        foreach (var (line, opacity, lineHeight) in measured)
        {
            var box = new RectangleF(padX, cursorY, maxTextWidth, lineHeight);
            var outlineAlpha = (int)((mode == OverlayDisplayMode.TextOnly ? 245 : 210) * opacity);
            var shadowAlpha = (int)((mode == OverlayDisplayMode.TextOnly ? 190 : 150) * opacity);
            using var outlineBrush = new SolidBrush(Color.FromArgb(outlineAlpha, 0, 0, 0));
            using var shadowBrush = new SolidBrush(Color.FromArgb(shadowAlpha, 0, 0, 0));

            g.DrawString(
                line.DisplayText,
                textFont,
                shadowBrush,
                new RectangleF(box.X + 1.5f, box.Y + 2.0f, box.Width, box.Height),
                format);

            foreach (var (dx, dy) in outlineOffsets)
            {
                var outlineBox = new RectangleF(box.X + dx, box.Y + dy, box.Width, box.Height);
                g.DrawString(line.DisplayText, textFont, outlineBrush, outlineBox, format);
            }

            var messageAlpha = (int)(255 * opacity);
            var prefixLen = FindPlayerPrefixLength(line.DisplayText);
            if (prefixLen > 0)
            {
                // Giống chat gốc trong Warcraft III: thân tin nhắn màu trắng sắc nét, chỉ tên người chơi mang màu người chơi.
                using var messageBrush = new SolidBrush(Color.FromArgb(messageAlpha, 255, 255, 255));
                g.DrawString(line.DisplayText, textFont, messageBrush, box, format);

                var playerColor = EnsureLegiblePlayerColor(ParseColor(line.ColorHex));
                using var playerBrush = new SolidBrush(Color.FromArgb(messageAlpha, playerColor.R, playerColor.G, playerColor.B));
                using var clipFormat = (StringFormat)format.Clone();
                clipFormat.SetMeasurableCharacterRanges([new CharacterRange(0, prefixLen)]);
                var regions = g.MeasureCharacterRanges(line.DisplayText, textFont, box, clipFormat);
                if (regions.Length > 0)
                {
                    var prevClip = g.Clip;
                    try
                    {
                        g.SetClip(regions[0], CombineMode.Intersect);
                        g.DrawString(line.DisplayText, textFont, playerBrush, box, format);
                    }
                    finally
                    {
                        g.Clip = prevClip;
                        foreach (var region in regions)
                        {
                            region.Dispose();
                        }
                    }
                }
            }
            else
            {
                var fgColor = EnsureLegiblePlayerColor(ParseColor(line.ColorHex));
                using var fgBrush = new SolidBrush(Color.FromArgb(messageAlpha, fgColor.R, fgColor.G, fgColor.B));
                g.DrawString(line.DisplayText, textFont, fgBrush, box, format);
            }

            cursorY += lineHeight;
        }

        return bitmap;
    }

    private static Font CreateChatFont(float sizePoints)
    {
        try
        {
            return new Font("Segoe UI Semibold", sizePoints, FontStyle.Regular, GraphicsUnit.Point);
        }
        catch
        {
            return new Font("Segoe UI", sizePoints, FontStyle.Regular, GraphicsUnit.Point);
        }
    }

    internal static int FindPlayerPrefixLength(string displayText)
    {
        if (string.IsNullOrEmpty(displayText)) return 0;
        var colonIdx = displayText.IndexOf(": ", StringComparison.Ordinal);
        return colonIdx > 0 ? colonIdx + 1 : 0;
    }

    public static Color EnsureLegiblePlayerColor(Color color)
    {
        var luminance = 0.299 * color.R + 0.587 * color.G + 0.114 * color.B;
        if (luminance >= 135.0) return color;

        var blend = (135.0 - luminance) / (255.0 - luminance);
        var r = (int)Math.Round(color.R + (255 - color.R) * blend);
        var g = (int)Math.Round(color.G + (255 - color.G) * blend);
        var b = (int)Math.Round(color.B + (255 - color.B) * blend);
        return Color.FromArgb(color.A, Math.Clamp(r, 0, 255), Math.Clamp(g, 0, 255), Math.Clamp(b, 0, 255));
    }

    private static GraphicsPath CreateRoundedRect(RectangleF bounds, float radius)
    {
        var d = radius * 2f;
        var path = new GraphicsPath();
        path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
        path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
        path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    public static Color ParseColor(string? hex)
    {
        try
        {
            var clean = (hex ?? "").Trim().TrimStart('#');
            if (clean.Length == 6)
            {
                return Color.FromArgb(
                    255,
                    Convert.ToByte(clean[..2], 16),
                    Convert.ToByte(clean.Substring(2, 2), 16),
                    Convert.ToByte(clean.Substring(4, 2), 16));
            }
        }
        catch
        {
        }
        return Color.FromArgb(255, 240, 230, 210);
    }
}
