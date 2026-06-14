using System.IO;
using System.Text.RegularExpressions;
using AutoCADUninstaller.Helpers;
using AutoCADUninstaller.Models;
using AutoCADUninstaller.Vendors;
using Microsoft.Win32;

namespace AutoCADUninstaller.Services;

/// <summary>
/// 注册表深度清理 — 覆盖所有 CAD 相关注册表位置
/// </summary>
public static class RegistryCleaner
{
    /// <summary>
    /// 清理指定产品的注册表
    /// </summary>
    public static int CleanProduct(CadProduct product, Action<string>? log = null)
    {
        var deleted = 0;

        // 删除卸载键
        deleted += DeleteRegistryKey(product.RegistryRoot, product.RegistryKeyPath, log);

        var vendor = CadScanner.GetVendorDef(product.VendorName);
        if (vendor == null) return deleted;

        // 清理版本模板路径
        if (!string.IsNullOrEmpty(product.DetectedVersion))
        {
            foreach (var tpl in vendor.RegistryPathTemplates)
            {
                var expanded = tpl.Replace("{ver}", product.DetectedVersion);
                deleted += CleanRegistryTree(Registry.LocalMachine, expanded, vendor, log);
                deleted += CleanRegistryTree(Registry.CurrentUser, expanded, vendor, log);
            }
        }

        // 清理固定路径
        foreach (var regPath in vendor.FixedRegistryPaths)
        {
            deleted += CleanRegistryTree(Registry.LocalMachine, regPath, vendor, log);
            deleted += CleanRegistryTree(Registry.CurrentUser, regPath, vendor, log);
        }

        // 清理 Installer 产品
        deleted += CleanInstallerProducts(product.DisplayName, vendor.InstallerKeywords, log);

        // 清理 COM 注册
        deleted += CleanCOMRegistration(vendor.ComServerKeywords, log);

        return deleted;
    }

    /// <summary>
    /// 全局深度清理所有 CAD 厂商的注册表
    /// </summary>
    public static int CleanAllGlobal(Action<string>? log = null)
    {
        var vendors = VendorRegistry.GetAll();
        var deleted = 0;

        // 合并所有关键词
        var allKeywords = vendors.SelectMany(v => v.ScanKeywords)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
        var allComKeywords = vendors.SelectMany(v => v.ComServerKeywords)
            .Where(k => !string.IsNullOrEmpty(k))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        // 1. 清理 Uninstall 注册表中的残留
        deleted += CleanUninstallResidual(allKeywords, log);

        // 2. 清理 Installer 产品/特性/升级码
        deleted += CleanInstallerAll(allKeywords, log);

        // 3. 清理 COM 对象
        deleted += CleanCOMRegistration(allComKeywords, log);

        // 4. 清理类型库
        deleted += CleanTypeLibraries(allComKeywords, log);

        // 5. 清理 Shell 扩展
        deleted += CleanShellExtensions(allKeywords, log);

        // 6. 清理文件关联
        deleted += CleanFileAssociations(vendors, log);

        // 7. 清理防火墙规则
        deleted += CleanFirewallRules(allKeywords, log);

        // 8. 清理 HKCR 中的 CAD 对象
        deleted += CleanHKCR(allKeywords, log);

        // 9. 清理 MUI Cache
        deleted += CleanMUICache(allKeywords, log);

        // 10. 清理 App Paths
        deleted += CleanAppPaths(vendors, log);

        // 11. 清理 UserAssist
        deleted += CleanUserAssist(allKeywords, log);

        // 12. 清理 Recent Docs
        deleted += CleanRecentDocs(log);

        // 13. 清理 AutoPlay handlers
        deleted += CleanAutoPlayHandlers(allKeywords, log);

        // 14. 清理启动项
        deleted += CleanStartupEntries(allKeywords, log);

        // 15. 清理 Windows Error Reporting
        deleted += CleanWER(allKeywords, log);

        // 16. 清理 Autodesk 专用注册表
        deleted += CleanAutodeskRegistry(log);

        return deleted;
    }

    // ============================================================
    //  清理 Uninstall 注册表残留
    // ============================================================
    private static int CleanUninstallResidual(string[] keywords, Action<string>? log)
    {
        var deleted = 0;
        string[] paths =
        [
            @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall",
            @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall",
        ];

        foreach (var path in paths)
        {
            foreach (var root in new[] { Registry.LocalMachine, Registry.CurrentUser })
            {
                try
                {
                    using var key = root.OpenSubKey(path, true);
                    if (key == null) continue;

                    foreach (var subName in key.GetSubKeyNames())
                    {
                        try
                        {
                            using var sub = key.OpenSubKey(subName);
                            if (sub == null) continue;

                            var dn = sub.GetValue("DisplayName") as string ?? "";
                            var pub = sub.GetValue("Publisher") as string ?? "";
                            var text = $"{dn} {pub}";

                            var isMatch = keywords.Any(k =>
                                text.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0);

                            if (isMatch)
                            {
                                // 检查是否还有有效卸载信息
                                var uninstallStr = sub.GetValue("UninstallString") as string;
                                if (string.IsNullOrEmpty(uninstallStr))
                                {
                                    key.DeleteSubKeyTree(subName, false);
                                    log?.Invoke($"   ✔ 清理残留卸载键: {subName}");
                                    deleted++;
                                }
                            }
                        }
                        catch { }
                    }
                }
                catch { }
            }
        }
        return deleted;
    }

    // ============================================================
    //  清理 Installer 产品/特性/升级码
    // ============================================================
    private static int CleanInstallerAll(string[] keywords, Action<string>? log)
    {
        var deleted = 0;
        string[] installerPaths =
        [
            @"SOFTWARE\Classes\Installer\Products",
            @"SOFTWARE\Classes\Installer\Features",
            @"SOFTWARE\Classes\Installer\UpgradeCodes",
        ];

        foreach (var installerPath in installerPaths)
        {
            try
            {
                using var key = Registry.LocalMachine.OpenSubKey(installerPath, true);
                if (key == null) continue;

                foreach (var subName in key.GetSubKeyNames())
                {
                    try
                    {
                        using var sub = key.OpenSubKey(subName);
                        var productName = sub?.GetValue("ProductName") as string ?? "";

                        var isMatch = keywords.Any(k =>
                            productName.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0);

                        if (isMatch)
                        {
                            key.DeleteSubKeyTree(subName, false);
                            log?.Invoke($"   ✔ 清理 Installer: {productName}");
                            deleted++;
                        }
                    }
                    catch { }
                }
            }
            catch { }
        }
        return deleted;
    }

    // ============================================================
    //  清理 COM 对象（CLSIDs）
    // ============================================================
    private static int CleanCOMRegistration(string[] keywords, Action<string>? log)
    {
        if (keywords.Length == 0) return 0;
        var deleted = 0;

        string[] clsidPaths =
        [
            @"SOFTWARE\Classes\CLSID",
            @"SOFTWARE\Classes\WOW6432Node\CLSID",
            @"SOFTWARE\Wow6432Node\Classes\CLSID",
        ];

        foreach (var clsidPath in clsidPaths)
        {
            try
            {
                using var key = Registry.LocalMachine.OpenSubKey(clsidPath, true);
                if (key == null) continue;

                foreach (var guid in key.GetSubKeyNames())
                {
                    try
                    {
                        using var clsid = key.OpenSubKey(guid);
                        if (clsid == null) continue;

                        // 检查 InprocServer32
                        var inproc = clsid.OpenSubKey("InprocServer32");
                        var path = inproc?.GetValue("") as string ?? "";
                        inproc?.Close();

                        // 检查 LocalServer32
                        var local = clsid.OpenSubKey("LocalServer32");
                        var localPath = local?.GetValue("") as string ?? "";
                        local?.Close();

                        var allPaths = $"{path} {localPath}";

                        var isMatch = keywords.Any(k =>
                            allPaths.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0);

                        if (isMatch)
                        {
                            key.DeleteSubKeyTree(guid, false);
                            log?.Invoke($"   ✔ 清理 COM: {guid}");
                            deleted++;
                        }
                    }
                    catch { }
                }
            }
            catch { }
        }
        return deleted;
    }

    // ============================================================
    //  清理类型库
    // ============================================================
    private static int CleanTypeLibraries(string[] keywords, Action<string>? log)
    {
        if (keywords.Length == 0) return 0;
        var deleted = 0;

        try
        {
            using var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Classes\TypeLib", true);
            if (key == null) return 0;

            foreach (var libId in key.GetSubKeyNames())
            {
                try
                {
                    using var lib = key.OpenSubKey(libId);
                    if (lib == null) continue;

                    foreach (var version in lib.GetSubKeyNames())
                    {
                        try
                        {
                            using var ver = lib.OpenSubKey(version);
                            var desc = ver?.GetValue("") as string ?? "";

                            var isMatch = keywords.Any(k =>
                                desc.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0);

                            if (isMatch)
                            {
                                key.DeleteSubKeyTree(libId, false);
                                log?.Invoke($"   ✔ 清理类型库: {desc}");
                                deleted++;
                                break;
                            }
                        }
                        catch { }
                    }
                }
                catch { }
            }
        }
        catch { }
        return deleted;
    }

    // ============================================================
    //  清理 Shell 扩展
    // ============================================================
    private static int CleanShellExtensions(string[] keywords, Action<string>? log)
    {
        var deleted = 0;
        string[] shellPaths =
        [
            @"SOFTWARE\Microsoft\Windows\CurrentVersion\Shell Extensions\Approved",
            @"SOFTWARE\Microsoft\Windows\CurrentVersion\Shell Extensions\Blocked",
        ];

        foreach (var shellPath in shellPaths)
        {
            try
            {
                using var key = Registry.LocalMachine.OpenSubKey(shellPath, true);
                if (key == null) continue;

                foreach (var valueName in key.GetValueNames())
                {
                    var value = key.GetValue(valueName) as string ?? "";
                    var isMatch = keywords.Any(k =>
                        value.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0);

                    if (isMatch)
                    {
                        try
                        {
                            key.DeleteValue(valueName, false);
                            log?.Invoke($"   ✔ 清理 Shell 扩展: {value}");
                            deleted++;
                        }
                        catch { }
                    }
                }
            }
            catch { }
        }
        return deleted;
    }

    // ============================================================
    //  清理文件关联
    // ============================================================
    private static int CleanFileAssociations(List<VendorDef> vendors, Action<string>? log)
    {
        var deleted = 0;
        var extensions = vendors.SelectMany(v => v.FileAssociations)
            .Where(e => !string.IsNullOrEmpty(e))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        foreach (var ext in extensions)
        {
            try
            {
                // 清理 HKCU 中的文件关联
                using var key = Registry.CurrentUser.OpenSubKey(
                    $@"SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\FileExts\{ext}\OpenWithList", true);
                if (key == null) continue;

                foreach (var valueName in key.GetValueNames())
                {
                    var value = key.GetValue(valueName) as string ?? "";
                    var isMatch = vendors.Any(v =>
                        v.KillProcesses.Any(k =>
                            value.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0));

                    if (isMatch)
                    {
                        try
                        {
                            key.DeleteValue(valueName, false);
                            deleted++;
                        }
                        catch { }
                    }
                }
            }
            catch { }
        }
        if (deleted > 0) log?.Invoke($"   ✔ 清理文件关联: {deleted} 条");
        return deleted;
    }

    // ============================================================
    //  清理防火墙规则
    // ============================================================
    private static int CleanFirewallRules(string[] keywords, Action<string>? log)
    {
        var deleted = 0;
        try
        {
            string[] fwPaths =
            [
                @"SYSTEM\CurrentControlSet\Services\SharedAccess\Parameters\FirewallPolicy\FirewallRules",
                @"SYSTEM\CurrentControlSet\Services\SharedAccess\Parameters\FirewallPolicy\StandardProfile\AuthorizedApplications\List",
                @"SYSTEM\CurrentControlSet\Services\SharedAccess\Parameters\FirewallPolicy\DomainProfile\AuthorizedApplications\List",
            ];

            foreach (var fwPath in fwPaths)
            {
                try
                {
                    using var key = Registry.LocalMachine.OpenSubKey(fwPath, true);
                    if (key == null) continue;

                    foreach (var valueName in key.GetValueNames())
                    {
                        var value = key.GetValue(valueName) as string ?? "";
                        var isMatch = keywords.Any(k =>
                            value.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0);

                        if (isMatch)
                        {
                            try
                            {
                                key.DeleteValue(valueName, false);
                                log?.Invoke($"   ✔ 清理防火墙规则: {valueName[..Math.Min(40, valueName.Length)]}...");
                                deleted++;
                            }
                            catch { }
                        }
                    }
                }
                catch { }
            }
        }
        catch { }
        return deleted;
    }

    // ============================================================
    //  清理 HKCR
    // ============================================================
    private static int CleanHKCR(string[] keywords, Action<string>? log)
    {
        var deleted = 0;
        string[] hcrPaths =
        [
            @"SOFTWARE\Classes",
            @"SOFTWARE\Classes\WOW6432Node",
        ];

        foreach (var basePath in hcrPaths)
        {
            try
            {
                using var key = Registry.LocalMachine.OpenSubKey(basePath, true);
                if (key == null) continue;

                foreach (var subName in key.GetSubKeyNames())
                {
                    var isMatch = keywords.Any(k =>
                        subName.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0);

                    if (isMatch)
                    {
                        try
                        {
                            key.DeleteSubKeyTree(subName, false);
                            log?.Invoke($"   ✔ 清理 HKCR: {subName}");
                            deleted++;
                        }
                        catch { }
                    }
                }
            }
            catch { }
        }
        return deleted;
    }

    // ============================================================
    //  清理 MUI Cache
    // ============================================================
    private static int CleanMUICache(string[] keywords, Action<string>? log)
    {
        var deleted = 0;
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(
                @"SOFTWARE\Microsoft\Windows\ShellNoRoam\MUICache", true);
            if (key == null) return 0;

            foreach (var valueName in key.GetValueNames())
            {
                var isMatch = keywords.Any(k =>
                    valueName.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0);

                if (isMatch)
                {
                    try
                    {
                        key.DeleteValue(valueName, false);
                        deleted++;
                    }
                    catch { }
                }
            }
        }
        catch { }
        if (deleted > 0) log?.Invoke($"   ✔ 清理 MUI Cache: {deleted} 条");
        return deleted;
    }

    // ============================================================
    //  清理 App Paths
    // ============================================================
    private static int CleanAppPaths(List<VendorDef> vendors, Action<string>? log)
    {
        var deleted = 0;
        string[] appPathsRoots =
        [
            @"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths",
            @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\App Paths",
        ];

        foreach (var appPathRoot in appPathsRoots)
        {
            try
            {
                using var key = Registry.LocalMachine.OpenSubKey(appPathRoot, true);
                if (key == null) continue;

                foreach (var subName in key.GetSubKeyNames())
                {
                    var isMatch = vendors.Any(v =>
                        v.KillProcesses.Any(k =>
                            subName.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0));

                    if (isMatch)
                    {
                        try
                        {
                            key.DeleteSubKeyTree(subName, false);
                            log?.Invoke($"   ✔ 清理 App Paths: {subName}");
                            deleted++;
                        }
                        catch { }
                    }
                }
            }
            catch { }
        }
        return deleted;
    }

    // ============================================================
    //  清理 UserAssist
    // ============================================================
    private static int CleanUserAssist(string[] keywords, Action<string>? log)
    {
        var deleted = 0;
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(
                @"SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\UserAssist", true);
            if (key == null) return 0;

            foreach (var guidSub in key.GetSubKeyNames())
            {
                try
                {
                    using var sub = key.OpenSubKey(guidSub, true);
                    if (sub == null) continue;

                    using var countSub = sub.OpenSubKey("Count", true);
                    if (countSub == null) continue;

                    foreach (var valueName in countSub.GetValueNames())
                    {
                        var isMatch = keywords.Any(k =>
                            valueName.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0);

                        if (isMatch)
                        {
                            try
                            {
                                countSub.DeleteValue(valueName, false);
                                deleted++;
                            }
                            catch { }
                        }
                    }
                }
                catch { }
            }
        }
        catch { }
        if (deleted > 0) log?.Invoke($"   ✔ 清理 UserAssist: {deleted} 条");
        return deleted;
    }

    // ============================================================
    //  清理 Recent Docs
    // ============================================================
    private static int CleanRecentDocs(Action<string>? log)
    {
        var deleted = 0;
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(
                @"SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\RecentDocs", true);
            if (key == null) return 0;

            var cadExtensions = new[]
            {
                ".dwg", ".dxf", ".dgn", ".rvt", ".rfa", ".ipt", ".iam",
                ".sldprt", ".sldasm", ".slddrw", ".catpart", ".catproduct",
                ".prt", ".asm", ".step", ".stp", ".iges", ".igs", ".stl",
                ".3ds", ".obj", ".skp", ".3dm", ".FCStd", ".pln", ".pla",
                ".vwx", ".brd", ".dsn",
            };

            foreach (var ext in key.GetSubKeyNames())
            {
                if (!cadExtensions.Contains(ext, StringComparer.OrdinalIgnoreCase))
                    continue;

                try
                {
                    using var extKey = key.OpenSubKey(ext, true);
                    if (extKey == null) continue;

                    foreach (var valueName in extKey.GetValueNames())
                    {
                        try
                        {
                            extKey.DeleteValue(valueName, false);
                            deleted++;
                        }
                        catch { }
                    }
                }
                catch { }
            }
        }
        catch { }
        if (deleted > 0) log?.Invoke($"   ✔ 清理 Recent Docs: {deleted} 条");
        return deleted;
    }

    // ============================================================
    //  清理 AutoPlay handlers
    // ============================================================
    private static int CleanAutoPlayHandlers(string[] keywords, Action<string>? log)
    {
        var deleted = 0;
        try
        {
            using var key = Registry.LocalMachine.OpenSubKey(
                @"SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\AutoplayHandlers\EventHandlers", true);
            if (key == null) return 0;

            foreach (var subName in key.GetSubKeyNames())
            {
                using var sub = key.OpenSubKey(subName, true);
                if (sub == null) continue;

                foreach (var valueName in sub.GetValueNames())
                {
                    var value = sub.GetValue(valueName) as string ?? "";
                    var isMatch = keywords.Any(k =>
                        value.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0);

                    if (isMatch)
                    {
                        try
                        {
                            sub.DeleteValue(valueName, false);
                            deleted++;
                        }
                        catch { }
                    }
                }
            }
        }
        catch { }
        if (deleted > 0) log?.Invoke($"   ✔ 清理 AutoPlay: {deleted} 条");
        return deleted;
    }

    // ============================================================
    //  清理启动项
    // ============================================================
    private static int CleanStartupEntries(string[] keywords, Action<string>? log)
    {
        var deleted = 0;
        string[] startupPaths =
        [
            @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run",
            @"SOFTWARE\Microsoft\Windows\CurrentVersion\RunOnce",
            @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Run",
            @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\RunOnce",
        ];

        foreach (var path in startupPaths)
        {
            foreach (var root in new[] { Registry.LocalMachine, Registry.CurrentUser })
            {
                try
                {
                    using var key = root.OpenSubKey(path, true);
                    if (key == null) continue;

                    foreach (var valueName in key.GetValueNames())
                    {
                        var value = key.GetValue(valueName) as string ?? "";
                        var isMatch = keywords.Any(k =>
                            value.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0 ||
                            valueName.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0);

                        if (isMatch)
                        {
                            try
                            {
                                key.DeleteValue(valueName, false);
                                log?.Invoke($"   ✔ 清理启动项: {valueName}");
                                deleted++;
                            }
                            catch { }
                        }
                    }
                }
                catch { }
            }
        }
        return deleted;
    }

    // ============================================================
    //  清理 Windows Error Reporting
    // ============================================================
    private static int CleanWER(string[] keywords, Action<string>? log)
    {
        var deleted = 0;
        try
        {
            using var key = Registry.LocalMachine.OpenSubKey(
                @"SOFTWARE\Microsoft\Windows\Windows Error Reporting\Debug", true);
            if (key == null) return 0;

            foreach (var valueName in key.GetValueNames())
            {
                var isMatch = keywords.Any(k =>
                    valueName.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0);

                if (isMatch)
                {
                    try
                    {
                        key.DeleteValue(valueName, false);
                        deleted++;
                    }
                    catch { }
                }
            }
        }
        catch { }
        if (deleted > 0) log?.Invoke($"   ✔ 清理 WER: {deleted} 条");
        return deleted;
    }

    // ============================================================
    //  清理 Autodesk 专用注册表
    // ============================================================
    private static int CleanAutodeskRegistry(Action<string>? log)
    {
        var deleted = 0;
        string[] autodeskPaths =
        [
            @"SOFTWARE\Autodesk\AutoCAD",
            @"SOFTWARE\Autodesk\CLM",
            @"SOFTWARE\Autodesk\Licenses",
            @"SOFTWARE\Autodesk\Identity",
            @"SOFTWARE\Autodesk\ODIS",
            @"SOFTWARE\Autodesk\Desktop App",
            @"SOFTWARE\Autodesk\Genuine Service",
            @"SOFTWARE\Autodesk\AdODIS",
            @"SOFTWARE\Autodesk\AdskLicensing",
            @"SOFTWARE\Autodesk\AdskIdentity",
            @"SOFTWARE\Autodesk\AdskAccess",
            @"SOFTWARE\WOW6432Node\Autodesk\AutoCAD",
            @"SOFTWARE\WOW6432Node\Autodesk\CLM",
            @"SOFTWARE\WOW6432Node\Autodesk\Licenses",
            @"SOFTWARE\WOW6432Node\Autodesk\Identity",
            @"SOFTWARE\WOW6432Node\Autodesk\ODIS",
            @"SOFTWARE\WOW6432Node\Autodesk\Desktop App",
            @"SOFTWARE\WOW6432Node\Autodesk\Genuine Service",
            @"SOFTWARE\WOW6432Node\Autodesk\AdODIS",
            @"SOFTWARE\WOW6432Node\Autodesk\AdskLicensing",
            @"SOFTWARE\WOW6432Node\Autodesk\AdskIdentity",
            @"SOFTWARE\WOW6432Node\Autodesk\AdskAccess",
        ];

        foreach (var path in autodeskPaths)
        {
            foreach (var root in new[] { Registry.LocalMachine, Registry.CurrentUser })
            {
                try
                {
                    using var key = root.OpenSubKey(path, true);
                    if (key != null)
                    {
                        root.DeleteSubKeyTree(path, false);
                        var rootName = root == Registry.LocalMachine ? "HKLM" : "HKCU";
                        log?.Invoke($"   ✔ 清理 Autodesk 注册表: {rootName}\\{path}");
                        deleted++;
                    }
                }
                catch { }
            }
        }

        // 清理 FlexNet Licensing（Autodesk 使用的）
        try
        {
            using var flexKey = Registry.LocalMachine.OpenSubKey(
                @"SOFTWARE\FLEXlm License Manager", true);
            if (flexKey != null)
            {
                foreach (var subName in flexKey.GetSubKeyNames())
                {
                    if (subName.IndexOf("Autodesk", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        subName.IndexOf("adskflex", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        try
                        {
                            flexKey.DeleteSubKeyTree(subName, false);
                            log?.Invoke($"   ✔ 清理 FlexNet: {subName}");
                            deleted++;
                        }
                        catch { }
                    }
                }
            }
        }
        catch { }

        // 清理 Autodesk 注册表中的卸载信息
        string[] uninstallPaths =
        [
            @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall",
            @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall",
        ];
        foreach (var path in uninstallPaths)
        {
            foreach (var root in new[] { Registry.LocalMachine, Registry.CurrentUser })
            {
                try
                {
                    using var key = root.OpenSubKey(path, true);
                    if (key == null) continue;

                    foreach (var subName in key.GetSubKeyNames())
                    {
                        try
                        {
                            using var sub = key.OpenSubKey(subName);
                            var dn = sub?.GetValue("DisplayName") as string ?? "";
                            var pub = sub?.GetValue("Publisher") as string ?? "";

                            if (dn.IndexOf("Autodesk", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                pub.IndexOf("Autodesk", StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                // 只清理空的或无效的卸载项
                                var uninstallStr = sub?.GetValue("UninstallString") as string;
                                if (string.IsNullOrEmpty(uninstallStr) ||
                                    !File.Exists(Environment.ExpandEnvironmentVariables(
                                        uninstallStr.Replace("\"", "").Split(' ')[0])))
                                {
                                    key.DeleteSubKeyTree(subName, false);
                                    log?.Invoke($"   ✔ 清理残留卸载项: {dn}");
                                    deleted++;
                                }
                            }
                        }
                        catch { }
                    }
                }
                catch { }
            }
        }

        return deleted;
    }

    // ============================================================
    //  辅助方法
    // ============================================================

    private static int CleanRegistryTree(RegistryKey root, string path, VendorDef vendor, Action<string>? log)
    {
        var deleted = 0;
        try
        {
            using var key = root.OpenSubKey(path, true);
            if (key == null) return 0;

            foreach (var subName in key.GetSubKeyNames())
            {
                try
                {
                    using var sub = key.OpenSubKey(subName);
                    if (sub == null) continue;

                    var dn = sub.GetValue("ProductName") as string ??
                             sub.GetValue("ProductNameLocalized") as string ??
                             sub.GetValue("") as string ?? "";

                    var isMatch = vendor.ScanKeywords.Any(k =>
                        dn.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0) ||
                        vendor.ScanKeywords.Any(k =>
                        subName.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0);

                    if (isMatch)
                    {
                        var versionPattern = @"^\d+\.\d+";
                        if (Regex.IsMatch(subName, versionPattern) || path.Contains("Installer"))
                        {
                            var rootName = root == Registry.LocalMachine ? "HKLM" : "HKCU";
                            deleted += DeleteRegistryKey(rootName, path + @"\" + subName, log);
                        }
                    }
                }
                catch { }
            }
        }
        catch { }
        return deleted;
    }

    private static int CleanInstallerProducts(string displayName, string[] keywords, Action<string>? log)
    {
        var deleted = 0;
        string[] installerPaths =
        [
            @"SOFTWARE\Classes\Installer\Products",
            @"SOFTWARE\Classes\Installer\Features",
            @"SOFTWARE\Classes\Installer\UpgradeCodes",
        ];

        foreach (var installerPath in installerPaths)
        {
            try
            {
                using var key = Registry.LocalMachine.OpenSubKey(installerPath, true);
                if (key == null) continue;

                foreach (var subName in key.GetSubKeyNames())
                {
                    try
                    {
                        using var sub = key.OpenSubKey(subName);
                        var productName = sub?.GetValue("ProductName") as string ?? "";

                        var isMatch = keywords.Any(k =>
                            productName.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0) ||
                            productName.IndexOf(displayName, StringComparison.OrdinalIgnoreCase) >= 0;

                        if (isMatch)
                        {
                            key.DeleteSubKeyTree(subName, false);
                            log?.Invoke($"   ✔ 清理 Installer: {productName}");
                            deleted++;
                        }
                    }
                    catch { }
                }
            }
            catch { }
        }
        return deleted;
    }

    public static int DeleteRegistryKey(string rootName, string keyPath, Action<string>? log = null)
    {
        try
        {
            var root = rootName == "HKLM" ? Registry.LocalMachine : Registry.CurrentUser;
            root.DeleteSubKeyTree(keyPath, false);
            log?.Invoke($"   ✔ 删除注册表: {rootName}\\" + keyPath);
            return 1;
        }
        catch (Exception ex)
        {
            log?.Invoke($"   ⚠ 无法删除注册表 {rootName}\\{keyPath}: {ex.Message}");
            return 0;
        }
    }
}
