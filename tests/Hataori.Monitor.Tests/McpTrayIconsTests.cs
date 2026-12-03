using System.Drawing;
using Hataori.Monitor;

namespace Hataori.Monitor.Tests;

public sealed class McpTrayIconsTests
{
    [Theory]
    [InlineData(McpServerState.Running, "running")]
    [InlineData(McpServerState.NotResponding, "not-responding")]
    [InlineData(McpServerState.Error, "error")]
    [InlineData(McpServerState.Stopped, "stopped")]
    public void Tray_icon_has_a_corner_lamp_in_the_state_color(McpServerState state, string name)
    {
        using var plain = MonitorIcon.Load(new Size(16, 16));
        using var icons = new McpTrayIcons(plain);
        var icon = icons.For(state);

        Assert.NotSame(plain, icon);
        Assert.Equal(new Size(16, 16), icon.Size);
        using var bitmap = icon.ToBitmap();
        // バッジ（白い縁を含め直径8px＝幅の半分）の中心付近はグラデーションの中間色、左上はアイコンのまま。
        Assert.Equal(8F, McpTrayIcons.BadgeDiameter(new Size(16, 16)));
        var color = McpStatusLed.ColorFor(state);
        var light = McpStatusLed.Lighten(color, 0.5F);
        var dark = McpStatusLed.Darken(color, 0.1F);
        var center = bitmap.GetPixel(12, 12);
        Assert.True(Math.Abs(center.R - ((light.R + dark.R) / 2)) <= 25
                && Math.Abs(center.G - ((light.G + dark.G) / 2)) <= 25
                && Math.Abs(center.B - ((light.B + dark.B) / 2)) <= 25,
            $"badge color {center} is not between {light} and {dark}");

        // 色の部分の外周（下端）には、状態色より暗い縁線がある。
        var edge = bitmap.GetPixel(12, 14);
        Assert.True(edge.R + edge.G + edge.B < color.R + color.G + color.B,
            $"badge edge {edge} is not darker than {color}");

        // さらに外側（右下の角に接する左端）は白い縁取り。
        var ring = bitmap.GetPixel(8, 12);
        Assert.True(ring.A > 0 && ring.R > 200 && ring.G > 200 && ring.B > 200, $"badge ring {ring} is not white");
        using var plainBitmap = plain.ToBitmap();
        Assert.Equal(plainBitmap.GetPixel(4, 4).ToArgb(), bitmap.GetPixel(4, 4).ToArgb());
        Assert.Same(icon, icons.For(state));

        var directory = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../artifacts/validation"));
        Directory.CreateDirectory(directory);
        using var enlarged = new Bitmap(128, 128);
        using (var graphics = Graphics.FromImage(enlarged))
        {
            graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
            graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
            graphics.DrawImage(bitmap, new Rectangle(0, 0, 128, 128));
        }
        enlarged.Save(Path.Combine(directory, $"tray-icon-{name}-x8.png"));
    }

    [Fact]
    public void Unknown_state_uses_the_plain_icon()
    {
        using var plain = MonitorIcon.Load(new Size(16, 16));
        using var icons = new McpTrayIcons(plain);
        Assert.Same(plain, icons.For(McpServerState.Unknown));
    }
}
