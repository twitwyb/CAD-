using System.Text.RegularExpressions;
using AutoCADUninstaller.Helpers;
using AutoCADUninstaller.Models;
using AutoCADUninstaller.Vendors;
using Microsoft.Win32;

namespace AutoCADUninstaller.Services;

/// <summary>
/// 环境变量清理
/// </summary>
public static class EnvironmentCleaner
{
    /// <summary>
    /// 清理 PATH 环境变量中所有 CAD 厂商的条目
    /// </summary>
    public static void CleanAll(Action<string>? log = null)
    {
        var vendors = VendorRegistry.GetAll();
        var allKeywords = vendors.SelectMany(v => v.EnvPathKeywords)
            .Where(k => !string.IsNullOrEmpty(k))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        CleanByKeywords(allKeywords, log);
    }

    /// <summary>
    /// 清理指定厂商的环境变量
    /// </summary>
    public static void CleanByVendor(VendorDef vendor, Action<string>? log = null)
    {
        CleanByKeywords(vendor.EnvPathKeywords, log);
    }

    private static void CleanByKeywords(string[] keywords, Action<string>? log)
    {
        if (keywords.Length == 0) return;

        try
        {
            // 方式1: 直接写注册表
            try
            {
                using var envKey = Registry.LocalMachine.OpenSubKey(
                    @"SYSTEM\CurrentControlSet\Control\Session Manager\Environment", true);
                if (envKey != null)
                {
                    var currentPath = envKey.GetValue("Path") as string ?? "";
                    if (keywords.Any(k => currentPath.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0))
                    {
                        var entries = currentPath.Split(';', StringSplitOptions.RemoveEmptyEntries);
                        var cleaned = entries.Where(e =>
                            !keywords.Any(k => e.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0)).ToList();

                        if (cleaned.Count < entries.Length)
                        {
                            envKey.SetValue("Path", string.Join(";", cleaned), RegistryValueKind.ExpandString);
                            log?.Invoke($"   ✔ 清理 PATH 环境变量中的 CAD 条目 (移除 {entries.Length - cleaned.Count} 条)");
                        }
                    }
                    return;
                }
            }
            catch
            {
                // 权限不足，使用 reg 命令备用
            }

            // 方式2: 使用 reg 命令
            var regPath = @"HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\Environment";
            var output = ProcessHelper.Run("reg", $"query \"{regPath}\" /v Path", true);
            if (string.IsNullOrEmpty(output)) return;

            var hasMatch = keywords.Any(k => output.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0);
            if (!hasMatch) return;

            var match = Regex.Match(output, @"Path\s+REG_\w+\s+(.+)", RegexOptions.Singleline);
            if (!match.Success) return;

            var pathValue = match.Groups[1].Value.Trim();
            var entries2 = pathValue.Split(';', StringSplitOptions.RemoveEmptyEntries);
            var cleaned2 = entries2.Where(e =>
                !keywords.Any(k => e.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0)).ToList();

            if (cleaned2.Count < entries2.Length)
            {
                var newPath = string.Join(";", cleaned2);
                var result = ProcessHelper.Run("reg",
                    $"add \"{regPath}\" /v Path /t REG_EXPAND_SZ /d \"{newPath}\" /f", true);
                log?.Invoke(result.IndexOf("成功", StringComparison.OrdinalIgnoreCase) >= 0
                    ? $"   ✔ 清理 PATH 环境变量中的 CAD 条目 (移除 {entries2.Length - cleaned2.Count} 条)"
                    : $"   ⚠ 清理环境变量失败，请手动检查 PATH");
            }
        }
        catch (Exception ex)
        {
            log?.Invoke($"   ⚠ 清理环境变量时出错: {ex.Message}");
        }
    }
}
