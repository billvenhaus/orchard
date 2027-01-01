using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using MediaColor = System.Windows.Media.Color;
using ShapeRectangle = System.Windows.Shapes.Rectangle;

namespace Orchard.UI;

/// <summary>
/// The scroll area of a settings page. Once the page is scrolled, its top edge blurs and fades away as it reaches the
/// title bar, the look of the header in Backstage: a strong blur near the top, a light one that reaches lower, and no
/// line where they start. The page itself fades (an opacity mask) instead of a colour over it, so it also works on Mica.
/// The blurs are off when Windows' "Transparency effects" are off (the VeilBlur resource, see <see cref="Theme"/>); the
/// fade stays. The template is PageScroll in Theme.xaml.
/// </summary>
internal sealed class PageScroller : ScrollViewer
{
    /// <summary>How far down the fade and the blurs reach. The masks in Theme.xaml end at the same height.</summary>
    private const double VeilHeight = 48;

    /// <summary>The first pixels of scrolling bring the veil in, so a page at its top is drawn in full.</summary>
    private const double AppearDistance = 24;

    // The sharp page: gone at the title bar, whole again at the veil's lower edge.
    private static readonly (double Offset, double Alpha)[] SharpPage = [(0, 0), (0.3, 0.08), (0.6, 0.45), (1, 1)];

    private readonly LinearGradientBrush pageMask;
    private FrameworkElement? presenter;
    private Border? light;
    private Border? strong;
    private VisualBrush? copy;

    public PageScroller()
    {
        pageMask = new LinearGradientBrush { MappingMode = BrushMappingMode.Absolute, StartPoint = new System.Windows.Point(0, 0), EndPoint = new System.Windows.Point(0, VeilHeight) };
        foreach ((double offset, _) in SharpPage)
        {
            pageMask.GradientStops.Add(new GradientStop(Colors.Black, offset));
        }

        HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
        SetResourceReference(StyleProperty, "PageScroll");
    }

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        if (presenter is not null)
        {
            presenter.SizeChanged -= OnPresenterSize;
        }

        presenter = GetTemplateChild("PART_ScrollContentPresenter") as FrameworkElement;
        light = GetTemplateChild("VeilLight") as Border;
        strong = GetTemplateChild("VeilStrong") as Border;
        if (GetTemplateChild("PageHost") is UIElement host)
        {
            host.OpacityMask = pageMask;
        }

        if (presenter is not null)
        {
            // Both blurs draw the same live copy of the page's top strip.
            copy = new VisualBrush(presenter)
            {
                ViewboxUnits = BrushMappingMode.Absolute,
                ViewportUnits = BrushMappingMode.Absolute,
                Stretch = Stretch.None,
                AlignmentX = AlignmentX.Left,
                AlignmentY = AlignmentY.Top,
            };
            foreach (Border? veil in new[] { light, strong })
            {
                if (veil?.Child is ShapeRectangle strip)
                {
                    strip.Fill = copy;
                }
            }

            presenter.SizeChanged += OnPresenterSize;
            FitCopy();
        }

        ShowVeil();
    }

    protected override void OnScrollChanged(ScrollChangedEventArgs e)
    {
        base.OnScrollChanged(e);
        ShowVeil();
    }

    /// <summary>
    /// Windows scrolls a control you reach with the keyboard just into view, which on the way up is under the veil: move
    /// it below. Not for a click, where the control would slide away between press and release.
    /// </summary>
    protected override void OnGotKeyboardFocus(KeyboardFocusChangedEventArgs e)
    {
        base.OnGotKeyboardFocus(e);
        if (e.NewFocus is UIElement target && InputManager.Current.MostRecentInputDevice is KeyboardDevice)
        {
            Dispatcher.BeginInvoke(DispatcherPriority.Loaded, () => ClearOfVeil(target));
        }
    }

    private void ClearOfVeil(UIElement target)
    {
        if (presenter is null || VerticalOffset <= 0 || !target.IsDescendantOf(presenter))
        {
            return;
        }

        double top = target.TransformToAncestor(presenter).Transform(new System.Windows.Point(0, 0)).Y;
        if (top is >= 0 and < VeilHeight)
        {
            ScrollToVerticalOffset(VerticalOffset - (VeilHeight - top));
        }
    }

    private void OnPresenterSize(object sender, SizeChangedEventArgs e) => FitCopy();

    private void FitCopy()
    {
        if (copy is not null && presenter is not null)
        {
            var strip = new Rect(0, 0, Math.Max(1, presenter.ActualWidth), VeilHeight);
            copy.Viewbox = strip;
            copy.Viewport = strip;
        }
    }

    private void ShowVeil()
    {
        double shown = Math.Clamp(VerticalOffset / AppearDistance, 0, 1);
        for (int i = 0; i < SharpPage.Length; i++)
        {
            double alpha = 1 - (shown * (1 - SharpPage[i].Alpha));
            pageMask.GradientStops[i].Color = MediaColor.FromArgb((byte)Math.Round(alpha * 255), 0, 0, 0);
        }

        if (light is not null)
        {
            light.Opacity = shown;
        }

        if (strong is not null)
        {
            strong.Opacity = shown;
        }
    }
}
