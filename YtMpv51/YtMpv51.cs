// YtMpv51: Chrome のブックマークボタンから呼ばれ、YouTube 動画を mpv でサラウンド再生する。
// 受け取る URL の形式: ytmpv51:<動画ID 11文字>/<開始秒>
// 動画 ID と秒数だけを取り出して検証し、mpv には YouTube の正規 URL だけを渡す
// (どんなページから呼ばれても、YouTube 以外の URL や mpv のオプションは渡らない)。
// mpv の設定はこのリポジトリの mpv\ フォルダを使う。mpv・yt-dlp・Deno の場所は実行時に探す (Tools.cs)。

using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

static class YtMpv51
{
    const string Title = "Play in 5.1";

    [STAThread]
    static int Main(string[] args)
    {
        string raw = args.Length > 0 ? args[0] : "";
        bool dryRun = Array.IndexOf(args, "--dry-run") >= 0;
        string dir = AppDomain.CurrentDomain.BaseDirectory;

        Match m = Regex.Match(raw, @"^ytmpv51:/{0,2}([A-Za-z0-9_-]{11})(?:/(\d{1,6}))?/?$", RegexOptions.IgnoreCase);
        if (!m.Success)
        {
            string shown = raw.Length > 200 ? raw.Substring(0, 200) + "..." : raw;
            if (!dryRun) MessageBox.Show("Press the button while a YouTube video page is open.\n\nReceived: " + shown, Title);
            File.WriteAllText(Path.Combine(dir, "last_command.txt"), "rejected: " + shown);
            return 1;
        }

        string id = m.Groups[1].Value;
        string start = m.Groups[2].Success ? m.Groups[2].Value : "0";

        string configDir = Path.Combine(Tools.Root, "mpv");
        string mpv = Tools.Find("mpv.exe", "mpv-player.mpv*");
        string ytdlp = Tools.Find("yt-dlp.exe", "yt-dlp.yt-dlp_*");
        string deno = Tools.Find("deno.exe", "DenoLand.Deno_*");

        var a = new StringBuilder();
        a.Append("--config-dir=\"" + configDir + "\"");
        // yt-dlp の場所 (mpv が古い PATH で探して見つからないことがないように)
        if (ytdlp != null) a.Append(" \"--script-opts-append=ytdl_hook-ytdl_path=" + ytdlp + "\"");
        // Deno: YouTube の Dolby Digital / Dolby Digital Plus のトラックを yt-dlp が取得するのに必要
        if (deno != null) a.Append(" \"--ytdl-raw-options-append=js-runtimes=deno:" + deno + "\"");
        a.Append(" --force-window=immediate --fs --start=" + start);
        a.Append(" -- \"https://www.youtube.com/watch?v=" + id + "\"");
        string arguments = a.ToString();

        File.WriteAllText(Path.Combine(dir, "last_command.txt"), "\"" + (mpv ?? "mpv.exe") + "\" " + arguments);
        if (dryRun) return 0;

        if (mpv == null)
        {
            MessageBox.Show("mpv was not found. Install it with:\n\nwinget install mpv-player.mpv-CI.MSVC", Title);
            return 2;
        }
        if (!Directory.Exists(configDir))
        {
            MessageBox.Show("The mpv settings folder was not found:\n" + configDir, Title);
            return 2;
        }

        ProcessStartInfo psi = new ProcessStartInfo(mpv, arguments);
        psi.UseShellExecute = false;
        Process.Start(psi);
        return 0;
    }
}
