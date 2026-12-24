using System.Globalization;

namespace CozyDesk;

internal static class Loc
{
    public static bool IsRussian { get; } = DetectRussian();

    private static bool DetectRussian()
    {
        try
        {
            string lang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.ToLowerInvariant();
            return lang is "ru" or "uk" or "be" or "kk";
        }
        catch
        {
            return false;
        }
    }

    public static string T(string ru, string en) => IsRussian ? ru : en;

    public static string Subtitle => T("визуал, снег и яркость для рабочего стола", "desktop visuals, snow & screen dimmer");
    public static string SectionPresets => T("ПРЕСЕТЫ", "PRESETS");
    public static string SectionEffect => T("ЭФФЕКТ", "EFFECT");
    public static string SectionSliders => T("НАСТРОЙКИ", "CONTROLS");

    public static string PresetWinter => T("Зима", "Winter");
    public static string PresetNight => T("Ночь", "Night");
    public static string PresetRain => T("Дождь", "Rain");
    public static string PresetSakura => T("Сакура", "Sakura");
    public static string PresetReset => T("Сброс", "Reset");

    public static string EffectNone => T("Выкл", "Off");
    public static string EffectSnow => T("Снег", "Snow");
    public static string EffectRain => T("Дождь", "Rain");
    public static string EffectSakura => T("Сакура", "Sakura");
    public static string EffectFireflies => T("Светлячки", "Fireflies");

    public static string LabelAmount => T("Количество частиц", "Particle amount");
    public static string LabelSpeed => T("Скорость", "Speed");
    public static string LabelDimmer => T("Затемнение экрана", "Screen dimmer");
    public static string LabelWarmth => T("Тёплый ночной фильтр", "Warm night tint");
    public static string LabelVignette => T("Виньетка по краям", "Edge vignette");

    public static string BtnHideToTray => T("Свернуть в трей", "Hide to tray");
    public static string TrayShow => T("Открыть CozyDesk", "Open CozyDesk");
    public static string TrayReset => T("Сбросить всё", "Reset all");
    public static string TrayExit => T("Выход", "Exit");
    public static string HintClickThrough => T("эффекты не мешают кликать по окнам", "overlay is 100% click-through");
}
