using System.Windows;
using System.Windows.Interop;
using System.Windows.Threading;

namespace CozyDesk;

public partial class OverlayWindow : Window
{
    private readonly DispatcherTimer _timer = new();
    private double _topmostTick;

    public OverlayWindow()
    {
        InitializeComponent();

        // Cover the entire virtual desktop (works with multiple monitors too!)
        Left = SystemParameters.VirtualScreenLeft;
        Top = SystemParameters.VirtualScreenTop;
        Width = SystemParameters.VirtualScreenWidth;
        Height = SystemParameters.VirtualScreenHeight;

        _timer.Interval = TimeSpan.FromMilliseconds(16); // ~60 FPS
        _timer.Tick += OnTick;
        _timer.Start();
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        var hwnd = new WindowInteropHelper(this).Handle;
        NativeMethods.MakeClickThroughOverlay(hwnd);
    }

    protected override void OnClosed(EventArgs e)
    {
        _timer.Stop();
        base.OnClosed(e);
    }

    public void ApplySettings(OverlaySettings settings)
    {
        DimmerRect.Opacity = Math.Clamp(settings.Dimmer, 0, 0.85);
        WarmthRect.Opacity = Math.Clamp(settings.Warmth, 0, 0.55);
        VignetteRect.Opacity = Math.Clamp(settings.Vignette, 0, 0.75);
        Particles.ApplySettings(settings);
    }

    private void OnTick(object? sender, EventArgs e)
    {
        Particles.Step(0.016);

        _topmostTick += 0.016;
        if (_topmostTick >= 2.0)
        {
            _topmostTick = 0;
            Topmost = true;
        }
    }
}
