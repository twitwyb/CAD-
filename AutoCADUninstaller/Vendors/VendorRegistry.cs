using AutoCADUninstaller.Models;

namespace AutoCADUninstaller.Vendors;

/// <summary>
/// CAD 厂商注册表 — 所有支持的 CAD 厂商及其清理规则
/// </summary>
public static class VendorRegistry
{
    public static List<VendorDef> GetAll()
    {
        return
        [
            CreateAutodesk(),
            CreateSolidWorks(),
            CreateCATIA(),
            CreateSiemensNX(),
            CreateSolidEdge(),
            CreatePTCCreo(),
            CreateBentley(),
            CreateZWCAD(),
            CreateGstarCAD(),
            CreateCAXA(),
            CreateBricsCAD(),
            CreateArchiCAD(),
            CreateVectorworks(),
            CreateAllplan(),
            CreateSketchUp(),
            CreateRhinoceros(),
            CreateANSYS(),
            CreateAltium(),
            CreateCadence(),
            CreateSynopsys(),
            CreateMentorGraphics(),
            CreateDraftSight(),
            CreateFreeCAD(),
            CreateLibreCAD(),
            CreateTurboCAD(),
            CreateCorelCAD(),
            CreateWeidi(),
            CreateHongye(),
            CreateRichpeace(),
            CreateGerber(),
            CreateLCEDA(),
        ];
    }

    // ================================================================
    //  Autodesk
    // ================================================================
    private static VendorDef CreateAutodesk() => new()
    {
        Name = "Autodesk",
        Icon = "🅰️",
        IsAutodesk = true,
        ScanKeywords =
        [
            "Autodesk", "AutoCAD", "Revit", "Inventor", "3ds Max", "Maya",
            "Civil 3D", "Navisworks", "Vault", "Fusion 360", "Fusion360",
            "SketchBook", "Mudbox", "MotionBuilder", "Alias", "VRED",
            "Robot", "Advance Steel", "Plant 3D",
            "Raster Design", "Map 3D", "Mechanical",
            "Autodesk Desktop App", "Autodesk App Manager", "Autodesk Genuine",
            "Autodesk Licensing", "Autodesk Identity", "Autodesk Access",
            "Autodesk Desktop Connector", "Autodesk BIM 360",
            "Autodesk Construction Cloud",
            "Dynamo", "Autodesk Material Library", "Autodesk Content Service",
            "Autodesk SSO", "Autodesk Network License Manager", "Autodesk ReCap",
        ],
        KillProcesses =
        [
            "acad", "AutoCAD", "accoreconsole", "acsignapply",
            "AdAppMgr", "AdAppMgrSvc", "AdskLicensing", "AdskLicensingService",
            "AdskIdentity", "AdSSO", "AdskAccessServiceHost",
            "GenuineService", "ACAD_Private", "senddmp",
            "Inventor", "Revit", "3dsmax", "maya", "Civil3D",
            "Navisworks", "Vault", "Fusion360", "FusionClient",
            "BIM360", "DesktopConnector", "AutodeskAppManager",
            "AcWebBrowser", "AcCloudConsole", "AdskFlex",
            "lmgrd", "lmutil", "lmtools",
            "FNPLicensingService", "FlexNet",
            "DynamoCore", "DynamoSandbox",
            "ReCap", "AcSettingSync", "AdODIS",
            "AdskLicensingAgent", "AcadFecc", "AcadFeccProxy", "AcadMgp",
        ],
        KillPatterns =
        [
            "acad", "Adsk", "Autodesk", "Revit", "Inventor",
            "3dsmax", "maya", "Navisworks", "Vault",
        ],
        Services =
        [
            "Autodesk", "AdskLicensing", "AdskIdentity",
            "AdskAccess", "GenuineService", "FlexNet",
            "FNPLicensing", "AdAppMgr",
            "Autodesk Desktop App Service", "Autodesk Content Service",
            "Autodesk Licensing Service", "Autodesk Genuine Service",
        ],
        ScheduledTasks =
        [
            "Autodesk", "AutoCAD", "AdskLicensing", "GenuineService",
            "AdskIdentity", "AdskAccess", "AdAppMgr",
        ],
        FilePathTemplates =
        [
            @"%ProgramFiles%\Autodesk\AutoCAD {ver}",
            @"%ProgramFiles%\Autodesk\{ver}",
        ],
        FixedFilePaths =
        [
            @"%ProgramFiles%\Autodesk",
            @"%ProgramFiles(x86)%\Autodesk",
            @"%ProgramData%\Autodesk",
            @"%AppData%\Autodesk",
            @"%LocalAppData%\Autodesk",
            @"%UserProfile%\Documents\Autodesk",
            @"%Temp%\Autodesk",
            @"%LocalAppData%\Autodesk\AdODIS",
            @"%LocalAppData%\Autodesk\ODIS",
            @"%ProgramData%\Autodesk\CLM",
            @"%ProgramData%\Autodesk\AdskLicensingService",
            @"%LocalAppData%\Autodesk\AdskLicensingAgent",
            @"%AppData%\Autodesk\ADPSDK",
        ],
        RegistryPathTemplates = [],
        FixedRegistryPaths =
        [
            @"SOFTWARE\Autodesk",
            @"SOFTWARE\WOW6432Node\Autodesk",
        ],
        InstallerKeywords = ["Autodesk", "AutoCAD", "Revit", "Inventor", "3ds Max", "Maya"],
        ComServerKeywords = ["Autodesk", "AutoCAD"],
        EnvPathKeywords = ["Autodesk"],
        FontKeywords = ["Autodesk", "AutoCAD", "Revit"],
        FileAssociations = [".dwg", ".dxf", ".dwt", ".dws", ".dgn"],
    };

    // ================================================================
    //  SolidWorks
    // ================================================================
    private static VendorDef CreateSolidWorks() => new()
    {
        Name = "SolidWorks",
        Icon = "🔷",
        ScanKeywords =
        [
            "SolidWorks", "SOLIDWORKS", "eDrawings", "SolidWorks Explorer",
            "SolidWorks Visualize", "SolidWorks Composer", "SolidWorks PDM",
            "SolidWorks Electrical", "SolidWorks Simulation",
            "SolidWorks Flow Simulation", "SolidWorks Plastics",
            "SolidWorks MBD", "SolidWorks Inspection",
            "SolidWorks Manage", "SolidWorks CAM",
        ],
        KillProcesses =
        [
            "SLDWORKS", "sldworks", "SWViewer", "eDrawings",
            "swShellFlexLauncher", "SWScheduler", "ImeScheduler",
            "SWBackgroundProcessor", "SolidWorksVisualize",
            "SWDocumentManager", "sldProcMon", "sldIM",
        ],
        KillPatterns = ["SolidWorks", "SLDWORKS", "eDrawings"],
        Services =
        [
            "SolidWorks Licensing Service", "SolidWorks Access",
            "SolidWorks Flow Simulation", "SW_PDM_Service",
            "SWDPScheduler", "SolidWorks PDM Server",
        ],
        ScheduledTasks = ["SolidWorks", "SOLIDWORKS"],
        FilePathTemplates = [],
        FixedFilePaths =
        [
            @"%ProgramFiles%\SOLIDWORKS Corp",
            @"%ProgramFiles%\SOLIDWORKS",
            @"%ProgramFiles(x86)%\SOLIDWORKS Corp",
            @"%ProgramFiles(x86)%\SOLIDWORKS",
            @"%ProgramData%\SOLIDWORKS",
            @"%AppData%\SOLIDWORKS",
            @"%LocalAppData%\SOLIDWORKS",
            @"%UserProfile%\Documents\SOLIDWORKS",
            @"%CommonProgramFiles%\SOLIDWORKS",
            @"%CommonProgramFiles(x86)%\SOLIDWORKS",
        ],
        RegistryPathTemplates = [],
        FixedRegistryPaths =
        [
            @"SOFTWARE\SolidWorks",
            @"SOFTWARE\WOW6432Node\SolidWorks",
        ],
        InstallerKeywords = ["SolidWorks", "SOLIDWORKS", "eDrawings"],
        ComServerKeywords = ["SolidWorks", "SOLIDWORKS"],
        EnvPathKeywords = ["SOLIDWORKS", "SolidWorks"],
        FontKeywords = ["SolidWorks"],
        FileAssociations = [".sldprt", ".sldasm", ".slddrw", ".slddrt", ".eprt", ".easm", ".edrw"],
    };

    // ================================================================
    //  CATIA
    // ================================================================
    private static VendorDef CreateCATIA() => new()
    {
        Name = "CATIA",
        Icon = "🔶",
        ScanKeywords = ["CATIA", "CATIAV5", "3DEXPERIENCE CATIA"],
        KillProcesses = ["CNEXT", "cnext", "CATIA", "catia", "CATV5", "JS0GROUP"],
        KillPatterns = ["CATIA", "CNEXT"],
        Services = ["CATIA"],
        ScheduledTasks = ["CATIA"],
        FilePathTemplates = [],
        FixedFilePaths =
        [
            @"%ProgramFiles%\Dassault Systemes",
            @"%ProgramFiles(x86)%\Dassault Systemes",
            @"%ProgramData%\Dassault Systemes",
            @"%AppData%\Dassault Systemes",
            @"%LocalAppData%\Dassault Systemes",
            @"%UserProfile%\Documents\CATIA",
        ],
        RegistryPathTemplates = [],
        FixedRegistryPaths =
        [
            @"SOFTWARE\Dassault Systemes",
            @"SOFTWARE\WOW6432Node\Dassault Systemes",
        ],
        InstallerKeywords = ["CATIA", "Dassault"],
        ComServerKeywords = ["CATIA"],
        EnvPathKeywords = ["CATIA", "Dassault"],
        FontKeywords = [],
        FileAssociations = [".catpart", ".catproduct", ".catdrawing", ".cgr", ".model"],
    };

    // ================================================================
    //  Siemens NX
    // ================================================================
    private static VendorDef CreateSiemensNX() => new()
    {
        Name = "Siemens NX",
        Icon = "🟢",
        ScanKeywords =
        [
            "Siemens NX", "UG NX", "NX10", "NX11", "NX12",
            "NX1847", "NX1872", "NX1899", "NX1926", "NX1953", "NX1980",
            "NX2007", "NX2206", "NX2306", "NX2312", "NX2406",
            "Siemens PLM", "Teamcenter", "Tecnomatix",
            "Plant Simulation", "Process Simulate",
        ],
        KillProcesses =
        [
            "ugraf", "UGRAF", "ugs_router", "lmgrd",
            "ugii", "UGII", "librium", "Teamcenter", "tc_server",
            "TcVis", "eMExec", "ugs_license", "ugraf.exe",
        ],
        KillPatterns = ["Siemens", "ugraf", "ugii", "Teamcenter"],
        Services =
        [
            "Siemens", "UGS", "ugraf", "ugii", "Teamcenter",
            "ugs_license", "TcServer", "lmgrd",
        ],
        ScheduledTasks = ["Siemens", "NX", "Teamcenter", "UGS"],
        FilePathTemplates = [],
        FixedFilePaths =
        [
            @"%ProgramFiles%\Siemens",
            @"%ProgramFiles(x86)%\Siemens",
            @"%ProgramData%\Siemens",
            @"%AppData%\Siemens",
            @"%LocalAppData%\Siemens",
            @"%UserProfile%\Documents\Siemens",
        ],
        RegistryPathTemplates = [],
        FixedRegistryPaths =
        [
            @"SOFTWARE\Siemens",
            @"SOFTWARE\WOW6432Node\Siemens",
            @"SOFTWARE\UGS",
            @"SOFTWARE\WOW6432Node\UGS",
        ],
        InstallerKeywords = ["Siemens", "NX ", "UGS"],
        ComServerKeywords = ["Siemens", "UGS"],
        EnvPathKeywords = ["Siemens", "UGS"],
        FontKeywords = [],
        FileAssociations = [".prt", ".asm", ".dwf"],
    };

    // ================================================================
    //  Solid Edge
    // ================================================================
    private static VendorDef CreateSolidEdge() => new()
    {
        Name = "Solid Edge",
        Icon = "🔵",
        ScanKeywords = ["Solid Edge", "SolidEdge"],
        KillProcesses = ["Edge.exe", "sedraft", "separt", "seassy", "DFTView", "SEInstallCheck"],
        KillPatterns = ["SolidEdge"],
        Services = ["Solid Edge", "SolidEdge"],
        ScheduledTasks = ["Solid Edge"],
        FilePathTemplates = [],
        FixedFilePaths =
        [
            @"%ProgramFiles%\Siemens\Solid Edge",
            @"%ProgramData%\Siemens\Solid Edge",
            @"%AppData%\Siemens\Solid Edge",
            @"%LocalAppData%\Siemens\Solid Edge",
            @"%UserProfile%\Documents\Solid Edge",
        ],
        RegistryPathTemplates = [],
        FixedRegistryPaths =
        [
            @"SOFTWARE\Siemens\Solid Edge",
            @"SOFTWARE\WOW6432Node\Siemens\Solid Edge",
        ],
        InstallerKeywords = ["Solid Edge"],
        ComServerKeywords = ["Solid Edge"],
        EnvPathKeywords = ["Solid Edge"],
        FontKeywords = [],
        FileAssociations = [".par", ".asm", ".dft", ".psm"],
    };

    // ================================================================
    //  PTC Creo
    // ================================================================
    private static VendorDef CreatePTCCreo() => new()
    {
        Name = "PTC Creo",
        Icon = "🔴",
        ScanKeywords =
        [
            "PTC", "Creo", "Creo Parametric", "Creo Direct",
            "Creo Simulate", "Creo View", "Creo Illustrate",
            "Pro/ENGINEER", "ProE", "Windchill", "Mathcad",
        ],
        KillProcesses =
        [
            "parametric", "proe", "pro_comm", "nmsd", "nmsd64",
            "CreoView", "pfcls_comm", "xtop", "xtop64",
            "pro_comm_msg", "jlink", "pbc", "proe_exe",
            "Mathcad", "mcad",
        ],
        KillPatterns = ["Creo", "PTC", "parametric", "proe", "Windchill", "Mathcad"],
        Services = ["PTC", "Creo", "Windchill", "pro_comm"],
        ScheduledTasks = ["PTC", "Creo", "Windchill", "Mathcad"],
        FilePathTemplates = [],
        FixedFilePaths =
        [
            @"%ProgramFiles%\PTC",
            @"%ProgramFiles(x86)%\PTC",
            @"%ProgramData%\PTC",
            @"%AppData%\PTC",
            @"%LocalAppData%\PTC",
            @"%UserProfile%\Documents\PTC",
            @"%USERPROFILE%\.ptc",
        ],
        RegistryPathTemplates = [],
        FixedRegistryPaths =
        [
            @"SOFTWARE\PTC",
            @"SOFTWARE\WOW6432Node\PTC",
        ],
        InstallerKeywords = ["PTC", "Creo", "Pro/ENGINEER", "Windchill", "Mathcad"],
        ComServerKeywords = ["PTC", "Creo"],
        EnvPathKeywords = ["PTC", "Creo"],
        FontKeywords = [],
        FileAssociations = [".prt", ".asm", ".drw", ".frm"],
    };

    // ================================================================
    //  Bentley
    // ================================================================
    private static VendorDef CreateBentley() => new()
    {
        Name = "Bentley",
        Icon = "🟤",
        ScanKeywords =
        [
            "Bentley", "MicroStation", "OpenRoads", "OpenBridge",
            "OpenBuildings", "OpenPlant", "STAAD Pro", "STAAD.Pro",
            "PLAXIS", "ContextCapture", "iTwin",
            "Bentley Map", "Bentley View", "ProjectWise",
            "AssetWise", "Bentley Navigator",
        ],
        KillProcesses =
        [
            "MicroStation", "ustation", "USTATION", "Bentley",
            "ConfigExplorer", "LicenseTool", "BentleyLicensing",
            "ConnectionClient", "BentleyMap", "STAAD",
        ],
        KillPatterns = ["Bentley", "MicroStation", "ustation", "OpenRoads", "STAAD"],
        Services = ["Bentley", "MicroStation", "BentleyLicensing", "Connection Client"],
        ScheduledTasks = ["Bentley", "MicroStation"],
        FilePathTemplates = [],
        FixedFilePaths =
        [
            @"%ProgramFiles%\Bentley",
            @"%ProgramFiles(x86)%\Bentley",
            @"%ProgramData%\Bentley",
            @"%AppData%\Bentley",
            @"%LocalAppData%\Bentley",
            @"%UserProfile%\Documents\Bentley",
        ],
        RegistryPathTemplates = [],
        FixedRegistryPaths =
        [
            @"SOFTWARE\Bentley",
            @"SOFTWARE\WOW6432Node\Bentley",
        ],
        InstallerKeywords = ["Bentley", "MicroStation", "STAAD"],
        ComServerKeywords = ["Bentley"],
        EnvPathKeywords = ["Bentley"],
        FontKeywords = [],
        FileAssociations = [".dgn", ".cel", ".rdl"],
    };

    // ================================================================
    //  ZWCAD (中望)
    // ================================================================
    private static VendorDef CreateZWCAD() => new()
    {
        Name = "ZWCAD",
        Icon = "🟠",
        ScanKeywords = ["ZWCAD", "ZWSOFT", "中望", "ZW3D", "ZWCAD Mechanical", "ZWCAD Architecture"],
        KillProcesses = ["ZWCAD", "zwcad", "ZwStart", "ZWSOFT", "ZW3D"],
        KillPatterns = ["ZWCAD", "ZWSOFT", "ZW3D"],
        Services = ["ZWCAD", "ZWSOFT"],
        ScheduledTasks = ["ZWCAD", "ZWSOFT"],
        FilePathTemplates = [],
        FixedFilePaths =
        [
            @"%ProgramFiles%\ZWSOFT",
            @"%ProgramFiles(x86)%\ZWSOFT",
            @"%ProgramData%\ZWSOFT",
            @"%AppData%\ZWSOFT",
            @"%LocalAppData%\ZWSOFT",
            @"%UserProfile%\Documents\ZWSOFT",
        ],
        RegistryPathTemplates = [],
        FixedRegistryPaths =
        [
            @"SOFTWARE\ZWSOFT",
            @"SOFTWARE\WOW6432Node\ZWSOFT",
        ],
        InstallerKeywords = ["ZWCAD", "ZWSOFT", "ZW3D"],
        ComServerKeywords = ["ZWCAD"],
        EnvPathKeywords = ["ZWSOFT"],
        FontKeywords = [],
        FileAssociations = [],
    };

    // ================================================================
    //  GstarCAD (浩辰)
    // ================================================================
    private static VendorDef CreateGstarCAD() => new()
    {
        Name = "GstarCAD",
        Icon = "🟡",
        ScanKeywords = ["GstarCAD", "Gstarsoft", "浩辰", "GstarCAD Mechanical", "GstarCAD Architecture"],
        KillProcesses = ["GstarCAD", "gstarcad", "gcad"],
        KillPatterns = ["GstarCAD", "Gstarsoft"],
        Services = ["GstarCAD", "Gstarsoft"],
        ScheduledTasks = ["GstarCAD", "Gstarsoft"],
        FilePathTemplates = [],
        FixedFilePaths =
        [
            @"%ProgramFiles%\Gstarsoft",
            @"%ProgramFiles(x86)%\Gstarsoft",
            @"%ProgramData%\Gstarsoft",
            @"%AppData%\Gstarsoft",
            @"%LocalAppData%\Gstarsoft",
        ],
        RegistryPathTemplates = [],
        FixedRegistryPaths =
        [
            @"SOFTWARE\Gstarsoft",
            @"SOFTWARE\WOW6432Node\Gstarsoft",
        ],
        InstallerKeywords = ["GstarCAD", "Gstarsoft"],
        ComServerKeywords = ["GstarCAD"],
        EnvPathKeywords = ["Gstarsoft"],
        FontKeywords = [],
        FileAssociations = [],
    };

    // ================================================================
    //  CAXA（数码大方）
    // ================================================================
    private static VendorDef CreateCAXA() => new()
    {
        Name = "CAXA",
        Icon = "📐",
        ScanKeywords = ["CAXA", "数码大方", "CAXA电子图板", "CAXA 3D", "CAXA实体设计",
                         "CAXA CAD", "CAXA CAM", "CAXA CAPP", "CAXA PLM",
                         "CAXA工艺图表", "CAXA图文档"],
        KillProcesses = ["CAXA", "caxa", "CAXAW", "CAXA3D", "CAXACAD"],
        KillPatterns = ["CAXA"],
        Services = ["CAXA"],
        ScheduledTasks = ["CAXA"],
        FilePathTemplates = [],
        FixedFilePaths =
        [
            @"%ProgramFiles%\CAXA",
            @"%ProgramFiles(x86)%\CAXA",
            @"%ProgramData%\CAXA",
            @"%AppData%\CAXA",
            @"%LocalAppData%\CAXA",
            @"%UserProfile%\Documents\CAXA",
        ],
        RegistryPathTemplates = [],
        FixedRegistryPaths =
        [
            @"SOFTWARE\CAXA",
            @"SOFTWARE\WOW6432Node\CAXA",
            @"SOFTWARE\数码大方",
        ],
        InstallerKeywords = ["CAXA", "数码大方"],
        ComServerKeywords = ["CAXA"],
        EnvPathKeywords = ["CAXA"],
        FontKeywords = [],
        FileAssociations = [],
    };

    // ================================================================
    //  BricsCAD
    // ================================================================
    private static VendorDef CreateBricsCAD() => new()
    {
        Name = "BricsCAD",
        Icon = "🟣",
        ScanKeywords = ["BricsCAD", "Bricsys", "BricsCAD BIM", "BricsCAD Mechanical"],
        KillProcesses = ["BricsCAD", "bricscad", "BricsysApp"],
        KillPatterns = ["BricsCAD", "Bricsys"],
        Services = ["BricsCAD", "Bricsys"],
        ScheduledTasks = ["BricsCAD", "Bricsys"],
        FilePathTemplates = [],
        FixedFilePaths =
        [
            @"%ProgramFiles%\Bricsys",
            @"%ProgramFiles(x86)%\Bricsys",
            @"%ProgramData%\Bricsys",
            @"%AppData%\Bricsys",
            @"%LocalAppData%\Bricsys",
        ],
        RegistryPathTemplates = [],
        FixedRegistryPaths =
        [
            @"SOFTWARE\Bricsys",
            @"SOFTWARE\WOW6432Node\Bricsys",
        ],
        InstallerKeywords = ["BricsCAD", "Bricsys"],
        ComServerKeywords = ["BricsCAD"],
        EnvPathKeywords = ["Bricsys"],
        FontKeywords = [],
        FileAssociations = [],
    };

    // ================================================================
    //  ArchiCAD
    // ================================================================
    private static VendorDef CreateArchiCAD() => new()
    {
        Name = "ArchiCAD",
        Icon = "🏛️",
        ScanKeywords = ["ArchiCAD", "Graphisoft", "BIMx", "BIM Server"],
        KillProcesses = ["ArchiCAD", "archicad", "BIMx", "BIMServer"],
        KillPatterns = ["ArchiCAD", "Graphisoft", "BIMx"],
        Services = ["Graphisoft", "ArchiCAD", "BIM Server"],
        ScheduledTasks = ["Graphisoft", "ArchiCAD"],
        FilePathTemplates = [],
        FixedFilePaths =
        [
            @"%ProgramFiles%\Graphisoft",
            @"%ProgramFiles(x86)%\Graphisoft",
            @"%ProgramData%\Graphisoft",
            @"%AppData%\Graphisoft",
            @"%LocalAppData%\Graphisoft",
            @"%UserProfile%\Documents\Graphisoft",
        ],
        RegistryPathTemplates = [],
        FixedRegistryPaths =
        [
            @"SOFTWARE\Graphisoft",
            @"SOFTWARE\WOW6432Node\Graphisoft",
        ],
        InstallerKeywords = ["ArchiCAD", "Graphisoft"],
        ComServerKeywords = ["Graphisoft"],
        EnvPathKeywords = ["Graphisoft"],
        FontKeywords = [],
        FileAssociations = [".pln", ".pla", ".pld", ".bpx"],
    };

    // ================================================================
    //  Vectorworks
    // ================================================================
    private static VendorDef CreateVectorworks() => new()
    {
        Name = "Vectorworks",
        Icon = "📐",
        ScanKeywords = ["Vectorworks", "Nemetschek", "Vectorworks Designer", "Vectorworks Architect"],
        KillProcesses = ["Vectorworks", "vectorworks"],
        KillPatterns = ["Vectorworks", "Nemetschek"],
        Services = ["Vectorworks", "Nemetschek"],
        ScheduledTasks = ["Vectorworks", "Nemetschek"],
        FilePathTemplates = [],
        FixedFilePaths =
        [
            @"%ProgramFiles%\Vectorworks",
            @"%ProgramFiles(x86)%\Vectorworks",
            @"%ProgramData%\Vectorworks",
            @"%AppData%\Vectorworks",
            @"%LocalAppData%\Vectorworks",
            @"%ProgramFiles%\Nemetschek",
            @"%ProgramData%\Nemetschek",
        ],
        RegistryPathTemplates = [],
        FixedRegistryPaths =
        [
            @"SOFTWARE\Vectorworks",
            @"SOFTWARE\Nemetschek",
            @"SOFTWARE\WOW6432Node\Vectorworks",
            @"SOFTWARE\WOW6432Node\Nemetschek",
        ],
        InstallerKeywords = ["Vectorworks", "Nemetschek"],
        ComServerKeywords = ["Vectorworks"],
        EnvPathKeywords = ["Vectorworks", "Nemetschek"],
        FontKeywords = [],
        FileAssociations = [".vwx"],
    };

    // ================================================================
    //  Allplan
    // ================================================================
    private static VendorDef CreateAllplan() => new()
    {
        Name = "Allplan",
        Icon = "🏗️",
        ScanKeywords = ["Allplan", "Nemetschek Allplan", "Allplan BIM"],
        KillProcesses = ["Allplan", "allplan", "NemService"],
        KillPatterns = ["Allplan", "Nemetschek"],
        Services = ["Allplan", "Nemetschek"],
        ScheduledTasks = ["Allplan", "Nemetschek"],
        FilePathTemplates = [],
        FixedFilePaths =
        [
            @"%ProgramFiles%\Allplan",
            @"%ProgramFiles%\Nemetschek",
            @"%ProgramData%\Nemetschek",
            @"%ProgramData%\Allplan",
            @"%AppData%\Nemetschek",
            @"%LocalAppData%\Allplan",
        ],
        RegistryPathTemplates = [],
        FixedRegistryPaths =
        [
            @"SOFTWARE\Nemetschek",
            @"SOFTWARE\WOW6432Node\Nemetschek",
        ],
        InstallerKeywords = ["Allplan", "Nemetschek"],
        ComServerKeywords = ["Allplan"],
        EnvPathKeywords = ["Allplan", "Nemetschek"],
        FontKeywords = [],
        FileAssociations = [".ndw", ".nwf"],
    };

    // ================================================================
    //  SketchUp
    // ================================================================
    private static VendorDef CreateSketchUp() => new()
    {
        Name = "SketchUp",
        Icon = "✏️",
        ScanKeywords = ["SketchUp", "Trimble SketchUp", "SketchUp Pro", "SketchUp Viewer", "LayOut", "Style Builder"],
        KillProcesses = ["SketchUp", "sketchup", "LayOut", "StyleBuilder", "SketchUpViewer"],
        KillPatterns = ["SketchUp", "LayOut", "StyleBuilder"],
        Services = ["SketchUp", "Trimble"],
        ScheduledTasks = ["SketchUp", "Trimble"],
        FilePathTemplates = [],
        FixedFilePaths =
        [
            @"%ProgramFiles%\SketchUp",
            @"%ProgramFiles(x86)%\SketchUp",
            @"%ProgramData%\SketchUp",
            @"%AppData%\SketchUp",
            @"%LocalAppData%\SketchUp",
            @"%AppData%\Trimble",
            @"%LocalAppData%\Trimble",
        ],
        RegistryPathTemplates = [],
        FixedRegistryPaths =
        [
            @"SOFTWARE\SketchUp",
            @"SOFTWARE\Trimble",
            @"SOFTWARE\WOW6432Node\SketchUp",
        ],
        InstallerKeywords = ["SketchUp", "Trimble"],
        ComServerKeywords = ["SketchUp"],
        EnvPathKeywords = ["SketchUp"],
        FontKeywords = [],
        FileAssociations = [".skp", ".layout", ".style"],
    };

    // ================================================================
    //  Rhinoceros (Rhino)
    // ================================================================
    private static VendorDef CreateRhinoceros() => new()
    {
        Name = "Rhinoceros",
        Icon = "🦏",
        ScanKeywords = ["Rhinoceros", "Rhino 7", "Rhino 8", "Grasshopper", "Rhino3D", "Robert McNeel"],
        KillProcesses = ["Rhino", "rhino", "Rhino3D", "Grasshopper"],
        KillPatterns = ["Rhino", "Grasshopper", "McNeel"],
        Services = ["Rhino", "McNeel"],
        ScheduledTasks = ["Rhino", "McNeel"],
        FilePathTemplates = [],
        FixedFilePaths =
        [
            @"%ProgramFiles%\Rhino 7",
            @"%ProgramFiles%\Rhino 8",
            @"%ProgramFiles%\McNeel",
            @"%ProgramData%\McNeel",
            @"%AppData%\McNeel",
            @"%LocalAppData%\McNeel",
            @"%AppData%\Grasshopper",
            @"%UserProfile%\.rhino",
        ],
        RegistryPathTemplates = [],
        FixedRegistryPaths =
        [
            @"SOFTWARE\McNeel",
            @"SOFTWARE\WOW6432Node\McNeel",
            @"SOFTWARE\Rhinoceros",
        ],
        InstallerKeywords = ["Rhinoceros", "Rhino", "McNeel"],
        ComServerKeywords = ["Rhino", "McNeel"],
        EnvPathKeywords = ["Rhino", "McNeel"],
        FontKeywords = [],
        FileAssociations = [".3dm", ".3dmbak"],
    };

    // ================================================================
    //  ANSYS
    // ================================================================
    private static VendorDef CreateANSYS() => new()
    {
        Name = "ANSYS",
        Icon = "🔬",
        ScanKeywords =
        [
            "ANSYS", "Ansys", "ANSYS Mechanical", "ANSYS Fluent",
            "ANSYS CFX", "ANSYS Maxwell", "ANSYS HFSS",
            "SpaceClaim", "Granta", "LS-DYNA", "Ansys Discovery",
            "Ansys Workbench", "Ansys Electronics",
        ],
        KillProcesses =
        [
            "ANSYS", "ansys", "ansyswb", "wbconnect", "dxserver",
            "dxclients", "SpaceClaim", "SCDM", "Discovery",
            "UnsGrid", "Fluent", "cfx5solve", "postcfd",
            "Maxwell", "HFSS", "EMLicense",
        ],
        KillPatterns = ["ANSYS", "Ansys", "Fluent", "SpaceClaim", "Discovery"],
        Services = ["ANSYS", "Ansys", "Ansys Licensing"],
        ScheduledTasks = ["ANSYS", "Ansys"],
        FilePathTemplates = [],
        FixedFilePaths =
        [
            @"%ProgramFiles%\ANSYS Inc",
            @"%ProgramFiles%\ANSYS",
            @"%ProgramFiles(x86)%\ANSYS",
            @"%ProgramData%\ANSYS",
            @"%AppData%\ANSYS",
            @"%LocalAppData%\ANSYS",
            @"%UserProfile%\Documents\ANSYS",
        ],
        RegistryPathTemplates = [],
        FixedRegistryPaths =
        [
            @"SOFTWARE\ANSYS",
            @"SOFTWARE\ANSYS Inc",
            @"SOFTWARE\WOW6432Node\ANSYS",
        ],
        InstallerKeywords = ["ANSYS", "Ansys"],
        ComServerKeywords = ["ANSYS"],
        EnvPathKeywords = ["ANSYS"],
        FontKeywords = [],
        FileAssociations = [],
    };

    // ================================================================
    //  Altium Designer
    // ================================================================
    private static VendorDef CreateAltium() => new()
    {
        Name = "Altium Designer",
        Icon = "⚡",
        ScanKeywords = ["Altium", "Altium Designer", "Altium Vault", "Altium 365", "Altium Concord Pro"],
        KillProcesses = ["Altium", "altium", "DXP", "dxp", "AltiumDesigner"],
        KillPatterns = ["Altium", "DXP"],
        Services = ["Altium"],
        ScheduledTasks = ["Altium"],
        FilePathTemplates = [],
        FixedFilePaths =
        [
            @"%ProgramFiles%\Altium",
            @"%ProgramFiles(x86)%\Altium",
            @"%ProgramData%\Altium",
            @"%AppData%\Altium",
            @"%LocalAppData%\Altium",
            @"%UserProfile%\Documents\Altium",
        ],
        RegistryPathTemplates = [],
        FixedRegistryPaths =
        [
            @"SOFTWARE\Altium",
            @"SOFTWARE\WOW6432Node\Altium",
        ],
        InstallerKeywords = ["Altium"],
        ComServerKeywords = ["Altium"],
        EnvPathKeywords = ["Altium"],
        FontKeywords = [],
        FileAssociations = [".PcbDoc", ".SchDoc", ".PrjPCB"],
    };

    // ================================================================
    //  Cadence
    // ================================================================
    private static VendorDef CreateCadence() => new()
    {
        Name = "Cadence",
        Icon = "🔧",
        ScanKeywords =
        [
            "Cadence", "OrCAD", "Allegro", "Virtuoso",
            "Cadence SPB", "Cadence IC", "Pulse",
            "OrCAD Capture", "OrCAD PCB", "Allegro PCB",
        ],
        KillProcesses =
        [
            "allegro", "Allegro", "capture", "orcad", "OrCAD",
            "virtuoso", "cdsMsgServer", "cdsNameServer",
            "cdsServManager", "Pulse",
        ],
        KillPatterns = ["Cadence", "OrCAD", "Allegro", "Virtuoso"],
        Services = ["Cadence", "OrCAD", "cdsMsgServer"],
        ScheduledTasks = ["Cadence", "OrCAD"],
        FilePathTemplates = [],
        FixedFilePaths =
        [
            @"%ProgramFiles%\Cadence",
            @"%ProgramFiles%\OrCAD",
            @"%ProgramData%\Cadence",
            @"%AppData%\Cadence",
            @"%LocalAppData%\Cadence",
        ],
        RegistryPathTemplates = [],
        FixedRegistryPaths =
        [
            @"SOFTWARE\Cadence Design Systems",
            @"SOFTWARE\WOW6432Node\Cadence Design Systems",
            @"SOFTWARE\OrCAD",
        ],
        InstallerKeywords = ["Cadence", "OrCAD", "Allegro"],
        ComServerKeywords = ["Cadence"],
        EnvPathKeywords = ["Cadence", "OrCAD", "CDSROOT"],
        FontKeywords = [],
        FileAssociations = [".brd", ".dsn", ".olb", ".lib"],
    };

    // ================================================================
    //  Synopsys
    // ================================================================
    private static VendorDef CreateSynopsys() => new()
    {
        Name = "Synopsys",
        Icon = "🔮",
        ScanKeywords = ["Synopsys", "Design Compiler", "VCS", "Verdi", "PrimeTime", "IC Compiler", "Synplify"],
        KillProcesses = ["vcs", "verdi", "dc_shell", "pt_shell", "icc2_shell", "synplify"],
        KillPatterns = ["Synopsys", "verdi", "vcs"],
        Services = ["Synopsys", "SCL"],
        ScheduledTasks = ["Synopsys"],
        FilePathTemplates = [],
        FixedFilePaths =
        [
            @"%ProgramFiles%\Synopsys",
            @"%ProgramFiles(x86)%\Synopsys",
            @"%ProgramData%\Synopsys",
            @"%AppData%\Synopsys",
            @"%LocalAppData%\Synopsys",
        ],
        RegistryPathTemplates = [],
        FixedRegistryPaths =
        [
            @"SOFTWARE\Synopsys",
            @"SOFTWARE\WOW6432Node\Synopsys",
        ],
        InstallerKeywords = ["Synopsys"],
        ComServerKeywords = ["Synopsys"],
        EnvPathKeywords = ["Synopsys", "SNPSLMD"],
        FontKeywords = [],
        FileAssociations = [],
    };

    // ================================================================
    //  Mentor Graphics / Siemens EDA
    // ================================================================
    private static VendorDef CreateMentorGraphics() => new()
    {
        Name = "Mentor Graphics",
        Icon = "🔌",
        ScanKeywords =
        [
            "Mentor", "Mentor Graphics", "Siemens EDA",
            "PADS", "Xpedition", "HyperLynx", "ModelSim",
            "Questa", "Calibre", "Tanner EDA",
        ],
        KillProcesses =
        [
            "mgls", "Mentor", "PADS", "Xpedition", "HyperLynx",
            "ModelSim", "vsim", "Questa", "Calibre",
        ],
        KillPatterns = ["Mentor", "PADS", "Xpedition", "ModelSim", "Questa"],
        Services = ["Mentor", "MGLS", "mglsd", "Siemens EDA"],
        ScheduledTasks = ["Mentor", "Siemens EDA"],
        FilePathTemplates = [],
        FixedFilePaths =
        [
            @"%ProgramFiles%\Mentor Graphics",
            @"%ProgramFiles%\Siemens EDA",
            @"%ProgramData%\Mentor Graphics",
            @"%ProgramData%\Siemens EDA",
            @"%AppData%\Mentor Graphics",
            @"%LocalAppData%\Mentor Graphics",
        ],
        RegistryPathTemplates = [],
        FixedRegistryPaths =
        [
            @"SOFTWARE\Mentor Graphics",
            @"SOFTWARE\Siemens EDA",
            @"SOFTWARE\WOW6432Node\Mentor Graphics",
        ],
        InstallerKeywords = ["Mentor", "PADS", "Xpedition", "ModelSim"],
        ComServerKeywords = ["Mentor"],
        EnvPathKeywords = ["Mentor", "MGC_HOME"],
        FontKeywords = [],
        FileAssociations = [],
    };

    // ================================================================
    //  DraftSight
    // ================================================================
    private static VendorDef CreateDraftSight() => new()
    {
        Name = "DraftSight",
        Icon = "📏",
        ScanKeywords = ["DraftSight"],
        KillProcesses = ["DraftSight", "draftsight"],
        KillPatterns = ["DraftSight"],
        Services = ["DraftSight"],
        ScheduledTasks = ["DraftSight"],
        FilePathTemplates = [],
        FixedFilePaths =
        [
            @"%ProgramFiles%\DraftSight",
            @"%ProgramFiles(x86)%\DraftSight",
            @"%ProgramData%\DraftSight",
            @"%AppData%\DraftSight",
            @"%LocalAppData%\DraftSight",
        ],
        RegistryPathTemplates = [],
        FixedRegistryPaths =
        [
            @"SOFTWARE\DraftSight",
            @"SOFTWARE\WOW6432Node\DraftSight",
        ],
        InstallerKeywords = ["DraftSight"],
        ComServerKeywords = ["DraftSight"],
        EnvPathKeywords = ["DraftSight"],
        FontKeywords = [],
        FileAssociations = [],
    };

    // ================================================================
    //  FreeCAD
    // ================================================================
    private static VendorDef CreateFreeCAD() => new()
    {
        Name = "FreeCAD",
        Icon = "🆓",
        ScanKeywords = ["FreeCAD"],
        KillProcesses = ["FreeCAD", "freecad"],
        KillPatterns = ["FreeCAD"],
        Services = [],
        ScheduledTasks = [],
        FilePathTemplates = [],
        FixedFilePaths =
        [
            @"%ProgramFiles%\FreeCAD",
            @"%ProgramFiles(x86)%\FreeCAD",
            @"%AppData%\FreeCAD",
            @"%LocalAppData%\FreeCAD",
        ],
        RegistryPathTemplates = [],
        FixedRegistryPaths =
        [
            @"SOFTWARE\FreeCAD",
            @"SOFTWARE\WOW6432Node\FreeCAD",
        ],
        InstallerKeywords = ["FreeCAD"],
        ComServerKeywords = [],
        EnvPathKeywords = ["FreeCAD"],
        FontKeywords = [],
        FileAssociations = [".FCStd"],
    };

    // ================================================================
    //  LibreCAD
    // ================================================================
    private static VendorDef CreateLibreCAD() => new()
    {
        Name = "LibreCAD",
        Icon = "📜",
        ScanKeywords = ["LibreCAD"],
        KillProcesses = ["LibreCAD", "librecad"],
        KillPatterns = ["LibreCAD"],
        Services = [],
        ScheduledTasks = [],
        FilePathTemplates = [],
        FixedFilePaths =
        [
            @"%ProgramFiles%\LibreCAD",
            @"%ProgramFiles(x86)%\LibreCAD",
            @"%AppData%\LibreCAD",
            @"%LocalAppData%\LibreCAD",
        ],
        RegistryPathTemplates = [],
        FixedRegistryPaths =
        [
            @"SOFTWARE\LibreCAD",
            @"SOFTWARE\WOW6432Node\LibreCAD",
        ],
        InstallerKeywords = ["LibreCAD"],
        ComServerKeywords = [],
        EnvPathKeywords = [],
        FontKeywords = [],
        FileAssociations = [],
    };

    // ================================================================
    //  TurboCAD
    // ================================================================
    private static VendorDef CreateTurboCAD() => new()
    {
        Name = "TurboCAD",
        Icon = "🏎️",
        ScanKeywords = ["TurboCAD", "IMSI", "IMSI/Design"],
        KillProcesses = ["TurboCAD", "tcad", "turbocad"],
        KillPatterns = ["TurboCAD", "IMSI"],
        Services = ["TurboCAD"],
        ScheduledTasks = ["TurboCAD", "IMSI"],
        FilePathTemplates = [],
        FixedFilePaths =
        [
            @"%ProgramFiles%\IMSI Design",
            @"%ProgramFiles%\TurboCAD",
            @"%ProgramData%\IMSI Design",
            @"%AppData%\IMSI Design",
            @"%LocalAppData%\IMSI Design",
        ],
        RegistryPathTemplates = [],
        FixedRegistryPaths =
        [
            @"SOFTWARE\IMSI Design",
            @"SOFTWARE\IMSI",
            @"SOFTWARE\TurboCAD",
            @"SOFTWARE\WOW6432Node\IMSI Design",
        ],
        InstallerKeywords = ["TurboCAD", "IMSI"],
        ComServerKeywords = ["TurboCAD"],
        EnvPathKeywords = ["TurboCAD"],
        FontKeywords = [],
        FileAssociations = [],
    };

    // ================================================================
    //  CorelCAD
    // ================================================================
    private static VendorDef CreateCorelCAD() => new()
    {
        Name = "CorelCAD",
        Icon = "💎",
        ScanKeywords = ["CorelCAD", "Corel CAD", "Corel"],
        KillProcesses = ["CorelCAD", "corelcad"],
        KillPatterns = ["CorelCAD"],
        Services = ["CorelCAD"],
        ScheduledTasks = ["CorelCAD"],
        FilePathTemplates = [],
        FixedFilePaths =
        [
            @"%ProgramFiles%\Corel",
            @"%ProgramFiles(x86)%\Corel",
            @"%ProgramData%\Corel",
            @"%AppData%\Corel",
            @"%LocalAppData%\Corel",
        ],
        RegistryPathTemplates = [],
        FixedRegistryPaths =
        [
            @"SOFTWARE\Corel",
            @"SOFTWARE\WOW6432Node\Corel",
        ],
        InstallerKeywords = ["CorelCAD", "Corel"],
        ComServerKeywords = ["CorelCAD"],
        EnvPathKeywords = ["Corel"],
        FontKeywords = [],
        FileAssociations = [],
    };

    // ================================================================
    //  纬地
    // ================================================================
    private static VendorDef CreateWeidi() => new()
    {
        Name = "纬地",
        Icon = "🛣️",
        ScanKeywords = ["纬地", "HintCAD", "纬地道路", "纬地三维道路", "纬地公路"],
        KillProcesses = ["HintCAD", "hintcad", "Weidi"],
        KillPatterns = ["Hint", "纬地"],
        Services = [],
        ScheduledTasks = [],
        FilePathTemplates = [],
        FixedFilePaths =
        [
            @"%ProgramFiles%\纬地",
            @"%ProgramFiles%\Hint",
            @"%ProgramData%\纬地",
            @"%AppData%\纬地",
        ],
        RegistryPathTemplates = [],
        FixedRegistryPaths =
        [
            @"SOFTWARE\纬地",
            @"SOFTWARE\Hint",
            @"SOFTWARE\WOW6432Node\纬地",
        ],
        InstallerKeywords = ["纬地", "HintCAD"],
        ComServerKeywords = [],
        EnvPathKeywords = ["纬地", "Hint"],
        FontKeywords = [],
        FileAssociations = [],
    };

    // ================================================================
    //  鸿业
    // ================================================================
    private static VendorDef CreateHongye() => new()
    {
        Name = "鸿业",
        Icon = "🏗️",
        ScanKeywords = ["鸿业", "鸿业市政", "鸿业道路", "鸿业给排水", "鸿业暖通", "鸿业建筑", "Hongye"],
        KillProcesses = ["Hongye", "hongye", "鸿业"],
        KillPatterns = ["鸿业", "Hongye"],
        Services = ["鸿业", "Hongye"],
        ScheduledTasks = ["鸿业"],
        FilePathTemplates = [],
        FixedFilePaths =
        [
            @"%ProgramFiles%\鸿业",
            @"%ProgramFiles%\Hongye",
            @"%ProgramData%\鸿业",
            @"%AppData%\鸿业",
        ],
        RegistryPathTemplates = [],
        FixedRegistryPaths =
        [
            @"SOFTWARE\鸿业",
            @"SOFTWARE\Hongye",
            @"SOFTWARE\WOW6432Node\鸿业",
        ],
        InstallerKeywords = ["鸿业", "Hongye"],
        ComServerKeywords = [],
        EnvPathKeywords = ["鸿业", "Hongye"],
        FontKeywords = [],
        FileAssociations = [],
    };

    // ================================================================
    //  富怡
    // ================================================================
    private static VendorDef CreateRichpeace() => new()
    {
        Name = "富怡",
        Icon = "👗",
        ScanKeywords = ["富怡", "Richpeace", "富怡服装", "富怡制版", "富怡排料"],
        KillProcesses = ["Richpeace", "richpeace", "富怡"],
        KillPatterns = ["Richpeace", "富怡"],
        Services = [],
        ScheduledTasks = [],
        FilePathTemplates = [],
        FixedFilePaths =
        [
            @"%ProgramFiles%\富怡",
            @"%ProgramFiles%\Richpeace",
            @"%ProgramData%\富怡",
            @"%AppData%\富怡",
        ],
        RegistryPathTemplates = [],
        FixedRegistryPaths =
        [
            @"SOFTWARE\富怡",
            @"SOFTWARE\Richpeace",
        ],
        InstallerKeywords = ["富怡", "Richpeace"],
        ComServerKeywords = [],
        EnvPathKeywords = ["富怡", "Richpeace"],
        FontKeywords = [],
        FileAssociations = [],
    };

    // ================================================================
    //  Gerber
    // ================================================================
    private static VendorDef CreateGerber() => new()
    {
        Name = "Gerber",
        Icon = "✂️",
        ScanKeywords = ["Gerber", "AccuMark", "AccuNest", "Vidya", "YuniquePLM", "Gerber Technology", "格柏"],
        KillProcesses = ["AccuMark", "AccuNest", "Gerber", "Vidya"],
        KillPatterns = ["Gerber", "AccuMark", "AccuNest"],
        Services = ["Gerber"],
        ScheduledTasks = ["Gerber"],
        FilePathTemplates = [],
        FixedFilePaths =
        [
            @"%ProgramFiles%\Gerber Technology",
            @"%ProgramFiles%\Gerber",
            @"%ProgramData%\Gerber Technology",
            @"%AppData%\Gerber Technology",
            @"%LocalAppData%\Gerber Technology",
        ],
        RegistryPathTemplates = [],
        FixedRegistryPaths =
        [
            @"SOFTWARE\Gerber Technology",
            @"SOFTWARE\Gerber",
            @"SOFTWARE\WOW6432Node\Gerber Technology",
        ],
        InstallerKeywords = ["Gerber", "AccuMark", "格柏"],
        ComServerKeywords = [],
        EnvPathKeywords = ["Gerber"],
        FontKeywords = [],
        FileAssociations = [],
    };

    // ================================================================
    //  立创EDA
    // ================================================================
    private static VendorDef CreateLCEDA() => new()
    {
        Name = "立创EDA",
        Icon = "🔌",
        ScanKeywords = ["立创EDA", "LCEDA", "EasyEDA", "嘉立创", "LCEDA Pro"],
        KillProcesses = ["EasyEDA", "easyeda", "LCEDA", "lceda"],
        KillPatterns = ["EasyEDA", "LCEDA", "立创"],
        Services = [],
        ScheduledTasks = [],
        FilePathTemplates = [],
        FixedFilePaths =
        [
            @"%ProgramFiles%\EasyEDA",
            @"%ProgramFiles%\LCEDA",
            @"%ProgramFiles%\立创EDA",
            @"%LocalAppData%\EasyEDA",
            @"%AppData%\EasyEDA",
        ],
        RegistryPathTemplates = [],
        FixedRegistryPaths =
        [
            @"SOFTWARE\EasyEDA",
            @"SOFTWARE\LCEDA",
        ],
        InstallerKeywords = ["立创EDA", "LCEDA", "EasyEDA"],
        ComServerKeywords = [],
        EnvPathKeywords = ["EasyEDA", "LCEDA"],
        FontKeywords = [],
        FileAssociations = [],
    };
}
