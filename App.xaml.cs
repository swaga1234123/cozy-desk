using System.Drawing;
using System.Windows;
using Forms = System.Windows.Forms;

namespace CozyDesk;

public partial class App : System.Windows.Application
{
    private OverlayWindow? _overlayWindow;
    private MainWindow? _mainWindow;
    private Forms.NotifyIcon? _trayIcon;
    private Icon? _generatedIcon;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        DispatcherUnhandledException += (_, args) =>
        {
            args.Handled = true;
            System.Windows.MessageBox.Show(
                $"Error:\n{args.Exception.Message}",
                "CozyDesk",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        };

        _overlayWindow = new OverlayWindow();
        _overlayWindow.Show();

        _mainWindow = new MainWindow();
        _mainWindow.SettingsChanged += s => _overlayWindow?.ApplySettings(s);
        _mainWindow.ExitRequested += ShutdownApp;
        _mainWindow.Show();

        SetupTrayIcon();
    }

    private void SetupTrayIcon()
    {
        _generatedIcon = CreateTrayIcon();

        var menu = new Forms.ContextMenuStrip();
        menu.Items.Add(Loc.TrayShow, null, (_, _) => ShowMainWindow());
        menu.Items.Add(new Forms.ToolStripSeparator());
        menu.Items.Add(Loc.PresetWinter, null, (_, _) => _mainWindow?.ApplyPreset("winter"));
        menu.Items.Add(Loc.PresetNight, null, (_, _) => _mainWindow?.ApplyPreset("night"));
        menu.Items.Add(Loc.PresetRain, null, (_, _) => _mainWindow?.ApplyPreset("rain"));
        menu.Items.Add(Loc.PresetSakura, null, (_, _) => _mainWindow?.ApplyPreset("sakura"));
        menu.Items.Add(new Forms.ToolStripSeparator());
        menu.Items.Add(Loc.TrayReset, null, (_, _) => _mainWindow?.ApplyPreset("reset"));
        menu.Items.Add(Loc.TrayExit, null, (_, _) => ShutdownApp());

        _trayIcon = new Forms.NotifyIcon
        {
            Icon = _generatedIcon,
            Text = "CozyDesk",
            ContextMenuStrip = menu,
            Visible = true
        };
        _trayIcon.Click += (_, e) =>
        {
            if (e is Forms.MouseEventArgs me && me.Button == Forms.MouseButtons.Left)
                ShowMainWindow();
        };
    }

    private void ShowMainWindow()
    {
        if (_mainWindow == null) return;
        _mainWindow.Show();
        _mainWindow.Activate();
    }

    private static Icon CreateTrayIcon()
    {
        using var bmp = new Bitmap(32, 32);
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.Clear(Color.Transparent);

        // Dark purple rounded badge
        using var bg = new SolidBrush(Color.FromArgb(18, 16, 26));
        using var border = new Pen(Color.FromArgb(167, 139, 250), 2);
        g.FillEllipse(bg, 2, 2, 28, 28);
        g.DrawEllipse(border, 2, 2, 28, 28);

        // Little snowflake / star dots
        using var white = new SolidBrush(Color.White);
        using var purple = new SolidBrush(Color.FromArgb(167, 139, 250));
        g.FillEllipse(white, 13, 8, 6, 6);
        g.FillEllipse(purple, 9, 17, 5, 5);
        g.FillEllipse(white, 19, 16, 4, 4);

        return Icon.FromHandle(bmp.GetHicon());
    }

    private void ShutdownApp()
    {
        if (_trayIcon != null)
        {
            _trayIcon.Visible = false;
            _trayIcon.Dispose();
            _trayIcon = null;
        }
        _generatedIcon?.Dispose();
        _mainWindow?.Close();
        _overlayWindow?.Close();
        Shutdown();
    }
}
