// Chrome のボタン用に ytmpv51: リンクを YtMpv51.exe に関連付ける (HKCU\Software\Classes\ytmpv51)。
// 今のユーザーだけに登録するので管理者権限は不要。ダブルクリックで実行する。
// 結果は同じフォルダの setup_result.txt にも書く。--quiet を付けるとメッセージを出さない。
using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;

static class Setup
{
    const string Title = "Play in 5.1 - Setup";
    const string Key = @"Software\Classes\ytmpv51";

    static int Main(string[] args)
    {
        bool quiet = Array.IndexOf(args, "--quiet") >= 0;
        string yt = Path.Combine(Tools.Root, @"YtMpv51\YtMpv51.exe");
        string mpv = Tools.Find("mpv.exe", "mpv-player.mpv*");
        var sb = new StringBuilder();
        int code = 0;
        try
        {
            if (!File.Exists(yt)) throw new FileNotFoundException("YtMpv51.exe was not found. Run build.ps1 first.\n" + yt);
            using (RegistryKey k = Registry.CurrentUser.CreateSubKey(Key))
            {
                k.SetValue("", "URL:YouTube 5.1ch (mpv)");
                k.SetValue("URL Protocol", "");
            }
            using (RegistryKey k = Registry.CurrentUser.CreateSubKey(Key + @"\DefaultIcon"))
                k.SetValue("", "\"" + (mpv ?? yt) + "\",0");
            using (RegistryKey k = Registry.CurrentUser.CreateSubKey(Key + @"\shell\open\command"))
                k.SetValue("", "\"" + yt + "\" \"%1\"");
            sb.AppendLine("OK");
        }
        catch (Exception ex)
        {
            sb.AppendLine("ERROR: " + ex.Message);
            code = 1;
        }

        using (RegistryKey k = Registry.CurrentUser.OpenSubKey(Key + @"\shell\open\command"))
            sb.AppendLine("ytmpv51 command = " + (k == null ? "(none)" : k.GetValue("")));
        sb.AppendLine("mpv             = " + (mpv ?? "(not found - winget install mpv-player.mpv-CI.MSVC)"));
        sb.AppendLine("yt-dlp          = " + (Tools.Find("yt-dlp.exe", "yt-dlp.yt-dlp_*") ?? "(not found - winget install yt-dlp.yt-dlp)"));
        sb.AppendLine("deno            = " + (Tools.Find("deno.exe", "DenoLand.Deno_*") ?? "(not found - winget install DenoLand.Deno)"));

        File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "setup_result.txt"), sb.ToString());
        if (!quiet)
            MessageBox.Show((code == 0 ? "The \"Play in 5.1\" button is ready to use.\n\n" : "Setup failed.\n\n") + sb, Title,
                MessageBoxButtons.OK, code == 0 ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        return code;
    }
}
