using System.Diagnostics;
using AutoCADUninstaller.Helpers;
using AutoCADUninstaller.Models;
using AutoCADUninstaller.Vendors;

namespace AutoCADUninstaller.Services;

/// <summary>
/// CAD 进程终止服务 — 支持进程树终止和 WMI 兜底
/// </summary>
public static class ProcessKiller
{
    /// <summary>
    /// 终止所有已知 CAD 厂商的进程
    /// </summary>
    public static int KillAll(Action<string>? log = null)
    {
        var vendors = VendorRegistry.GetAll();
        var killedPids = new HashSet<int>();
        var count = 0;

        foreach (var vendor in vendors)
        {
            count += KillByVendor(vendor, killedPids, log);
        }

        // 兜底: 用 taskkill 处理可能遗漏的
        var fallbackNames = new[]
        {
            // Autodesk
            "acad.exe", "accoreconsole.exe", "acsignapply.exe",
            "AdAppMgr.exe", "AdAppMgrSvc.exe", "AdskLicensingService.exe",
            "AdskLicensingAgent.exe", "AdskIdentityService.exe", "AdSSO.exe",
            "AdskAccessServiceHost.exe", "GenuineService.exe",
            "AcWebBrowser.exe", "AcCloudConsole.exe", "AdskFlex.exe",
            "AdODIS.exe", "AcSettingSync.exe", "AcadFecc.exe",
            "AcadFeccProxy.exe", "AcadMgp.exe", "ACAD_Private.exe",
            "senddmp.exe", "Inventor.exe", "Revit.exe",
            "3dsmax.exe", "maya.exe", "Civil3D.exe",
            "Navisworks.exe", "Vault.exe", "Fusion360.exe",
            "FusionClient.exe", "DesktopConnector.exe",
            "DynamoCore.exe", "ReCap.exe",
            "lmgrd.exe", "lmutil.exe", "lmtools.exe",
            "FNPLicensingService.exe", "FlexNet.exe",
            // SolidWorks
            "SLDWORKS.exe", "eDrawings.exe", "SWViewer.exe",
            "swShellFlexLauncher.exe", "SWScheduler.exe",
            // CATIA
            "CNEXT.exe", "CATIA.exe", "CATV5.exe", "JS0GROUP.exe",
            // Siemens NX
            "ugraf.exe", "ugs_router.exe", "ugii.exe",
            "Teamcenter.exe", "tc_server.exe", "TcVis.exe",
            // Solid Edge
            "Edge.exe", "sedraft.exe", "separt.exe", "seassy.exe",
            "DFTView.exe", "SEInstallCheck.exe",
            // PTC Creo
            "parametric.exe", "proe.exe", "pro_comm.exe",
            "CreoView.exe", "xtop.exe", "Mathcad.exe",
            // Bentley
            "MicroStation.exe", "ustation.exe", "BentleyLicensing.exe",
            "ConnectionClient.exe", "STAAD.exe",
            // Others
            "ArchiCAD.exe", "ANSYS.exe", "Rhino.exe",
            "ZWCAD.exe", "GstarCAD.exe", "BricsCAD.exe",
            "SketchUp.exe", "Altium.exe", "DraftSight.exe",
            "FreeCAD.exe", "CorelCAD.exe", "TurboCAD.exe",
            "Vectorworks.exe", "Allplan.exe",
        };
        foreach (var name in fallbackNames)
            ProcessHelper.Run("taskkill", $"/F /IM {name}", false);

        Thread.Sleep(1000);
        log?.Invoke("   ✔ 进程清理完成");
        return count;
    }

    /// <summary>
    /// 终止指定厂商的进程
    /// </summary>
    public static int KillByVendor(VendorDef vendor, HashSet<int>? killedPids = null, Action<string>? log = null)
    {
        killedPids ??= new HashSet<int>();
        var count = 0;

        // 精确匹配
        foreach (var name in vendor.KillProcesses)
        {
            count += KillByName(name, killedPids, log);
        }

        // 模式匹配
        if (vendor.KillPatterns.Length > 0)
        {
            try
            {
                foreach (var proc in Process.GetProcesses())
                {
                    if (killedPids.Contains(proc.Id)) { proc.Dispose(); continue; }
                    try
                    {
                        if (ProcessHelper.MatchesProcess(proc.ProcessName, [], vendor.KillPatterns))
                        {
                            log?.Invoke($"   🔪 终止进程: {proc.ProcessName} (PID: {proc.Id})");
                            proc.Kill(true);
                            proc.WaitForExit(3000);
                            killedPids.Add(proc.Id);
                            count++;
                        }
                    }
                    catch { }
                    finally { proc.Dispose(); }
                }
            }
            catch { }
        }

        return count;
    }

    private static int KillByName(string name, HashSet<int> killedPids, Action<string>? log)
    {
        var count = 0;
        try
        {
            foreach (var proc in Process.GetProcessesByName(name))
            {
                if (killedPids.Contains(proc.Id)) { proc.Dispose(); continue; }
                try
                {
                    log?.Invoke($"   🔪 终止进程: {proc.ProcessName} (PID: {proc.Id})");
                    proc.Kill(true);
                    proc.WaitForExit(3000);
                    killedPids.Add(proc.Id);
                    count++;
                }
                catch { }
                finally { proc.Dispose(); }
            }
        }
        catch { }
        return count;
    }
}
