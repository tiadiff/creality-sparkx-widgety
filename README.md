# Creality SparkX i7 widget for the Windows system tray

[![Latest release](https://img.shields.io/github/v/release/tiadiff/creality-sparkx-widgety)](https://github.com/tiadiff/creality-sparkx-widgety/releases/latest)
![Windows 10 and 11](https://img.shields.io/badge/Windows-10%20%7C%2011-0078D6)
[![MIT license](https://img.shields.io/badge/license-MIT-blue)](LICENSE)

How is the print going? Click the icon near the clock and see it: progress, time left, layer, temperatures and filaments of your 3D printer, without opening a browser or the slicer. Click anywhere else and the widget disappears.

It was made for the **Creality SparkX i7** and reads the printer through **Moonraker**, the interface of Klipper. It never sends commands, so it cannot disturb a print.

<img src="docs/images/creality-sparkx-i7-tray-widget.png" width="507" alt="Widget of the Creality SparkX i7 above the Windows taskbar: progress, end time, layer, speed, CFS filaments and temperatures">

*Version 1.0. The current version shows the same information in a simpler dark style.*

**[Download](https://github.com/tiadiff/creality-sparkx-widgety/releases/latest)** · [Get started](#get-started) · [Good to know](#good-to-know) · [Changes](CHANGELOG.md) · [Technical reference](docs/technical-reference.md)

## What it shows

- **Progress and time:** percentage, elapsed and remaining time, and the hour when the print should end, based on the estimate of the slicer.
- **What the printer is doing:** heating, leveling, cleaning the nozzle, first layer, printing, changing filament, prime tower, paused.
- **Layer, height and speed.**
- **Temperatures** of nozzle, bed and chamber (or of the board, if there is no chamber sensor), and the cooling fan.
- **CFS filaments:** color and material of the four slots, with the one in use.

## Get started

1. Install the [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0).
2. Download the ZIP from the [latest release](https://github.com/tiadiff/creality-sparkx-widgety/releases/latest), extract it and start `CrealitySparkXWidget.exe`.
3. Click the printer icon near the clock.

The widget looks for the printer on your network and remembers its address. If it does not find it, open the settings and type the IP address. The port of Moonraker is normally 7125.

The settings also have *Avvia con Windows*, to start it at login, and *Modalità demo*, to see it at work without a printer. The interface is in Italian.

## Good to know

- PC and printer must be on the same network. If the printer is never found, check that `http://<address of the printer>:7125` opens in a browser.
- Other Klipper printers with Moonraker may work too. The parts that depend on Creality, such as the CFS, stay empty.
- Settings and log are in `%APPDATA%\CrealitySparkXWidget`.

## Build from source

You need Windows and the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```powershell
git clone https://github.com/tiadiff/creality-sparkx-widgety.git
cd creality-sparkx-widgety
dotnet run --project CrealitySparkXWidget.csproj -c Release
```

Written in C# with WPF. The [technical reference](docs/technical-reference.md) explains the Moonraker objects that are read, how the activity of the printer is recognized and how the CFS data are decoded.

## Contributing

Does it work with your printer? Does it not? [Open an issue](https://github.com/tiadiff/creality-sparkx-widgety/issues) with the model and what you see.

## More for the Creality SparkX i7

[**Awesome SparkX i7**](https://github.com/tiadiff/awesome-sparkx-i7) collects the tools, models and guides that everybody has made for this printer. These are mine:

| Project | What it is for |
| :--- | :--- |
| [CronoPrint](https://github.com/tiadiff/Creality-SparkX-CronoPrint) | Print history, costs, filament spools, statistics and maintenance |
| [Vision AI](https://github.com/tiadiff/Creality-Print-VisionAI) | Spaghetti detection and a sharper camera inside Creality Print |
| [Melody Studio](https://github.com/tiadiff/Creality-PrintMelody) | Your own start, end and alert sounds |
| [Pen Plotter Studio](https://github.com/tiadiff/Creality-SparkX-PenPlotter) | Drawings on paper, with a pen beside the nozzle |
| [Creality Print optimizer](https://github.com/tiadiff/Creality-SparkX-Optimizer) | Fixes for slow startup, freezes and crashes of Creality Print 7.3 |
| [CAD and STL models](https://github.com/tiadiff/SPARKX-i7-CFS-Nano-CAD-Files) | The printer with and without CFS Nano, for FreeCAD and Blender |

## License

[MIT](LICENSE). Creality and SparkX are trademarks of Shenzhen Creality 3D Technology Co., Ltd. This project is not affiliated with Creality.
