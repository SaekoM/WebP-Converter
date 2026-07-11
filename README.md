# WebP Converter

A simple Windows desktop app (WinForms, .NET 9) for converting `.mp4` videos into
animated **WebP** or **AV1** (`.mkv`) files. Drag a video in, pick your settings, and
convert — encoding is handled by a bundled copy of FFmpeg.

## Features

- **Drag & drop** one or more `.mp4` files onto the window.
- **Output formats:**
  - `WEBP` — lossless animated WebP.
  - `AV1` — AV1 video in an `.mkv` container (via `libsvtav1`), with a selectable
    encoder preset (quality/speed trade-off).
- Automatically reads each video's width, height, and frame rate with `ffprobe`.
- **Scaled resolution** options derived from the source aspect ratio (original,
  1080p, 720p, 480p, 360p, 180p, 90p), always with even dimensions.
- **Frame rate** options capped at the source frame rate.
- Live per-file progress bar and status while encoding.

## Requirements

- Windows
- [.NET 9 SDK](https://dotnet.microsoft.com/download) (to build)
- FFmpeg binaries — see below

## FFmpeg binaries

The app expects `ffmpeg.exe`, `ffprobe.exe`, and `ffplay.exe` in an `ffmpeg/` folder
next to the executable (they are copied to the build output automatically).

These binaries are **not committed to the repository** (they're listed in
`.gitignore`). Download a Windows build of FFmpeg — e.g. from
[gyan.dev](https://www.gyan.dev/ffmpeg/builds/) or
[BtbN](https://github.com/BtbN/FFmpeg-Builds/releases) — and place the three `.exe`
files in:

```
WebP Converter/ffmpeg/
├── ffmpeg.exe
├── ffprobe.exe
└── ffplay.exe
```

## Build & run

```sh
dotnet build "WebP Converter.sln"
dotnet run --project "WebP Converter"
```

Or open `WebP Converter.sln` in Visual Studio and run.

## Usage

1. Launch the app.
2. Drag one or more `.mp4` files onto the drop zone.
3. Choose the output **Type**, **Resolution**, and **Frame Rate**
   (and **Quality** preset for AV1).
4. Click **Convert**. Output files are written next to the source videos.
