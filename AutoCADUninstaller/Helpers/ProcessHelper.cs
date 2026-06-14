using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;

namespace AutoCADUninstaller.Helpers;

/// <summary>
/// 进程运行辅助方法
/// </summary>
public static class ProcessHelper
{
    /// <summary>
    /// 运行命令并返回输出
    /// </summary>
    public static string Run(string fileName, string arguments, bool captureOutput = true, int timeoutMs = 30000)
    {
        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                UseShellExecute = false,
                RedirectStandardOutput = captureOutput,
                RedirectStandardError = captureOutput,
                StandardOutputEncoding = Encoding.GetEncoding(0),
                StandardErrorEncoding = Encoding.GetEncoding(0),
                CreateNoWindow = true
            };
            using var proc = Process.Start(psi);
            if (proc == null) return "";
            proc.WaitForExit(timeoutMs);
            return captureOutput ? proc.StandardOutput.ReadToEnd() : "";
        }
        catch
        {
            return "";
        }
    }

    /// <summary>
    /// 异步运行命令并返回退出码
    /// </summary>
    public static async Task<int> RunAsync(string fileName, string arguments, int timeoutMs = 300000)
    {
        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardOutputEncoding = Encoding.GetEncoding(0),
                StandardErrorEncoding = Encoding.GetEncoding(0),
                CreateNoWindow = true
            };
            using var proc = Process.Start(psi);
            if (proc == null) return -1;
            using var cts = new CancellationTokenSource(timeoutMs);
            try { await proc.WaitForExitAsync(cts.Token); }
            catch (OperationCanceledException) { proc.Kill(true); return -1; }
            return proc.ExitCode;
        }
        catch
        {
            return -1;
        }
    }

    /// <summary>
    /// 以管理员权限运行命令
    /// </summary>
    public static string RunElevated(string fileName, string arguments, bool captureOutput = true)
    {
        try
        {
            var escapedCmd = fileName.Replace("'", "''");
            var escapedArgs = arguments.Replace("'", "''");
            var psCommand = captureOutput
                ? $"$p = Start-Process -FilePath '{escapedCmd}' -ArgumentList '{escapedArgs}' -Verb RunAs -Wait -PassThru; Write-Output \"ExitCode:$($p.ExitCode)\""
                : $"Start-Process -FilePath '{escapedCmd}' -ArgumentList '{escapedArgs}' -Verb RunAs -Wait";

            var psi = new ProcessStartInfo
            {
                FileName = "powershell.exe",
                Arguments = $"-NoProfile -ExecutionPolicy Bypass -Command \"{psCommand}\"",
                UseShellExecute = false,
                RedirectStandardOutput = captureOutput,
                RedirectStandardError = captureOutput,
                CreateNoWindow = true
            };
            using var proc = Process.Start(psi);
            if (proc == null) return "";
            proc.WaitForExit(60000);
            return captureOutput ? proc.StandardOutput.ReadToEnd() : "";
        }
        catch
        {
            return "";
        }
    }

    /// <summary>
    /// 检测乱码文本（高比例不可打印字符）
    /// </summary>
    public static bool IsGarbledText(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return true;
        int garbled = 0;
        foreach (var c in text)
        {
            if (c == '?' || c == '�' || (c >= 0xE000 && c <= 0xF8FF) ||
                (c >= 0x7F && c <= 0x9F) || c == '\0')
                garbled++;
        }
        return garbled > text.Length * 0.3;
    }

    /// <summary>
    /// 匹配进程名（精确或子串）
    /// </summary>
    public static bool MatchesProcess(string processName, string[] exact, string[] patterns)
    {
        if (exact.Any(k => processName.Equals(k, StringComparison.OrdinalIgnoreCase)))
            return true;
        if (patterns.Any(k => processName.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0))
            return true;
        return false;
    }
}
