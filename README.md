# MediaElement Windows captions repro

A small .NET MAUI app that shows a bug in the `MediaElement` of the [.NET MAUI Community Toolkit](https://github.com/CommunityToolkit/Maui) on Windows: the captions menu lists the caption tracks of a video, but the text of the track you choose never appears.

The app uses the released package [CommunityToolkit.Maui.MediaElement](https://www.nuget.org/packages/CommunityToolkit.Maui.MediaElement) 13.0.0 and only public API.

## Run it

Requirements: Windows 10 1809 or later, and the .NET 11 SDK with the MAUI workload.

```
dotnet run --project src/CaptionsRepro/CaptionsRepro.csproj
```

You can also open `src/CaptionsRepro/CaptionsRepro.csproj` in Visual Studio and press F5. The app is unpackaged, so no certificate is needed.

1. Press **2. MKV from a resource**.
1. Press the captions button (CC) of the player and choose **English**.
1. Do the same with **3. Same MKV from a stream**, and with **1. HLS from a URL** (needs internet access).

## Result

| Video | Tracks in the captions menu | Caption text |
| --- | --- | --- |
| 1. HLS from a URL | Yes | **Never appears** |
| 2. MKV from a resource | Yes | **Never appears** |
| 3. Same MKV from a stream | Yes | Appears |

**Expected:** the text of the chosen track appears for all three videos.

## Environment used

- CommunityToolkit.Maui.MediaElement 13.0.0
- .NET MAUI 11.0.10, .NET SDK 11.0.101
- Windows 11 Pro 10.0.26300

`captions.mkv` was generated with ffmpeg (`testsrc`, 20 seconds, an English and a French SRT track). The HLS video is Apple's public "BipBop" example stream.
