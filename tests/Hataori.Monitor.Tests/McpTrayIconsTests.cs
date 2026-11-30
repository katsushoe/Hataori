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
        // バッジ（直径7px）の中心付近が状態の色、左上はアイコンのまま。
        var center = bitmap.GetPixel(12, 12);
        var expected = McpStatusLed.ColorFor(state);
        Assert.True(Math.Abs(center.R - expected.R) <= 2 && Math.Abs(center.G - expected.G) <= 2 && Math.Abs(center.B - expected.B) <= 2,
            $"badge color {center} != {expected}");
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
