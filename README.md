# Play YouTube in 5.1

A **▶ Play in 5.1** button for Chrome's bookmarks bar. It hands the YouTube video you are
watching to [mpv](https://mpv.io/), which plays it with YouTube's 5.1 surround track, so the
rear speakers work too.

## Why

For some videos YouTube offers 5.1 audio, but only as Dolby Digital (AC-3, itag 380) or
Dolby Digital Plus (E-AC-3, itag 328). Chrome and Edge on Windows can't decode either, so they
always play the stereo Opus track. Apple TV and other devices with Dolby decoders get the 5.1
track. mpv with yt-dlp can fetch the Dolby track and send all channels to Windows (and over HDMI
to a TV or soundbar).

## How it works

1. The bookmarklet reads the video ID and the current position, pauses the video in Chrome and
   opens `ytmpv51:<video ID>/<seconds>`.
2. Windows passes that link to `YtMpv51.exe`. It accepts only an 11-character video ID and a
   number of seconds, so a web page can't make it open anything other than a YouTube video.
3. `YtMpv51.exe` starts mpv full screen with the settings in `mpv\`, at the same position.
   It finds mpv, yt-dlp and Deno itself, so they work even when Chrome's PATH is out of date.
4. mpv picks the best video up to 4K and an audio track with more than 2 channels if there is
   one, otherwise the best stereo track. A message shows the title and whether the sound is
   5.1 or stereo. The window closes at the end of the video.

## Setup

1. Install the players (no admin rights needed):

   ```powershell
   winget install mpv-player.mpv-CI.MSVC
   winget install yt-dlp.yt-dlp
   winget install DenoLand.Deno
   ```

   Deno is needed: without a JavaScript runtime, yt-dlp doesn't see YouTube's Dolby tracks.

2. Install [uosc](https://github.com/tomasklaen/uosc) (the on-screen controls; tested with
   5.13.0): download `uosc.zip` from its releases page and extract it into `mpv\`, so that you
   get `mpv\scripts\uosc\` and `mpv\fonts\`. Without uosc, set `osc=yes` in `mpv\mpv.conf` to
   use mpv's own controls.

3. Build: `.\build.ps1` (uses the C# compiler of the .NET Framework that comes with Windows).

4. Double-click `Setup\Setup.exe`. It makes `ytmpv51:` links open `YtMpv51.exe`, for the
   current user only.

5. Open `YtMpv51\bookmarklet.html` in Chrome and drag the red button onto the bookmarks bar.
   The first time you use it, Chrome asks whether to open YtMpv51: tick *Always allow* and
   click *Open*.

## Use

Open a YouTube video and click **▶ Play in 5.1**. In mpv: `Space` pause, `F` full screen,
`← →` seek 5 s, `9 0` volume, right-click menu (audio track, quality, ...), `Q` quit.

Members-only and age-restricted videos can't be played. If videos stop working, update yt-dlp:
`winget upgrade yt-dlp.yt-dlp`.

## Files

| File | What it is |
| --- | --- |
| `YtMpv51\YtMpv51.cs` | Launcher for `ytmpv51:` links: checks the link and starts mpv |
| `YtMpv51\bookmarklet.html` | Page with the button to drag onto the bookmarks bar |
| `Setup\Setup.cs` | Registers the `ytmpv51:` link for the current user |
| `Tools.cs` | Shared: finds mpv, yt-dlp and Deno |
| `build.ps1` | Builds `YtMpv51.exe` and `Setup.exe` |
| `mpv\mpv.conf` | mpv settings: format choice, surround output, window |
| `mpv\input.conf` | Right-click opens the uosc menu |
| `mpv\script-opts\uosc.conf` | uosc settings (English, no extra title bar buttons) |
| `mpv\scripts\ytmpv51-ui.lua` | Loading, title / audio format and error messages |
| `YtMpv51\last_command.txt` | The last mpv command, for troubleshooting (written at run time) |
| `Setup\setup_result.txt` | What `Setup.exe` registered (written at run time) |

`YtMpv51.exe --dry-run "ytmpv51:<id>/<seconds>"` only writes `last_command.txt`.
