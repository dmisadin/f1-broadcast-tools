using System.Collections.Concurrent;
using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.Extensions.FileProviders;
using RacingBroadcastTools.Domain.Enums;

namespace RacingBroadcastTools.Desktop.Widgets.Minimap;

public readonly record struct TrackImageSize(double Width, double Height)
{
    public static TrackImageSize Square { get; } = new(1, 1);

    public double AspectRatio => Width / Height;
}

public interface ITrackImageSizes
{
    TrackImageSize Get(Track track);
}

internal sealed partial class TrackImageSizes : ITrackImageSizes
{
    private const int HeaderLength = 4096;

    private readonly IFileProvider webRoot;
    private readonly ConcurrentDictionary<Track, TrackImageSize> sizes = new();

    public TrackImageSizes(IWebHostEnvironment environment)
    {
        webRoot = environment.WebRootFileProvider;
    }

    public TrackImageSize Get(Track track) => sizes.GetOrAdd(track, Read);

    private TrackImageSize Read(Track track)
    {
        var file = webRoot.GetFileInfo($"images/tracks/{(int)track}.svg");
        if (!file.Exists)
            return TrackImageSize.Square;

        using var reader = new StreamReader(file.CreateReadStream());
        var buffer = new char[HeaderLength];
        var header = new string(buffer, 0, reader.ReadBlock(buffer, 0, buffer.Length));

        var viewBox = ViewBox().Match(header);
        if (viewBox.Success && TryCreate(viewBox.Groups["width"].Value, viewBox.Groups["height"].Value, out var size))
            return size;

        var width = WidthAttribute().Match(header);
        var height = HeightAttribute().Match(header);
        if (width.Success && height.Success && TryCreate(width.Groups["value"].Value, height.Groups["value"].Value, out size))
            return size;

        return TrackImageSize.Square;
    }

    private static bool TryCreate(string width, string height, out TrackImageSize size)
    {
        size = TrackImageSize.Square;
        if (!double.TryParse(width, NumberStyles.Float, CultureInfo.InvariantCulture, out var w) || w <= 0
            || !double.TryParse(height, NumberStyles.Float, CultureInfo.InvariantCulture, out var h) || h <= 0)
            return false;

        size = new TrackImageSize(w, h);
        return true;
    }

    [GeneratedRegex("""<svg\b[^>]*?\bviewBox\s*=\s*["']\s*[-\d.]+[\s,]+[-\d.]+[\s,]+(?<width>[\d.]+)[\s,]+(?<height>[\d.]+)""", RegexOptions.IgnoreCase)]
    private static partial Regex ViewBox();

    [GeneratedRegex("""<svg\b[^>]*?\swidth\s*=\s*["'](?<value>[\d.]+)""", RegexOptions.IgnoreCase)]
    private static partial Regex WidthAttribute();

    [GeneratedRegex("""<svg\b[^>]*?\sheight\s*=\s*["'](?<value>[\d.]+)""", RegexOptions.IgnoreCase)]
    private static partial Regex HeightAttribute();
}
