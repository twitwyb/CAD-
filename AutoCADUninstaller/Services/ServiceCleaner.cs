using System.Text.RegularExpressions;
using AutoCADUninstaller.Helpers;
using AutoCADUninstaller.Models;
using AutoCADUninstaller.Vendors;

namespace AutoCADUninstaller.Services;

/// <summary>
/// Windows 服务清理
/// </summary>
public static class ServiceCleaner
{
    /// <summary>
    /// 清理所有已知 CAD 厂商的 Windows 服务
    /// </summary>
    public static void CleanAll(Action<string>? log = null)
    {
        var vendors = VendorRegistry.GetAll();
        var allPatterns = vendors.SelectMany(v => v.Services)
            .Where(s => !string.IsNullOrEmpty(s))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        CleanByPatterns(allPatterns, log);
    }

    /// <summary>
    /// 清理指定厂商的服务
    /// </summary>
    public static void CleanByVendor(VendorDef vendor, Action<string>? log = null)
    {
        CleanByPatterns(vendor.Services, log);
    }

    private static void CleanByPatterns(string[] patterns, Action<string>? log)
    {
        if (patterns.Length == 0) return;

        try
        {
            // 使用 sc query 枚举所有服务
            var output = ProcessHelper.Run("sc", "query type= service state= all bufsize= 16384", true);
            if (string.IsNullOrEmpty(output))
            {
                log?.Invoke("   ⚠ 无法枚举服务");
                return;
            }

            var serviceNameRegex = new Regex(@"SERVICE_NAME:\s+(\S+)", RegexOptions.Multiline);
            var matches = serviceNameRegex.Matches(output);

            foreach (Match m in matches)
            {
                var serviceName = m.Groups[1].Value;
                var isMatch = patterns.Any(p =>
                    serviceName.IndexOf(p, StringComparison.OrdinalIgnoreCase) >= 0);

                if (!isMatch) continue;

                // 获取服务详情确认
                var detail = ProcessHelper.Run("sc", $"qc \"{serviceName}\"", true);
                var binPath = "";
                var binMatch = Regex.Match(detail, @"BINARY_PATH_NAME\s*:\s*(.+)");
                if (binMatch.Success) binPath = binMatch.Groups[1].Value.Trim();

                // 确认是 CAD 相关服务
                var isCadService = patterns.Any(p =>
                    serviceName.IndexOf(p, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    patterns.Any(p =>
                    binPath.IndexOf(p, StringComparison.OrdinalIgnoreCase) >= 0);

                if (!isCadService) continue;

                // 停止并删除服务
                ProcessHelper.Run("sc", $"stop \"{serviceName}\"", false);
                Thread.Sleep(500);
                ProcessHelper.Run("sc", $"delete \"{serviceName}\"", false);
                log?.Invoke($"   ✔ 删除服务: {serviceName}");
            }
        }
        catch (Exception ex)
        {
            log?.Invoke($"   ⚠ 清理服务时出错: {ex.Message}");
        }
    }
}
