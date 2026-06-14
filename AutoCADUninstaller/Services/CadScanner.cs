using System.Text.RegularExpressions;
using AutoCADUninstaller.Models;
using AutoCADUninstaller.Vendors;
using Microsoft.Win32;

namespace AutoCADUninstaller.Services;

/// <summary>
/// CAD 产品扫描引擎 — 支持版本检测
/// </summary>
public static class CadScanner
{
    private static readonly List<VendorDef> Vendors = VendorRegistry.GetAll();

    /// <summary>
    /// 扫描系统中所有已安装的 CAD 产品
    /// </summary>
    public static List<CadProduct> ScanAll(Action<string>? log = null)
    {
        var products = new List<CadProduct>();

        ScanRegistry(products, Registry.LocalMachine,
            @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall", log);
        ScanRegistry(products, Registry.LocalMachine,
            @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall", log);
        ScanRegistry(products, Registry.CurrentUser,
            @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall", log);

        products.Sort((a, b) =>
        {
            var vendorCmp = string.Compare(a.VendorName, b.VendorName, StringComparison.Ordinal);
            return vendorCmp != 0
                ? vendorCmp
                : string.Compare(a.DisplayName, b.DisplayName, StringComparison.Ordinal);
        });

        return products;
    }

    private static void ScanRegistry(List<CadProduct> products, RegistryKey root, string subKeyPath, Action<string>? log)
    {
        try
        {
            using var key = root.OpenSubKey(subKeyPath);
            if (key == null) return;

            foreach (var subKeyName in key.GetSubKeyNames())
            {
                try
                {
                    using var subKey = key.OpenSubKey(subKeyName);
                    if (subKey == null) continue;

                    var displayName = subKey.GetValue("DisplayName") as string;
                    var publisher = subKey.GetValue("Publisher") as string;
                    if (string.IsNullOrEmpty(displayName)) continue;

                    var vendor = MatchVendor(displayName, publisher);
                    if (vendor == null) continue;

                    var version = subKey.GetValue("DisplayVersion") as string ?? "";
                    var estimatedSize = 0L;
                    var sizeStr = subKey.GetValue("EstimatedSize") as string;
                    if (sizeStr != null && long.TryParse(sizeStr, out var sz))
                        estimatedSize = sz * 1024; // KB to bytes

                    var product = new CadProduct
                    {
                        DisplayName = displayName,
                        UninstallString = subKey.GetValue("UninstallString") as string ?? "",
                        InstallLocation = subKey.GetValue("InstallLocation") as string ?? "",
                        DisplayVersion = version,
                        Publisher = publisher ?? "",
                        RegistryKeyPath = subKeyPath + @"\" + subKeyName,
                        RegistryRoot = root == Registry.LocalMachine ? "HKLM" : "HKCU",
                        ProductCode = subKeyName,
                        VendorName = vendor.Name,
                        VendorIcon = vendor.Icon,
                        DetectedVersion = DetectVersion(displayName, version),
                        EstimatedSize = estimatedSize,
                    };

                    // 去重
                    if (products.Any(p =>
                        p.DisplayName == product.DisplayName &&
                        p.UninstallString == product.UninstallString))
                        continue;

                    products.Add(product);
                    log?.Invoke($"   发现: {vendor.Icon} {displayName} ({vendor.Name})");
                }
                catch { }
            }
        }
        catch { }
    }

    /// <summary>
    /// 从 DisplayName 或 DisplayVersion 中提取版本号
    /// </summary>
    private static string DetectVersion(string displayName, string displayVersion)
    {
        // 尝试从 DisplayName 中提取年份版本（如 "AutoCAD 2024"）
        var yearMatch = Regex.Match(displayName, @"\b(20\d{2})\b");
        if (yearMatch.Success) return yearMatch.Groups[1].Value;

        // 尝试从 DisplayName 中提取主版本号（如 "NX 2406"）
        var verMatch = Regex.Match(displayName, @"\b(\d{3,4})\b");
        if (verMatch.Success) return verMatch.Groups[1].Value;

        // 尝试从 DisplayVersion 中提取主版本
        if (!string.IsNullOrEmpty(displayVersion))
        {
            var majorMatch = Regex.Match(displayVersion, @"^(\d+)");
            if (majorMatch.Success) return majorMatch.Groups[1].Value;
        }

        return "";
    }

    /// <summary>
    /// 匹配产品所属厂商 — 严格匹配
    /// </summary>
    private static VendorDef? MatchVendor(string displayName, string? publisher)
    {
        var dnLower = displayName.ToLowerInvariant();
        var pubLower = (publisher ?? "").ToLowerInvariant();

        foreach (var vendor in Vendors)
        {
            foreach (var keyword in vendor.ScanKeywords)
            {
                var kw = keyword.ToLowerInvariant();
                bool isShortAsciiAlnum = kw.Length <= 3 && kw.All(c => c < 128 && char.IsLetterOrDigit(c));

                if (isShortAsciiAlnum)
                {
                    if (ContainsWholeWord(dnLower, kw))
                        return vendor;
                }
                else
                {
                    if (dnLower.Contains(kw))
                        return vendor;
                }
            }

            if (!string.IsNullOrEmpty(pubLower) &&
                pubLower.Contains(vendor.Name.ToLowerInvariant()))
            {
                return vendor;
            }
        }

        return null;
    }

    private static bool ContainsWholeWord(string text, string word)
    {
        int idx = 0;
        while ((idx = text.IndexOf(word, idx, StringComparison.Ordinal)) >= 0)
        {
            bool beforeOk = idx == 0 || !char.IsLetterOrDigit(text[idx - 1]);
            int end = idx + word.Length;
            bool afterOk = end >= text.Length || !char.IsLetterOrDigit(text[end]);
            if (beforeOk && afterOk) return true;
            idx++;
        }
        return false;
    }

    public static VendorDef? GetVendorDef(string vendorName)
    {
        return Vendors.FirstOrDefault(v =>
            v.Name.Equals(vendorName, StringComparison.OrdinalIgnoreCase));
    }

    public static string ExtractProductName(string displayName)
    {
        var name = Regex.Replace(displayName, @"^Autodesk\s+", "", RegexOptions.IgnoreCase);
        name = Regex.Replace(name, @"^Dassault\s+Syst[èe]mes\s+", "", RegexOptions.IgnoreCase);
        name = Regex.Replace(name, @"^Siemens\s+", "", RegexOptions.IgnoreCase);
        name = Regex.Replace(name, @"^PTC\s+", "", RegexOptions.IgnoreCase);
        name = Regex.Replace(name, @"^Bentley\s+", "", RegexOptions.IgnoreCase);
        name = Regex.Replace(name, @"^Nemetschek\s+", "", RegexOptions.IgnoreCase);
        name = Regex.Replace(name, @"^Graphisoft\s+", "", RegexOptions.IgnoreCase);
        name = Regex.Replace(name, @"^Trimble\s+", "", RegexOptions.IgnoreCase);
        name = Regex.Replace(name, @"^Cadence\s+", "", RegexOptions.IgnoreCase);
        return name.Trim();
    }
}
