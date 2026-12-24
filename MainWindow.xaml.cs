using System.IO;
using System.Reflection;
using System.Text.Json;
using System.Windows;
using Microsoft.Web.WebView2.Core;

namespace CozyDesk;

public partial class MainWindow : Window
{
    public event Action<OverlaySettings>? SettingsChanged;
    public event Action? ExitRequested;

    private bool _webReady;

    public MainWindow()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        try
        {
            string userDataDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "CozyDesk",
                "WebView2");
            var env = await CoreWebView2Environment.CreateAsync(null, userDataDir);
            await WebUI.EnsureCoreWebView2Async(env);

            var core = WebUI.CoreWebView2;
            core.Settings.AreDefaultContextMenusEnabled = false;
            core.Settings.AreDevToolsEnabled = false;
            core.Settings.IsStatusBarEnabled = false;
            core.WebMessageReceived += OnWebMessageReceived;

            core.NavigationCompleted += (_, _) =>
            {
                _webReady = true;
                var initMsg = JsonSerializer.Serialize(new { type = "init", isRussian = Loc.IsRussian });
                core.PostWebMessageAsJson(initMsg);
            };

            string html = LoadEmbeddedHtml();
            core.NavigateToString(html);
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show(
                $"WebView2 failed to start:\n{ex.Message}",
                "CozyDesk",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    public void ApplyPreset(string preset)
    {
        if (!_webReady || WebUI.CoreWebView2 == null) return;
        var msg = JsonSerializer.Serialize(new { type = "preset", name = preset });
        WebUI.CoreWebView2.PostWebMessageAsJson(msg);
    }

    private void OnWebMessageReceived(object? sender, CoreWebView2WebMessageReceivedEventArgs e)
    {
        try
        {
            string raw = e.TryGetWebMessageAsString();
            using var doc = JsonDocument.Parse(raw);
            var root = doc.RootElement;
            string type = root.GetProperty("type").GetString() ?? string.Empty;

            switch (type)
            {
                case "settings":
                    var d = root.GetProperty("data");
                    string eff = d.GetProperty("effect").GetString() ?? "none";
                    var settings = new OverlaySettings
                    {
                        Effect = eff switch
                        {
                            "snow" => ParticleEffect.Snow,
                            "rain" => ParticleEffect.Rain,
                            "sakura" => ParticleEffect.Sakura,
                            "fireflies" => ParticleEffect.Fireflies,
                            _ => ParticleEffect.None
                        },
                        Amount = d.GetProperty("amount").GetInt32(),
                        Speed = d.GetProperty("speed").GetDouble(),
                        Dimmer = d.GetProperty("dimmer").GetDouble() / 100.0,
                        Warmth = d.GetProperty("warmth").GetDouble() / 100.0,
                        Vignette = d.GetProperty("vignette").GetDouble() / 100.0
                    };
                    SettingsChanged?.Invoke(settings);
                    break;

                case "drag":
                    try { DragMove(); } catch { }
                    break;

                case "hide":
                    Hide();
                    break;

                case "exit":
                    ExitRequested?.Invoke();
                    break;
            }
        }
        catch
        {
            // Ignore malformed messages
        }
    }

    private static string LoadEmbeddedHtml()
    {
        var asm = Assembly.GetExecutingAssembly();
        string? resName = asm.GetManifestResourceNames()
            .FirstOrDefault(n => n.EndsWith("index.html", StringComparison.OrdinalIgnoreCase));

        if (resName == null)
            return "<html><body style='background:#100E18;color:#fff;font-family:sans-serif;padding:24px'>Missing UI resource</body></html>";

        using var stream = asm.GetManifestResourceStream(resName)!;
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
