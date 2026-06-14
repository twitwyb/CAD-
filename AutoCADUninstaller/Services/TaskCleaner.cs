using AutoCADUninstaller.Helpers;
using AutoCADUninstaller.Models;
using AutoCADUninstaller.Vendors;

namespace AutoCADUninstaller.Services;

/// <summary>
/// 计划任务清理
/// </summary>
public static class TaskCleaner
{
    /// <summary>
    /// 清理所有已知 CAD 厂商的计划任务
    /// </summary>
    public static void CleanAll(Action<string>? log = null)
    {
        var vendors = VendorRegistry.GetAll();
        var allPatterns = vendors.SelectMany(v => v.ScheduledTasks)
            .Where(s => !string.IsNullOrEmpty(s))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        CleanByPatterns(allPatterns, log);
    }

    /// <summary>
    /// 清理指定厂商的计划任务
    /// </summary>
    public static void CleanByVendor(VendorDef vendor, Action<string>? log = null)
    {
        CleanByPatterns(vendor.ScheduledTasks, log);
    }

    private static void CleanByPatterns(string[] patterns, Action<string>? log)
    {
        if (patterns.Length == 0) return;

        try
        {
            var output = ProcessHelper.Run("schtasks", "/query /fo csv /nh", true);
            if (string.IsNullOrEmpty(output)) return;

            var lines = output.Split('\n');
            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                var isMatch = patterns.Any(p =>
                    line.IndexOf(p, StringComparison.OrdinalIgnoreCase) >= 0);

                if (!isMatch) continue;

                var taskName = line.Split(',')[0].Trim('"');
                if (!string.IsNullOrEmpty(taskName))
                {
                    ProcessHelper.Run("schtasks", $"/delete /tn \"{taskName}\" /f", false);
                    log?.Invoke($"   ✔ 删除计划任务: {taskName}");
                }
            }
        }
        catch (Exception ex)
        {
            log?.Invoke($"   ⚠ 清理计划任务时出错: {ex.Message}");
        }
    }
}
