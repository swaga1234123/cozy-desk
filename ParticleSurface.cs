using System.Windows;
using System.Windows.Media;
using Color = System.Windows.Media.Color;
using Pen = System.Windows.Media.Pen;

namespace CozyDesk;

internal sealed class ParticleSurface : FrameworkElement
{
    private struct Particle
    {
        public double X;
        public double Y;
        public double Size;
        public double SpeedY;
        public double Drift;
        public double Phase;
        public double Opacity;
        public double Angle;
        public double Spin;
    }

    private readonly List<Particle> _particles = new();
    private readonly Random _rng = new();
    private OverlaySettings _settings = new();
    private double _time;

    private static readonly SolidColorBrush SnowBrush = CreateFrozen(Color.FromRgb(245, 248, 255));
    private static readonly Pen RainPen = CreateFrozenPen(Color.FromArgb(120, 175, 210, 255), 1.0);
    private static readonly SolidColorBrush SakuraBrush1 = CreateFrozen(Color.FromRgb(255, 192, 214));
    private static readonly SolidColorBrush SakuraBrush2 = CreateFrozen(Color.FromRgb(255, 162, 196));
    private static readonly SolidColorBrush FireflyBrush = CreateFrozen(Color.FromRgb(255, 232, 145));
    private static readonly SolidColorBrush FireflyGlowBrush = CreateFrozen(Color.FromArgb(48, 255, 224, 120));

    private static SolidColorBrush CreateFrozen(Color c)
    {
        var b = new SolidColorBrush(c);
        b.Freeze();
        return b;
    }

    private static Pen CreateFrozenPen(Color c, double thickness)
    {
        var b = CreateFrozen(c);
        var p = new Pen(b, thickness) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round };
        p.Freeze();
        return p;
    }

    public ParticleSurface()
    {
        IsHitTestVisible = false;
    }

    public void ApplySettings(OverlaySettings settings)
    {
        bool effectChanged = _settings.Effect != settings.Effect;
        _settings = settings;
        SyncParticleCount(effectChanged);
        InvalidateVisual();
    }

    public void Step(double dt)
    {
        if (_settings.Effect == ParticleEffect.None || ActualWidth <= 0 || ActualHeight <= 0)
        {
            if (_particles.Count > 0)
            {
                _particles.Clear();
                InvalidateVisual();
            }
            return;
        }

        _time += dt;
        double w = ActualWidth;
        double h = ActualHeight;
        double speedMul = _settings.Speed;

        SyncParticleCount(resetAll: false);

        for (int i = 0; i < _particles.Count; i++)
        {
            var p = _particles[i];
            switch (_settings.Effect)
            {
                case ParticleEffect.Snow:
                    p.Y += p.SpeedY * speedMul * dt;
                    p.X += Math.Sin(_time * 1.1 + p.Phase) * p.Drift * dt;
                    if (p.Y > h + 12)
                    {
                        p.Y = -10;
                        p.X = _rng.NextDouble() * w;
                    }
                    break;

                case ParticleEffect.Rain:
                    p.Y += p.SpeedY * speedMul * dt;
                    p.X -= p.Drift * speedMul * dt;
                    if (p.Y > h + 30 || p.X < -20)
                    {
                        p.Y = -20 - _rng.NextDouble() * 40;
                        p.X = _rng.NextDouble() * (w + 180);
                    }
                    break;

                case ParticleEffect.Sakura:
                    p.Y += p.SpeedY * speedMul * dt;
                    p.X += (Math.Sin(_time * 1.6 + p.Phase) * p.Drift + 22) * speedMul * dt;
                    p.Angle += p.Spin * dt;
                    if (p.Y > h + 18 || p.X > w + 24)
                    {
                        p.Y = -14;
                        p.X = _rng.NextDouble() * w - 60;
                    }
                    break;

                case ParticleEffect.Fireflies:
                    p.X += Math.Sin(_time * 0.55 + p.Phase) * p.Drift * speedMul * dt;
                    p.Y += Math.Cos(_time * 0.45 + p.Phase * 1.3) * (p.Drift * 0.65) * speedMul * dt;
                    p.Opacity = 0.25 + 0.7 * (0.5 + 0.5 * Math.Sin(_time * 2.2 + p.Phase));
                    if (p.X < -20) p.X = w + 15;
                    if (p.X > w + 20) p.X = -15;
                    if (p.Y < -20) p.Y = h + 15;
                    if (p.Y > h + 20) p.Y = -15;
                    break;
            }
            _particles[i] = p;
        }

        InvalidateVisual();
    }

    private void SyncParticleCount(bool resetAll)
    {
        if (_settings.Effect == ParticleEffect.None)
        {
            _particles.Clear();
            return;
        }

        if (resetAll)
            _particles.Clear();

        int target = Math.Clamp(_settings.Amount, 0, 180);
        double w = ActualWidth > 0 ? ActualWidth : SystemParameters.VirtualScreenWidth;
        double h = ActualHeight > 0 ? ActualHeight : SystemParameters.VirtualScreenHeight;

        while (_particles.Count < target)
            _particles.Add(CreateParticle(w, h, scatterY: true));
        while (_particles.Count > target)
            _particles.RemoveAt(_particles.Count - 1);
    }

    private Particle CreateParticle(double w, double h, bool scatterY)
    {
        double y = scatterY ? _rng.NextDouble() * h : -12;
        return _settings.Effect switch
        {
            ParticleEffect.Snow => new Particle
            {
                X = _rng.NextDouble() * w,
                Y = y,
                Size = 1.1 + _rng.NextDouble() * 1.4,
                SpeedY = 30 + _rng.NextDouble() * 48,
                Drift = 12 + _rng.NextDouble() * 20,
                Phase = _rng.NextDouble() * Math.PI * 2,
                Opacity = 0.32 + _rng.NextDouble() * 0.42
            },
            ParticleEffect.Rain => new Particle
            {
                X = _rng.NextDouble() * (w + 180),
                Y = y,
                Size = 10 + _rng.NextDouble() * 10,
                SpeedY = 440 + _rng.NextDouble() * 220,
                Drift = 110 + _rng.NextDouble() * 60,
                Phase = 0,
                Opacity = 0.25 + _rng.NextDouble() * 0.35
            },
            ParticleEffect.Sakura => new Particle
            {
                X = _rng.NextDouble() * w,
                Y = y,
                Size = 3.0 + _rng.NextDouble() * 2.5,
                SpeedY = 34 + _rng.NextDouble() * 34,
                Drift = 22 + _rng.NextDouble() * 26,
                Phase = _rng.NextDouble() * Math.PI * 2,
                Opacity = 0.5 + _rng.NextDouble() * 0.3,
                Angle = _rng.NextDouble() * 360,
                Spin = (_rng.NextDouble() - 0.5) * 120
            },
            ParticleEffect.Fireflies => new Particle
            {
                X = _rng.NextDouble() * w,
                Y = y,
                Size = 1.5 + _rng.NextDouble() * 1.4,
                SpeedY = 0,
                Drift = 12 + _rng.NextDouble() * 18,
                Phase = _rng.NextDouble() * Math.PI * 2,
                Opacity = 0.3 + _rng.NextDouble() * 0.45
            },
            _ => default
        };
    }

    protected override void OnRender(DrawingContext dc)
    {
        if (_settings.Effect == ParticleEffect.None || _particles.Count == 0)
            return;

        for (int i = 0; i < _particles.Count; i++)
        {
            var p = _particles[i];
            switch (_settings.Effect)
            {
                case ParticleEffect.Snow:
                    dc.PushOpacity(p.Opacity);
                    dc.DrawEllipse(SnowBrush, null, new System.Windows.Point(p.X, p.Y), p.Size, p.Size);
                    dc.Pop();
                    break;

                case ParticleEffect.Rain:
                    dc.PushOpacity(p.Opacity);
                    dc.DrawLine(
                        RainPen,
                        new System.Windows.Point(p.X, p.Y),
                        new System.Windows.Point(p.X - p.Size * 0.32, p.Y + p.Size));
                    dc.Pop();
                    break;

                case ParticleEffect.Sakura:
                    dc.PushOpacity(p.Opacity);
                    dc.PushTransform(new RotateTransform(p.Angle, p.X, p.Y));
                    var brush = (i % 2 == 0) ? SakuraBrush1 : SakuraBrush2;
                    dc.DrawEllipse(brush, null, new System.Windows.Point(p.X, p.Y), p.Size, p.Size * 0.55);
                    dc.Pop();
                    dc.Pop();
                    break;

                case ParticleEffect.Fireflies:
                    dc.PushOpacity(p.Opacity);
                    dc.DrawEllipse(FireflyGlowBrush, null, new System.Windows.Point(p.X, p.Y), p.Size * 3.2, p.Size * 3.2);
                    dc.DrawEllipse(FireflyBrush, null, new System.Windows.Point(p.X, p.Y), p.Size, p.Size);
                    dc.Pop();
                    break;
            }
        }
    }
}
