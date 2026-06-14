using System.Text.RegularExpressions;

namespace AutoCADUninstaller.Models;

/// <summary>
/// 已安装的 CAD 产品
/// </summary>
public class CadProduct
{
    public string DisplayName { get; set; } = "";
    public string Publisher { get; set; } = "";
    public string DisplayVersion { get; set; } = "";
    public string InstallLocation { get; set; } = "";
    public string UninstallString { get; set; } = "";
    public string ProductCode { get; set; } = "";
    public string RegistryKeyPath { get; set; } = "";
    public string RegistryRoot { get; set; } = "";
    public string VendorName { get; set; } = "";
    public string VendorIcon { get; set; } = "📦";

    /// <summary>从 DisplayName/DisplayVersion 中提取的版本号（如 "2024"、"2025"）</summary>
    public string DetectedVersion { get; set; } = "";

    /// <summary>估算安装大小（字节）</summary>
    public long EstimatedSize { get; set; }
}

/// <summary>
/// CAD 厂商定义
/// </summary>
public class VendorDef
{
    public string Name { get; set; } = "";
    public string Icon { get; set; } = "📦";
    public string[] ScanKeywords { get; set; } = [];
    public string[] KillProcesses { get; set; } = [];
    public string[] KillPatterns { get; set; } = [];
    public string[] Services { get; set; } = [];
    public string[] ScheduledTasks { get; set; } = [];

    /// <summary>
    /// 文件路径模板 — {ver} 会被替换为检测到的版本号
    /// 例如: "%ProgramFiles%\\Autodesk\\AutoCAD {ver}"
    /// </summary>
    public string[] FilePathTemplates { get; set; } = [];

    /// <summary>固定的文件路径（不含版本号）</summary>
    public string[] FixedFilePaths { get; set; } = [];

    /// <summary>注册表路径模板</summary>
    public string[] RegistryPathTemplates { get; set; } = [];

    /// <summary>固定的注册表路径</summary>
    public string[] FixedRegistryPaths { get; set; } = [];

    public string[] InstallerKeywords { get; set; } = [];
    public string[] ComServerKeywords { get; set; } = [];
    public string[] EnvPathKeywords { get; set; } = [];

    /// <summary>需要清理的字体文件名关键词</summary>
    public string[] FontKeywords { get; set; } = [];

    /// <summary>需要清理的文件扩展名关联</summary>
    public string[] FileAssociations { get; set; } = [];

    public bool IsAutodesk { get; set; }
}

/// <summary>
/// 清理结果统计
/// </summary>
public class CleanupResult
{
    public int FilesDeleted { get; set; }
    public int DirsDeleted { get; set; }
    public int RegKeysDeleted { get; set; }
    public int ServicesRemoved { get; set; }
    public int TasksRemoved { get; set; }
    public int ProcessesKilled { get; set; }
    public int FontsRemoved { get; set; }
    public int Errors { get; set; }

    public override string ToString() =>
        $"文件:{FilesDeleted} 目录:{DirsDeleted} 注册表:{RegKeysDeleted} " +
        $"服务:{ServicesRemoved} 任务:{TasksRemoved} 字体:{FontsRemoved} 错误:{Errors}";
}
