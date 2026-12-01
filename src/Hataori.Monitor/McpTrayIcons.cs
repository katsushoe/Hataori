using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace Hataori.Monitor;

/// <summary>
/// トレイアイコンの右下にMCPサーバー状態のランプ（丸いバッジ）を重ねたアイコンを作り、使い回します。
/// 未確認の間はランプなしのアイコンを使います。色は状態ランプ（<see cref="McpStatusLed"/>）と同じです。
/// </summary>
internal sealed class McpTrayIcons : IDisposable
{
    private readonly Icon _plain;
    private readonly Dictionary<McpServerState, Icon> _icons;

    public McpTrayIcons(Icon plain)
    {
        _plain = plain;
        _icons = new[] { McpServerState.Running, McpServerState.NotResponding, McpServerState.Error, McpServerState.Stopped }
            .ToDictionary(state => state, state => WithBadge(plain, McpStatusLed.ColorFor(state)));
    }

    /// <summary>状態に対応するトレイアイコンです。インスタンスはこのオブジェクトが破棄されるまで有効です。</summary>
    public Icon For(McpServerState state) => _icons.TryGetValue(state, out var icon) ? icon : _plain;

    public void Dispose()
    {
        foreach (var icon in _icons.Values) icon.Dispose();
        _icons.Clear();
    }

    /// <summary>元のアイコンを描き、右下に白い縁取りの付いた色付きの丸を重ねます。</summary>
    internal static Icon WithBadge(Icon plain, Color color)
    {
        var size = plain.Size;
        using var bitmap = new Bitmap(size.Width, size.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
        using (var graphics = Graphics.FromImage(bitmap))
        {
            graphics.Clear(Color.Transparent);
            // ドット絵のアイコンがぼやけないよう、元のアイコンは補間せずに描く。
            graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
            graphics.PixelOffsetMode = PixelOffsetMode.Half;
            graphics.DrawIcon(plain, new Rectangle(Point.Empty, size));
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var diameter = Math.Max(6, size.Width * 7 / 16);
            var badge = new RectangleF(size.Width - diameter, size.Height - diameter, diameter - 0.5F, diameter - 0.5F);
            using (var ring = new SolidBrush(Color.White)) graphics.FillEllipse(ring, badge);
            var inset = Math.Max(1F, diameter / 7F);
            badge.Inflate(-inset, -inset);
            using (var fill = new SolidBrush(color)) graphics.FillEllipse(fill, badge);
        }

        var handle = bitmap.GetHicon();
        try
        {
            using var temporary = Icon.FromHandle(handle);
            return (Icon)temporary.Clone();
        }
        finally
        {
            DestroyIcon(handle);
        }
    }

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool DestroyIcon(IntPtr handle);
}
