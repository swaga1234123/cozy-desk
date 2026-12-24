<div align="center">

# CozyDesk

**Cozy desktop visuals, gentle snow & screen dimmer for Windows.**
<br/>
Built with **HTML / CSS / JavaScript (WebView2)** + **C# (.NET 10 / WPF)** + **WinAPI** — 100% click-through overlays that never get in the way of gaming or working.

<p>
  <a href="https://github.com/swaga1234123/cozy-desk/releases/latest">
    <img src="https://img.shields.io/github/v/release/swaga1234123/cozy-desk?label=Download&color=A78BFA&style=for-the-badge&logo=windows&logoColor=white" alt="Download Latest Release" />
  </a>
  <a href="https://github.com/swaga1234123/cozy-desk/releases">
    <img src="https://img.shields.io/github/downloads/swaga1234123/cozy-desk/total?color=2EA043&style=for-the-badge" alt="Total Downloads" />
  </a>
  <a href="https://github.com/swaga1234123/cozy-desk/stargazers">
    <img src="https://img.shields.io/github/stars/swaga1234123/cozy-desk?color=E3B341&style=for-the-badge" alt="GitHub Stars" />
  </a>
</p>

<p>
  <img src="https://img.shields.io/badge/UI-HTML%20%7C%20CSS%20%7C%20JS-A78BFA" alt="HTML CSS JS" />
  <img src="https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white" alt=".NET 10" />
  <img src="https://img.shields.io/badge/WebView2-Chromium-0078D6?logo=microsoftedge&logoColor=white" alt="WebView2" />
  <img src="https://img.shields.io/badge/Lang-EN%20%7C%20RU-C4B5FD" alt="EN | RU" />
  <img src="https://img.shields.io/badge/License-MIT-green" alt="MIT" />
</p>

**English** • [Русский](#-русский)

</div>

---

## Features

| Feature | Description |
| :--- | :--- |
| **Ambient Particle Overlays** | **Snow** (delicate & tiny), **Rain**, **Sakura petals**, and **Fireflies** at 60 FPS — or turn off for dimmer-only mode. |
| **100% Click-Through** | Uses WinAPI (`WS_EX_TRANSPARENT | WS_EX_LAYERED`) so you can click, code, and play right through the effects. |
| **Screen Dimmer** | Lower brightness **even below Windows minimum** (safe cap at 85%). |
| **Warm Night Tint & Vignette** | Soft amber filter for late-night eye comfort + cozy edge vignette. |
| **Modern Web UI** | Sleek purple **HTML / CSS / JS** interface powered by **WebView2** with a live mini preview canvas. |
| **1-Click Presets** | `Winter`, `Night`, `Rain`, `Sakura`, and `Reset` — also available right from the system tray! |
| **Auto Language** | Automatically detects **Russian** (RU/CIS Windows) or **English**. |

## Download & Run

1. Download **`CozyDesk-v1.0.0-win-x64.zip`** from **[Releases → Latest](https://github.com/swaga1234123/cozy-desk/releases/latest)**.
2. Unzip and run **`CozyDesk.exe`** — single standalone file (~72 MB), no .NET install needed!

> **Windows SmartScreen note:** Since this is a free, unsigned indie app, Windows may show a blue *"Windows protected your PC"* popup. Click **More info → Run anyway**.

## Build from Source

Requires [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) on Windows:

```powershell
dotnet publish -c Release -r win-x64 -o ./dist
```

---

## Русский

**Уютный визуал, мелкий снег и затемнение экрана для Windows.**
Сделан на **HTML / CSS / JavaScript (WebView2)** + **C# (.NET 10 / WPF)** + **WinAPI** — все эффекты полностью прозрачны для кликов и не мешают играть или работать.

### Что умеет

- **Живые эффекты (60 FPS):** деликатный мелкий **снег**, **дождь**, **лепестки сакуры** и **светлячки**.
- **100% click-through:** можно кликать, играть и писать код прямо сквозь оверлей.
- **Затемнение экрана (Dimmer):** понижает яркость **ниже минимума Windows** (безопасный лимит 85%).
- **Тёплый ночной фильтр и виньетка** по краям для уюта вечером.
- **Современный фиолетовый веб-интерфейс** на **HTML / CSS / JS** с живым мини-превью прямо в окне.
- **Пресеты в 1 клик:** `Зима`, `Ночь`, `Дождь`, `Сакура`, `Сброс` + управление из трея.
- **Автоопределение языка системы** (**RU / EN**).

### Скачать и запустить

1. Скачай **`CozyDesk-v1.0.0-win-x64.zip`** со страницы **[Releases → Latest](https://github.com/swaga1234123/cozy-desk/releases/latest)**.
2. Распакуй и запусти **`CozyDesk.exe`** — один автономный файл (~72 МБ), установка .NET не нужна!

---

<div align="center">

**Pairs great with [claude-desktop-pet](https://github.com/swaga1234123/claude-desktop-pet)!**

Licensed under the [MIT License](LICENSE).

</div>
