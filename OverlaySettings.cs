namespace CozyDesk;

public enum ParticleEffect
{
    None,
    Snow,
    Rain,
    Sakura,
    Fireflies
}

public sealed class OverlaySettings
{
    public ParticleEffect Effect { get; set; } = ParticleEffect.Snow;
    public int Amount { get; set; } = 65;          // 0..160
    public double Speed { get; set; } = 1.0;       // 0.3..2.5
    public double Dimmer { get; set; } = 0.0;      // 0.0..0.85
    public double Warmth { get; set; } = 0.0;      // 0.0..0.55
    public double Vignette { get; set; } = 0.15;   // 0.0..0.75
}
