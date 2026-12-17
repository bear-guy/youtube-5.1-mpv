// YtMpv51.exe と Setup.exe の共通部分: フォルダの場所と、winget で入れたプログラムの検索。
// 呼び出し元のプロセスの PATH は古いことがある (Chrome は起動したときの PATH のまま) ので、
// winget のインストール先 → winget のリンク → ユーザーとシステムの PATH の順に探す。

using System;
using System.IO;

static class Tools
{
    // このリポジトリのフォルダ (YtMpv51\ や Setup\ の一つ上)
    public static string Root
    {
        get { return Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..")); }
    }

    // exe: 探すファイル名 (例 "mpv.exe")、package: winget のパッケージフォルダ名のパターン (例 "mpv-player.mpv*")
    public static string Find(string exe, string package)
    {
        string winget = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Microsoft\WinGet");
        try
        {
            string packages = Path.Combine(winget, "Packages");
            if (Directory.Exists(packages))
                foreach (string dir in Directory.GetDirectories(packages, package))
                {
                    string p = Path.Combine(dir, exe);
                    if (File.Exists(p)) return p;
                }
        }
        catch (Exception) { }

        string link = Path.Combine(winget, Path.Combine("Links", exe));
        if (File.Exists(link)) return link;

        string path = Environment.GetEnvironmentVariable("Path", EnvironmentVariableTarget.User) + ";" +
                      Environment.GetEnvironmentVariable("Path", EnvironmentVariableTarget.Machine) + ";" +
                      Environment.GetEnvironmentVariable("Path");
        foreach (string d in path.Split(';'))
        {
            string dir = d.Trim().Trim('"');
            if (dir.Length == 0) continue;
            try
            {
                string p = Path.Combine(Environment.ExpandEnvironmentVariables(dir), exe);
                if (File.Exists(p)) return p;
            }
            catch (Exception) { }
        }
        return null;
    }
}
