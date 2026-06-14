using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using AutoCADUninstaller.Helpers;
using AutoCADUninstaller.Models;
using AutoCADUninstaller.Services;

namespace AutoCADUninstaller;

public partial class MainWindow : Window
{
    private readonly List<CadProduct> _products = new();
    private bool _isRunning;

    public MainWindow()
    {
        InitializeComponent();
        CheckAdmin();
    }

    private void CheckAdmin()
    {
        var identity = System.Security.Principal.WindowsIdentity.GetCurrent();
        var principal = new System.Security.Principal.WindowsPrincipal(identity);
        if (!principal.IsInRole(System.Security.Principal.WindowsBuiltInRole.Administrator))
        {
            Log("⚠ 未以管理员身份运行，部分操作可能失败");
            Log("  建议：右键程序 → 以管理员身份运行");
        }
        else
        {
            Log("✔ 已获取管理员权限");
        }
        Log("═══════════════════════════════════════════");
        Log("  CAD 万能卸载工具 Pro v3.0");
        Log("  支持 30+ CAD 厂商 · 完美卸载无残留");
        Log("═══════════════════════════════════════════");
    }

    // ============================================================
    //  扫描
    // ============================================================
    private void BtnScan_Click(object sender, RoutedEventArgs e)
    {
        if (_isRunning) return;
        _products.Clear();
        productListPanel.Children.Clear();
        txtPlaceholder.Visibility = Visibility.Collapsed;

        Log("\n🔍 开始扫描已安装的 CAD 产品...");
        SetStatus("正在扫描...");

        Task.Run(() =>
        {
            var products = CadScanner.ScanAll(msg => Dispatcher.Invoke(() => Log(msg)));

            Dispatcher.Invoke(() =>
            {
                _products.AddRange(products);
                PopulateProductList();
                btnUninstall.IsEnabled = _products.Count > 0;
                SetStatus($"扫描完成，发现 {_products.Count} 个 CAD 产品");
                Log($"\n✔ 扫描完成，共发现 {_products.Count} 个 CAD 产品");

                var vendorGroups = _products.GroupBy(p => p.VendorName).OrderByDescending(g => g.Count());
                foreach (var group in vendorGroups)
                {
                    var icon = group.First().VendorIcon;
                    Log($"   {icon} {group.Key}: {group.Count()} 个产品");
                }
            });
        });
    }

    // ============================================================
    //  产品列表 UI
    // ============================================================
    private void PopulateProductList()
    {
        productListPanel.Children.Clear();

        if (_products.Count == 0)
        {
            productListPanel.Children.Add(new TextBlock
            {
                Text = "未发现已安装的 CAD 产品",
                FontSize = 14,
                Foreground = (Brush)FindResource("TextSecondaryBrush"),
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 40, 0, 0)
            });
            txtProductCount.Text = "";
            return;
        }

        txtProductCount.Text = $"({_products.Count} 个产品)";

        var vendorGroups = _products.GroupBy(p => p.VendorName)
            .OrderBy(g => g.Key)
            .ToList();

        foreach (var group in vendorGroups)
        {
            var icon = group.First().VendorIcon;

            var header = new TextBlock
            {
                Text = $"{icon} {group.Key} ({group.Count()})",
                FontSize = 14,
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(Color.FromRgb(168, 216, 234)),
                Margin = new Thickness(0, 8, 0, 4)
            };
            productListPanel.Children.Add(header);

            foreach (var product in group)
            {
                var card = new Border
                {
                    Background = new SolidColorBrush(Color.FromRgb(15, 52, 96)),
                    CornerRadius = new CornerRadius(6),
                    Padding = new Thickness(12, 8, 12, 8),
                    Margin = new Thickness(16, 0, 0, 4)
                };

                var stack = new StackPanel();

                var cb = new CheckBox
                {
                    Content = product.DisplayName,
                    Style = (Style)FindResource("ProductCheckBox"),
                    Tag = product,
                    IsChecked = true
                };
                stack.Children.Add(cb);

                var info = new TextBlock
                {
                    FontSize = 11,
                    Foreground = (Brush)FindResource("TextSecondaryBrush"),
                    Margin = new Thickness(30, 2, 0, 0)
                };
                var parts = new List<string>();
                if (!string.IsNullOrEmpty(product.DisplayVersion))
                    parts.Add($"v{product.DisplayVersion}");
                if (!string.IsNullOrEmpty(product.DetectedVersion))
                    parts.Add($"版本 {product.DetectedVersion}");
                if (!string.IsNullOrEmpty(product.InstallLocation))
                    parts.Add(product.InstallLocation);
                info.Text = string.Join("  |  ", parts);
                if (!string.IsNullOrEmpty(info.Text))
                    stack.Children.Add(info);

                card.Child = stack;
                productListPanel.Children.Add(card);
            }
        }
    }

    // ============================================================
    //  全选 / 全不选
    // ============================================================
    private void BtnSelectAll_Click(object sender, RoutedEventArgs e)
    {
        foreach (var child in productListPanel.Children)
        {
            if (child is Border border && border.Child is StackPanel sp)
            {
                foreach (var item in sp.Children)
                {
                    if (item is CheckBox cb) cb.IsChecked = true;
                }
            }
        }
    }

    private void BtnDeselectAll_Click(object sender, RoutedEventArgs e)
    {
        foreach (var child in productListPanel.Children)
        {
            if (child is Border border && border.Child is StackPanel sp)
            {
                foreach (var item in sp.Children)
                {
                    if (item is CheckBox cb) cb.IsChecked = false;
                }
            }
        }
    }

    // ============================================================
    //  一键卸载并清理
    // ============================================================
    private async void BtnUninstall_Click(object sender, RoutedEventArgs e)
    {
        if (_isRunning) return;

        var selected = GetSelectedProducts();
        if (selected.Count == 0)
        {
            MessageBox.Show("请至少选择一个产品", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var result = MessageBox.Show(
            $"确定要卸载以下 {selected.Count} 个产品并清理所有残留吗？\n\n" +
            string.Join("\n", selected.Select(p => $"• {p.VendorIcon} {p.DisplayName}")) +
            "\n\n此操作不可撤销！建议先备份重要数据。",
            "确认卸载",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes) return;

        _isRunning = true;
        btnScan.IsEnabled = false;
        btnUninstall.IsEnabled = false;
        btnSelectAll.IsEnabled = false;
        btnDeselectAll.IsEnabled = false;
        progressBar.Visibility = Visibility.Visible;

        var totalSteps = selected.Count * 3 + 4;
        var currentStep = 0;
        var stats = new CleanupResult();

        await Task.Run(async () =>
        {
            // ─── 预处理 ───
            Dispatcher.Invoke(() => SetStatus("正在终止 CAD 进程..."));
            Log("\n🔪 终止所有 CAD 相关进程...");
            stats.ProcessesKilled += ProcessKiller.KillAll(msg => Dispatcher.Invoke(() => Log(msg)));

            Log("\n🔧 停止并删除 CAD 相关服务...");
            ServiceCleaner.CleanAll(msg => Dispatcher.Invoke(() => Log(msg)));

            Log("\n📅 清理 CAD 相关计划任务...");
            TaskCleaner.CleanAll(msg => Dispatcher.Invoke(() => Log(msg)));

            // ─── 逐个卸载产品 ───
            foreach (var product in selected)
            {
                var vendor = CadScanner.GetVendorDef(product.VendorName);
                if (vendor != null)
                    ProcessKiller.KillByVendor(vendor, null, msg => Dispatcher.Invoke(() => Log(msg)));

                Dispatcher.Invoke(() =>
                {
                    SetStatus($"正在卸载: {product.DisplayName}...");
                    progressBar.Value = (++currentStep * 100.0 / totalSteps);
                });
                Log($"\n{new string('═', 60)}");
                Log($"📦 开始卸载: {product.VendorIcon} {product.DisplayName}");
                Log($"   厂商: {product.VendorName}  版本: {product.DisplayVersion}");
                if (!string.IsNullOrEmpty(product.DetectedVersion))
                    Log($"   检测版本: {product.DetectedVersion}");
                Log($"   卸载命令: {product.UninstallString}");

                await UninstallProduct(product);

                Dispatcher.Invoke(() =>
                {
                    SetStatus($"正在清理文件: {product.DisplayName}...");
                    progressBar.Value = (++currentStep * 100.0 / totalSteps);
                });
                Log($"\n🧹 清理残留文件: {product.DisplayName}");
                stats.DirsDeleted += FileCleaner.CleanProduct(product, msg => Dispatcher.Invoke(() => Log(msg)));

                Dispatcher.Invoke(() =>
                {
                    SetStatus($"正在清理注册表: {product.DisplayName}...");
                    progressBar.Value = (++currentStep * 100.0 / totalSteps);
                });
                Log($"\n🔑 清理注册表: {product.DisplayName}");
                stats.RegKeysDeleted += RegistryCleaner.CleanProduct(product, msg => Dispatcher.Invoke(() => Log(msg)));
            }

            // ─── 全局深度清理 ───
            Dispatcher.Invoke(() => SetStatus("正在执行全局深度清理..."));
            Log("\n\n🌐 执行全局深度清理...");
            ProcessKiller.KillAll(msg => Dispatcher.Invoke(() => Log(msg)));

            Dispatcher.Invoke(() =>
            {
                SetStatus("正在清理全局文件残留...");
                progressBar.Value = (++currentStep * 100.0 / totalSteps);
            });
            Log("\n🧹 全局文件清理...");
            stats.DirsDeleted += FileCleaner.CleanAllGlobal(msg => Dispatcher.Invoke(() => Log(msg)));

            Log("\n🔧 二次清理：服务...");
            ServiceCleaner.CleanAll(msg => Dispatcher.Invoke(() => Log(msg)));
            Log("\n📅 二次清理：计划任务...");
            TaskCleaner.CleanAll(msg => Dispatcher.Invoke(() => Log(msg)));

            Dispatcher.Invoke(() =>
            {
                SetStatus("正在清理全局注册表...");
                progressBar.Value = (++currentStep * 100.0 / totalSteps);
            });
            Log("\n🔑 二次清理：注册表（深度扫描）...");
            stats.RegKeysDeleted += RegistryCleaner.CleanAllGlobal(msg => Dispatcher.Invoke(() => Log(msg)));

            Log("\n🌍 清理环境变量...");
            EnvironmentCleaner.CleanAll(msg => Dispatcher.Invoke(() => Log(msg)));

            Dispatcher.Invoke(() =>
            {
                SetStatus("正在清理完成...");
                progressBar.Value = (++currentStep * 100.0 / totalSteps);
            });
        });

        Dispatcher.Invoke(() =>
        {
            progressBar.Value = 100;
            _isRunning = false;
            btnScan.IsEnabled = true;
            btnUninstall.IsEnabled = true;
            btnSelectAll.IsEnabled = true;
            btnDeselectAll.IsEnabled = true;
            SetStatus("✔ 所有操作已完成！");
            Log($"\n\n═══════════════════════════════════════════");
            Log($"  ✔ 所有卸载和清理操作已完成！");
            Log($"  统计: {stats}");
            Log($"  建议重启计算机以使更改完全生效");
            Log($"═══════════════════════════════════════════");

            MessageBox.Show(
                $"所有操作已完成！\n\n统计: {stats}\n\n建议重启计算机以使更改完全生效。",
                "完成",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            _products.Clear();
            productListPanel.Children.Clear();
            txtProductCount.Text = "";
        });
    }

    // ============================================================
    //  卸载产品
    // ============================================================
    private async Task UninstallProduct(CadProduct product)
    {
        try
        {
            // === Autodesk 专用卸载工具（最可靠）===
            if (product.VendorName == "Autodesk")
            {
                var adskTool = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                    @"Autodesk\AdODIS\AdskUninstallTool.exe");
                if (File.Exists(adskTool))
                {
                    Log($"   使用 Autodesk 专用卸载工具: {adskTool}");
                    var adskExit = await ProcessHelper.RunAsync(adskTool, "--silent", 600000);
                    Log($"   Autodesk 卸载工具退出码: {adskExit}");
                    if (adskExit == 0)
                    {
                        Log($"   ✔ Autodesk 卸载工具执行成功");
                        return;
                    }
                    Log($"   ⚠ Autodesk 卸载工具返回: {adskExit}，尝试备用方式...");
                }

                // 尝试 ODIS 安装器
                var odisTool = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    @"Autodesk\ODIS\setup.exe");
                if (File.Exists(odisTool))
                {
                    Log($"   使用 ODIS 卸载: {odisTool}");
                    var odisExit = await ProcessHelper.RunAsync(odisTool, "--silent --uninstall", 600000);
                    Log($"   ODIS 卸载退出码: {odisExit}");
                    if (odisExit == 0)
                    {
                        Log($"   ✔ ODIS 卸载成功");
                        return;
                    }
                }
            }

            // === MSI 卸载 ===
            if (product.ProductCode.StartsWith("{") && product.ProductCode.EndsWith("}"))
            {
                Log($"   使用 MSI 卸载: {product.ProductCode}");
                var exitCode = await ProcessHelper.RunAsync("msiexec.exe",
                    $"/x {product.ProductCode} /qn /norestart", 300000);
                Log($"   MSI 退出码: {exitCode}");

                if (exitCode == 0 || exitCode == 3010)
                {
                    Log($"   ✔ MSI 卸载成功");
                    return;
                }
                // 1605 = 产品未安装, 1618 = 正在安装中
                if (exitCode == 1605)
                {
                    Log($"   ℹ MSI 报告产品未安装（可能已部分卸载），继续清理...");
                    return;
                }
                if (exitCode == 1618)
                {
                    Log($"   ⚠ 有其他安装正在进行，等待 30 秒后重试...");
                    Thread.Sleep(30000);
                    exitCode = await ProcessHelper.RunAsync("msiexec.exe",
                        $"/x {product.ProductCode} /qn /norestart", 300000);
                    Log($"   MSI 重试退出码: {exitCode}");
                    if (exitCode == 0 || exitCode == 3010 || exitCode == 1605) return;
                }
                Log($"   ⚠ MSI 卸载返回: {exitCode}，尝试备用方式...");
            }

            // === UninstallString ===
            if (!string.IsNullOrEmpty(product.UninstallString))
            {
                var uninstallCmd = product.UninstallString;
                string fileName, arguments;

                if (uninstallCmd.StartsWith("\""))
                {
                    var endQuote = uninstallCmd.IndexOf('"', 1);
                    if (endQuote > 0)
                    {
                        fileName = uninstallCmd[1..endQuote];
                        arguments = uninstallCmd[(endQuote + 1)..].Trim();
                    }
                    else { fileName = uninstallCmd; arguments = ""; }
                }
                else
                {
                    var parts = uninstallCmd.Split(' ', 2);
                    fileName = parts[0];
                    arguments = parts.Length > 1 ? parts[1] : "";
                }

                // 添加静默参数
                if (fileName.EndsWith("setup.exe", StringComparison.OrdinalIgnoreCase) ||
                    fileName.EndsWith("setup", StringComparison.OrdinalIgnoreCase))
                {
                    if (!arguments.Contains("/q") && !arguments.Contains("/s") &&
                        !arguments.Contains("--quiet") && !arguments.Contains("/silent"))
                        arguments += " /q /norestart";
                }
                if (fileName.EndsWith("msiexec.exe", StringComparison.OrdinalIgnoreCase))
                {
                    if (!arguments.Contains("/qn") && !arguments.Contains("/quiet"))
                        arguments += " /qn /norestart";
                }

                Log($"   执行: {fileName} {arguments}");
                var exitCode = await ProcessHelper.RunAsync(fileName, arguments, 300000);
                Log($"   退出码: {exitCode}");

                if (exitCode == 0 || exitCode == 3010)
                {
                    Log($"   ✔ 卸载成功");
                    return;
                }
            }

            // === 兜底：直接运行注册表中的 UninstallString ===
            if (!string.IsNullOrEmpty(product.UninstallString))
            {
                Log($"   尝试直接执行卸载命令...");
                var exitCode = await ProcessHelper.RunAsync("cmd.exe",
                    $"/c {product.UninstallString}", 300000);
                Log($"   直接执行退出码: {exitCode}");
                if (exitCode == 0 || exitCode == 3010)
                {
                    Log($"   ✔ 卸载成功");
                    return;
                }
            }

            Log($"   ⚠ 自动卸载可能未完成，请手动检查");
        }
        catch (Exception ex)
        {
            Log($"   ❌ 卸载出错: {ex.Message}");
        }
    }

    // ============================================================
    //  辅助
    // ============================================================
    private List<CadProduct> GetSelectedProducts()
    {
        var selected = new List<CadProduct>();
        foreach (var child in productListPanel.Children)
        {
            if (child is Border border && border.Child is StackPanel sp)
            {
                foreach (var item in sp.Children)
                {
                    if (item is CheckBox { IsChecked: true, Tag: CadProduct p })
                        selected.Add(p);
                }
            }
        }
        return selected;
    }

    private void Log(string message)
    {
        Dispatcher.BeginInvoke(() =>
        {
            txtLog.AppendText(message + Environment.NewLine);
            txtLog.ScrollToEnd();
        });
    }

    private void SetStatus(string text) => txtStatus.Text = text;

    private void BtnClearLog_Click(object sender, RoutedEventArgs e) => txtLog.Clear();
}
