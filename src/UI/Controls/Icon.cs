using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using AvaloniaSvg = Avalonia.Svg.Skia.Svg;

namespace Helios.UI.Controls;

/// <summary>
/// Renders one SVG from the active icon set (<see cref="App.IconSet"/>).
/// 
/// Usage in XAML:
///   <code>
///   &lt;local:Icon IconName="bolt"   Width="24" Height="24"/&gt;
///   &lt;local:Icon IconName="bolt"   Width="18" Height="18" Bold="True"/&gt;
///   &lt;local:Icon IconName="gear"   Width="14" Height="14"/&gt;
///   &lt;local:Icon IconName="warning" Width="22" Height="22"/&gt;
///   </code>
/// 
/// Resolution rules:
///   1. With <c>Bold=True</c>, try <c>Icons/{set}/{name}-bold.svg</c> first.
///   2. If missing (or <c>Bold=False</c>), fall back to <c>Icons/{set}/{name}.svg</c>.
///   3. If that is also missing, the control renders empty (logs a warning).
/// 
/// No color manipulation. Each SVG renders with whatever fill/stroke attributes
/// its author embedded. Noto emoji stay polychrome; Tabler/Phosphor stay white.
/// </summary>
public class Icon : ContentControl
{
    public static readonly StyledProperty<string> IconNameProperty =
        AvaloniaProperty.Register<Icon, string>(nameof(IconName), string.Empty);

    public static readonly StyledProperty<bool> BoldProperty =
        AvaloniaProperty.Register<Icon, bool>(nameof(Bold), false);

    /// <summary>Semantic icon name, e.g. "bolt", "gear", "warning".</summary>
    public string IconName
    {
        get => GetValue(IconNameProperty);
        set => SetValue(IconNameProperty, value);
    }

    /// <summary>If true, prefer the <c>-bold</c> variant when the set ships one.</summary>
    public bool Bold
    {
        get => GetValue(BoldProperty);
        set => SetValue(BoldProperty, value);
    }

    static Icon()
    {
        // Rebuild visual whenever IconName/Bold changes at runtime.
        IconNameProperty.Changed.AddClassHandler<Icon>((icon, _) => icon.Rebuild());
        BoldProperty.Changed.AddClassHandler<Icon>((icon, _) => icon.Rebuild());
    }

    public Icon()
    {

        // <Icon> placed inside a <Button> swallows clicks on the icon area
        // and the button's Click handler never fires
        // If a future use case ever needs an Icon to be the click target
        // itself, override at the call site: <controls:Icon IsHitTestVisible="True"/>.
        IsHitTestVisible = false;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        VerticalContentAlignment = VerticalAlignment.Stretch;

        // Subscribe to the app-wide icon-set change event only while this
        // control is in the visual tree. Detach cleanup is essential: the
        // static event would otherwise keep Icon instances alive after their
        // host window closes.
        AttachedToVisualTree += (_, _) =>
        {
            App.IconSetChanged += OnSetChanged;
            Rebuild();
        };
        DetachedFromVisualTree += (_, _) =>
        {
            App.IconSetChanged -= OnSetChanged;
        };
    }

    private void OnSetChanged(object? sender, EventArgs e) => Rebuild();

    private void Rebuild()
    {
        if (string.IsNullOrEmpty(IconName))
        {
            Content = null;
            return;
        }

        var set = App.IconSet;

        // Build candidate stems in preference order. A PNG glyph always wins
        // over an SVG fallback for the same name; bold PNG/SVG variants are
        // tried first when requested, then the base glyph.
        var stems = Bold
            ? new[] { $"{IconName}-bold", IconName }
            : new[] { IconName };
        var candidates = new List<(string uriString, bool isPng)>();
        foreach (var stem in stems)
        {
            candidates.Add(($"avares://helios/UI/Assets/Icons/{set}/{stem}.png", true));
            candidates.Add(($"avares://helios/UI/Assets/Icons/{set}/{stem}.svg", false));
        }
        // If a bold PNG doesn't exist, prefer base PNG before any bold SVG
        // (the bundled custom glyphs ship only as base PNGs).
        if (Bold)
        {
            var basePng = ($"avares://helios/UI/Assets/Icons/{set}/{IconName}.png", true);
            candidates.Remove(basePng);
            candidates.Insert(1, basePng);
        }

        foreach (var (uriString, isPng) in candidates)
        {
            var uri = new Uri(uriString);
            if (!AssetLoader.Exists(uri))
                continue;

            if (isPng)
            {
                var image = new Image
                {
                    Source = new Bitmap(AssetLoader.Open(uri)),
                    Stretch = Stretch.Uniform,
                    HorizontalAlignment = HorizontalAlignment.Stretch,
                    VerticalAlignment = VerticalAlignment.Stretch,
                };
                RenderOptions.SetBitmapInterpolationMode(image, BitmapInterpolationMode.HighQuality);
                Content = image;
            }
            else
            {
                Content = new AvaloniaSvg(default(Uri)!) { Path = uriString };
            }
            return;
        }

        // Nothing matched. Leave Content null so the space stays reserved.
        Helpers.Logger.WriteLine($"Icon '{IconName}' (Bold={Bold}) not found in set '{set}'");
        Content = null;
    }
}
