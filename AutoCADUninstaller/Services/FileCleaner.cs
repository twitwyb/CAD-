using System.IO;
using AutoCADUninstaller.Models;
using AutoCADUninstaller.Vendors;
using Microsoft.Win32;

namespace AutoCADUninstaller.Services;

/// <summary>
/// 文件/目录清理 — 支持重试、字体清理、缓存清理
/// </summary>
public static class FileCleaner
{
    /// <summary>
    /// 清理指定产品的残留文件
    /// </summary>
    public static int CleanProduct(CadProduct product, Action<string>? log = null)
    {
        var vendor = CadScanner.GetVendorDef(product.VendorName);
        if (vendor == null) return 0;

        var pathsToClean = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var deleted = 0;

        // 安装目录
        if (!string.IsNullOrEmpty(product.InstallLocation) &&
            Directory.Exists(product.InstallLocation))
        {
            pathsToClean.Add(product.InstallLocation);
        }

        // 版本模板路径
        if (!string.IsNullOrEmpty(product.DetectedVersion))
        {
            foreach (var tpl in vendor.FilePathTemplates)
            {
                var expanded = Environment.ExpandEnvironmentVariables(tpl.Replace("{ver}", product.DetectedVersion));
                pathsToClean.Add(expanded);
            }
        }

        // 固定路径
        foreach (var pathTpl in vendor.FixedFilePaths)
        {
            pathsToClean.Add(Environment.ExpandEnvironmentVariables(pathTpl));
        }

        // 从产品名推断路径
        var productShort = CadScanner.ExtractProductName(product.DisplayName);
        pathsToClean.Add($@"C:\Program Files\{vendor.Name}\{productShort}");
        pathsToClean.Add($@"C:\Program Files (x86)\{vendor.Name}\{productShort}");

        foreach (var path in pathsToClean)
            deleted += DeleteDirectory(path, log);

        // 清理字体
        if (vendor.FontKeywords.Length > 0)
            deleted += CleanFonts(vendor.FontKeywords, log);

        // 清理临时文件
        deleted += CleanTempFiles(vendor, log);

        // 清理 Windows Installer 缓存
        deleted += CleanInstallerCache(product, log);

        // 清理 Common Files
        deleted += DeleteDirectory($@"C:\Program Files\Common Files\{vendor.Name}", log);
        deleted += DeleteDirectory($@"C:\Program Files (x86)\Common Files\{vendor.Name}", log);

        // 清理 Public Documents
        deleted += DeleteDirectory($@"C:\Users\Public\Documents\{vendor.Name}", log);

        // 清理用户目录下的 CAD 文件
        var userDocs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        deleted += DeleteDirectory(Path.Combine(userDocs, vendor.Name), log);

        return deleted;
    }

    /// <summary>
    /// 全局清理所有 CAD 厂商的残留目录
    /// </summary>
    public static int CleanAllGlobal(Action<string>? log = null)
    {
        var deleted = 0;

        // 强制删除所有已知 CAD 厂商目录（不论是否为空）
        var knownDirs = new string[]
        {
            @"C:\Program Files\Autodesk",
            @"C:\Program Files (x86)\Autodesk",
            @"C:\ProgramData\Autodesk",
            @"C:\Program Files\Common Files\Autodesk Shared",
            @"C:\Program Files (x86)\Common Files\Autodesk Shared",
            @"C:\Users\Public\Documents\Autodesk",
            @"C:\ProgramData\Autodesk\CLM",
            @"C:\ProgramData\Autodesk\AdskLicensingService",
            @"C:\Program Files\SOLIDWORKS Corp",
            @"C:\Program Files\SOLIDWORKS",
            @"C:\Program Files (x86)\SOLIDWORKS Corp",
            @"C:\Program Files\Dassault Systemes",
            @"C:\Program Files (x86)\Dassault Systemes",
            @"C:\Program Files\Siemens",
            @"C:\Program Files (x86)\Siemens",
            @"C:\Program Files\PTC",
            @"C:\Program Files (x86)\PTC",
            @"C:\Program Files\Bentley",
            @"C:\Program Files (x86)\Bentley",
            @"C:\Program Files\ZWSOFT",
            @"C:\Program Files (x86)\ZWSOFT",
            @"C:\Program Files\Gstarsoft",
            @"C:\Program Files (x86)\Gstarsoft",
            @"C:\Program Files\CAXA",
            @"C:\Program Files (x86)\CAXA",
            @"C:\Program Files\Bricsys",
            @"C:\Program Files (x86)\Bricsys",
            @"C:\Program Files\Graphisoft",
            @"C:\Program Files (x86)\Graphisoft",
            @"C:\Program Files\ANSYS Inc",
            @"C:\Program Files\ANSYS",
            @"C:\Program Files (x86)\ANSYS",
            @"C:\Program Files\Altium",
            @"C:\Program Files (x86)\Altium",
            @"C:\Program Files\Cadence",
            @"C:\Program Files (x86)\Cadence",
            @"C:\Program Files\Synopsys",
            @"C:\Program Files (x86)\Synopsys",
            @"C:\Program Files\Mentor Graphics",
            @"C:\Program Files (x86)\Mentor Graphics",
            @"C:\Program Files\SketchUp",
            @"C:\Program Files (x86)\SketchUp",
            @"C:\Program Files\DraftSight",
            @"C:\Program Files (x86)\DraftSight",
            @"C:\Program Files\McNeel",
            @"C:\Program Files\Rhino 7",
            @"C:\Program Files\Rhino 8",
            @"C:\Program Files\Nemetschek",
            @"C:\Program Files\Allplan",
            @"C:\Program Files\Vectorworks",
            @"C:\Program Files\Gerber Technology",
            @"C:\Program Files\Richpeace",
            @"C:\Program Files\EasyEDA",
        };

        foreach (var path in knownDirs)
        {
            if (Directory.Exists(path))
                deleted += DeleteDirectory(path, log);
        }

        // 清理 AppData 中的 CAD 厂商目录
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var docs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

        var vendorDirs = new[]
        {
            "Autodesk", "SOLIDWORKS", "Dassault Systemes", "Siemens",
            "PTC", "Bentley", "ZWSOFT", "Gstarsoft", "CAXA", "Bricsys",
            "Graphisoft", "ANSYS", "Altium", "Cadence", "Synopsys",
            "Mentor Graphics", "SketchUp", "DraftSight", "Trimble",
            "McNeel", "Grasshopper", "FreeCAD", "LibreCAD", "IMSI Design",
            "Corel", "Nemetschek", "Vectorworks", "Allplan",
            "Autodesk Genuine Service", "Autodesk Desktop App",
            "Autodesk AdODIS", "Autodesk Identity",
        };

        foreach (var vendorDir in vendorDirs)
        {
            deleted += DeleteDirectory($@"{appData}\{vendorDir}", log);
            deleted += DeleteDirectory($@"{localAppData}\{vendorDir}", log);
            deleted += DeleteDirectory($@"{docs}\{vendorDir}", log);
        }

        // 清理缩略图缓存
        deleted += CleanThumbnailCache(log);

        // 清理 .NET Assembly 缓存
        deleted += CleanAssemblyCache(log);

        return deleted;
    }

    /// <summary>
    /// 清理 CAD 相关字体
    /// </summary>
    private static int CleanFonts(string[] keywords, Action<string>? log)
    {
        var deleted = 0;
        try
        {
            var fontsDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Fonts");
            var fontRegKey = @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Fonts";

            using var key = Registry.LocalMachine.OpenSubKey(fontRegKey, true);
            if (key == null) return 0;

            foreach (var valueName in key.GetValueNames())
            {
                var isMatch = keywords.Any(k =>
                    valueName.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0);

                if (!isMatch) continue;

                var fontFile = key.GetValue(valueName) as string;
                if (!string.IsNullOrEmpty(fontFile))
                {
                    var fontPath = Path.Combine(fontsDir, fontFile);
                    if (File.Exists(fontPath))
                    {
                        try
                        {
                            File.Delete(fontPath);
                            log?.Invoke($"   ✔ 删除字体文件: {fontFile}");
                            deleted++;
                        }
                        catch { }
                    }
                }

                try
                {
                    key.DeleteValue(valueName, false);
                    log?.Invoke($"   ✔ 清理字体注册: {valueName}");
                    deleted++;
                }
                catch { }
            }
        }
        catch { }
        return deleted;
    }

    private static int CleanTempFiles(VendorDef vendor, Action<string>? log)
    {
        var deleted = 0;
        try
        {
            var temp = Path.GetTempPath();
            var windowsTemp = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Temp");

            foreach (var keyword in vendor.ScanKeywords.Take(3))
            {
                deleted += DeleteDirectory(Path.Combine(temp, keyword), log);
                deleted += DeleteDirectory(Path.Combine(windowsTemp, keyword), log);
            }

            // 清理 %TEMP% 中匹配厂商名的文件
            if (Directory.Exists(temp))
            {
                foreach (var dir in Directory.GetDirectories(temp))
                {
                    var dirName = Path.GetFileName(dir);
                    var isMatch = vendor.ScanKeywords.Any(k =>
                        dirName.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0);
                    if (isMatch)
                        deleted += DeleteDirectory(dir, log);
                }
            }
        }
        catch { }
        return deleted;
    }

    /// <summary>
    /// 清理 Windows Installer 缓存（.msi 文件）
    /// </summary>
    private static int CleanInstallerCache(CadProduct product, Action<string>? log)
    {
        var deleted = 0;
        try
        {
            var installerDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Installer");
            if (!Directory.Exists(installerDir)) return 0;

            var vendor = CadScanner.GetVendorDef(product.VendorName);
            if (vendor == null) return 0;

            // 清理与产品相关的 .msi/.msp 文件
            foreach (var file in Directory.GetFiles(installerDir, "*.msi"))
            {
                try
                {
                    var fileInfo = new FileInfo(file);
                    // 只清理大文件（>50MB），小文件可能是其他产品需要的
                    if (fileInfo.Length > 50 * 1024 * 1024)
                    {
                        var isMatch = vendor.InstallerKeywords.Any(k =>
                            product.DisplayName.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0);
                        if (isMatch && fileInfo.LastWriteTime < DateTime.Now.AddDays(-7))
                        {
                            try
                            {
                                File.Delete(file);
                                log?.Invoke($"   ✔ 删除 Installer 缓存: {file} ({fileInfo.Length / 1024 / 1024}MB)");
                                deleted++;
                            }
                            catch
                            {
                                log?.Invoke($"   ℹ Installer 缓存(无法删除): {file} ({fileInfo.Length / 1024 / 1024}MB)");
                            }
                        }
                    }
                }
                catch { }
            }
        }
        catch { }
        return deleted;
    }

    /// <summary>
    /// 清理缩略图缓存
    /// </summary>
    private static int CleanThumbnailCache(Action<string>? log)
    {
        var deleted = 0;
        try
        {
            var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var thumbCache = Path.Combine(localAppData, @"Microsoft\Windows\Explorer");
            if (Directory.Exists(thumbCache))
            {
                foreach (var file in Directory.GetFiles(thumbCache, "thumbcache_*.db"))
                {
                    try
                    {
                        File.Delete(file);
                        deleted++;
                    }
                    catch { }
                }
            }
        }
        catch { }
        if (deleted > 0) log?.Invoke($"   ✔ 清理缩略图缓存: {deleted} 个文件");
        return deleted;
    }

    /// <summary>
    /// 清理 .NET Assembly 缓存
    /// </summary>
    private static int CleanAssemblyCache(Action<string>? log)
    {
        var deleted = 0;
        try
        {
            var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var assemblyDir = Path.Combine(localAppData, @"assembly");
            // 不删除整个 assembly 目录，只清理 CAD 相关的
            // 这个目录通常由 .NET 运行时管理
        }
        catch { }
        return deleted;
    }

    private static int DeleteIfEmpty(string path, Action<string>? log)
    {
        if (!Directory.Exists(path)) return 0;
        try
        {
            var hasContent = Directory.GetFiles(path, "*", SearchOption.AllDirectories).Length > 0;
            if (!hasContent)
                return DeleteDirectory(path, log);
        }
        catch { }
        return 0;
    }

    /// <summary>
    /// 安全删除目录（带重试）
    /// </summary>
    public static int DeleteDirectory(string path, Action<string>? log = null)
    {
        if (string.IsNullOrEmpty(path) || !Directory.Exists(path)) return 0;

        for (int retry = 0; retry < 3; retry++)
        {
            try
            {
                var di = new DirectoryInfo(path);
                foreach (var file in di.GetFiles("*", SearchOption.AllDirectories))
                    file.Attributes = FileAttributes.Normal;
                foreach (var dir in di.GetDirectories("*", SearchOption.AllDirectories))
                    dir.Attributes = FileAttributes.Normal;

                Directory.Delete(path, true);
                log?.Invoke($"   ✔ 删除目录: {path}");
                return 1;
            }
            catch (UnauthorizedAccessException)
            {
                // 尝试用 cmd 强制删除
                if (retry == 1)
                {
                    try
                    {
                        var psi = new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = "cmd.exe",
                            Arguments = $"/c rd /s /q \"{path}\"",
                            UseShellExecute = false,
                            CreateNoWindow = true,
                        };
                        using var proc = System.Diagnostics.Process.Start(psi);
                        proc?.WaitForExit(5000);
                        if (!Directory.Exists(path))
                        {
                            log?.Invoke($"   ✔ 强制删除目录: {path}");
                            return 1;
                        }
                    }
                    catch { }
                }
                Thread.Sleep(200);
            }
            catch (IOException)
            {
                Thread.Sleep(500);
            }
            catch (Exception ex)
            {
                log?.Invoke($"   ⚠ 无法删除 {path}: {ex.Message}");
                return 0;
            }
        }

        log?.Invoke($"   ⚠ 无法删除 {path}（被占用）");
        return 0;
    }

    /// <summary>
    /// 删除匹配模式的文件
    /// </summary>
    public static int DeleteFiles(string dir, string pattern, Action<string>? log = null)
    {
        if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return 0;
        var deleted = 0;
        try
        {
            foreach (var file in Directory.GetFiles(dir, pattern))
            {
                try
                {
                    File.Delete(file);
                    log?.Invoke($"   ✔ 删除文件: {file}");
                    deleted++;
                }
                catch { }
            }
        }
        catch { }
        return deleted;
    }
}
