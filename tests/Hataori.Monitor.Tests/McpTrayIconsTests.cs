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
        // バッジ（白い縁を含め直径8px＝幅の半分）の中心は状態色の単色、外側は白い縁取り、左上はアイコンのまま。
        Assert.Equal(8F, McpTrayIcons.BadgeDiameter(new Size(16, 16)));
        var color = McpStatusLed.ColorFor(state);
        var center = bitmap.GetPixel(12, 12);
        Assert.True(Math.Abs(center.R - color.R) <= 2 && Math.Abs(center.G - color.G) <= 2 && Math.Abs(center.B - color.B) <= 2,
            $"badge color {center} != {color}");
        var ring = bitmap.GetPixel(8, 12);
        Assert.True(ring.A > 0 && ring.R > 200 && ring.G > 200 && ring.B > 200, $"badge ring {ring} is not white");

        // ランプ部分は、Yosuga・Moyai・Kugutsu・Kotodamaと同じ描き方で描いた画像と画素単位で一致する。
        using var reference = DrawPeerStyleLamp(plain, color);
        for (var y = 8; y < 16; y++)
        {
            for (var x = 8; x < 16; x++)
            {
                Assert.Equal(reference.GetPixel(x, y).ToArgb(), bitmap.GetPixel(x, y).ToArgb());
            }
        }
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

    /// <summary>他製品のトレイ（例: Moyaiの<c>TrayIcons.DrawWithLamp</c>）と同じ手順でランプ付きアイコンを描きます。</summary>
    private static Bitmap DrawPeerStyleLamp(Icon plain, Color color)
    {
        var size = plain.Size;
        var bitmap = new Bitmap(size.Width, size.Height);
        using var graphics = Graphics.FromImage(bitmap);
        graphics.Clear(Color.Transparent);
        graphics.DrawIcon(plain, new Rectangle(Point.Empty, size));
        graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        var diameter = Math.Max(7f, size.Width * 0.5f);
        var area = new RectangleF(size.Width - diameter, size.Height - diameter, diameter, diameter);
        using (var ring = new SolidBrush(Color.White)) graphics.FillEllipse(ring, area);
        var inset = Math.Max(1f, diameter / 7f);
        area.Inflate(-inset, -inset);
        using (var fill = new SolidBrush(color)) graphics.FillEllipse(fill, area);
        graphics.Dispose();

        // トレイアイコンと同じくアイコン（HICON）を経由させ、半透明の画素の変換結果をそろえる。
        var handle = bitmap.GetHicon();
        try
        {
            using var icon = Icon.FromHandle(handle);
            bitmap.Dispose();
            return icon.ToBitmap();
        }
        finally
        {
            DestroyIcon(handle);
        }
    }

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern bool DestroyIcon(IntPtr handle);

    [Fact]
    public void Unknown_state_uses_the_plain_icon()
    {
        using var plain = MonitorIcon.Load(new Size(16, 16));
        using var icons = new McpTrayIcons(plain);
        Assert.Same(plain, icons.For(McpServerState.Unknown));
    }
}
