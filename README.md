# CAD 万能卸载工具 Pro v3.0

支持 **31 个 CAD 厂商** 的万能卸载与深度清理工具，实现完美卸载无残留。

## 支持的 CAD 软件（31 个厂商）

### 国外通用二维 CAD
| 厂商 | 产品 |
|------|------|
| 🅰️ **Autodesk** | AutoCAD, Fusion 360, Civil 3D, Map 3D, Raster Design, Mechanical, Electrical, Plant 3D, Architecture, MEP, Revit, Inventor, 3ds Max, Maya, Navisworks, Vault, ReCap 等 |

### 国产二维 CAD（兼容 DWG）
| 厂商 | 产品 |
|------|------|
| 🟠 **中望 ZWCAD** | ZWCAD, ZWCAD Mechanical, ZWCAD Architecture, ZW3D |
| 🟡 **浩辰 GstarCAD** | GstarCAD, 浩辰建筑/电气/暖通 |
| 📐 **CAXA（数码大方）** | CAXA 电子图板, CAXA 3D 实体设计, CAXA CAD/CAM/CAPP/PLM |

### 国际主流三维机械 CAD
| 厂商 | 产品 |
|------|------|
| 🔷 **SolidWorks（达索）** | SolidWorks, eDrawings, SolidWorks PDM/Visualize/Composer/Simulation |
| 🔶 **CATIA（达索）** | CATIA V5/V6, 3DEXPERIENCE |
| 🟢 **Siemens NX** | NX 10 ~ NX 2406, Teamcenter, Tecnomatix |
| 🔵 **Solid Edge（西门子）** | Solid Edge 全系列 |
| 🔴 **PTC Creo** | Creo Parametric, Windchill, Mathcad, Pro/ENGINEER |
| 🟣 **BricsCAD** | BricsCAD BIM, BricsCAD Mechanical |

### 建筑/BIM 类
| 厂商 | 产品 |
|------|------|
| 🏛️ **ArchiCAD（Graphisoft）** | ArchiCAD, BIMx |
| 📐 **Vectorworks（Nemetschek）** | Vectorworks Designer/Architect |
| 🏗️ **Allplan（Nemetschek）** | Allplan BIM |
| ✏️ **SketchUp（Trimble）** | SketchUp Pro, LayOut, Style Builder |
| 🟤 **Bentley** | MicroStation, OpenRoads, OpenBridge, STAAD, PLAXIS |

### 特色曲面/细分 CAD
| 厂商 | 产品 |
|------|------|
| 🦏 **Rhinoceros（Rhino 犀牛）** | Rhino 7/8, Grasshopper 参数化插件 |

### 仿真/EDA/专业领域
| 厂商 | 产品 |
|------|------|
| 🔬 **ANSYS** | Mechanical, Fluent, CFX, Maxwell, HFSS, Discovery |
| ⚡ **Altium Designer** | Altium Designer, Altium 365 |
| 🔧 **Cadence** | OrCAD, Allegro, Virtuoso |
| 🔮 **Synopsys** | Design Compiler, VCS, Verdi, PrimeTime |
| 🔌 **Mentor Graphics** | PADS, Xpedition, HyperLynx, ModelSim, Calibre |
| 📏 **DraftSight** | DraftSight |

### 国产专业 CAD
| 厂商 | 产品 |
|------|------|
| 🛣️ **纬地** | 纬地道路/三维道路/公路 |
| 🏗️ **鸿业** | 鸿业市政/道路/给排水/暖通/建筑 |
| 👗 **富怡** | 富怡服装/制版/排料 |
| ✂️ **Gerber（格柏）** | AccuMark, AccuNest, Vidya, YuniquePLM |
| 🔌 **立创EDA** | 立创EDA, EasyEDA |

### 开源免费 CAD
| 厂商 | 产品 |
|------|------|
| 🆓 **FreeCAD** | FreeCAD |
| 📜 **LibreCAD** | LibreCAD |

### 其他商业 CAD
| 厂商 | 产品 |
|------|------|
| 🏎️ **TurboCAD（IMSI）** | TurboCAD |
| 💎 **CorelCAD** | CorelCAD |

## v3.0 新增功能

- **版本感知** — 自动检测产品版本号，针对性清理版本专属路径
- **字体清理** — 清理 CAD 安装的字体文件和注册表
- **防火墙规则清理** — 删除 CAD 添加的防火墙规则
- **Shell 扩展清理** — 清理右键菜单扩展
- **文件关联清理** — 清理 .dwg/.dxf/.sldprt 等文件关联
- **类型库清理** — 清理 COM 类型库注册
- **启动项清理** — 删除 CAD 自启动项
- **Windows Error Reporting 清理** — 删除 WER 记录
- **AutoPlay 清理** — 删除 AutoPlay handler
- **缩略图缓存清理** — 清理缩略图缓存
- **重试机制** — 被锁定的文件/注册表自动重试 3 次
- **清理统计** — 显示删除的文件/目录/注册表/服务/任务数量
- **进程树终止** — 更彻底的进程终止

## 使用方法

1. **右键** `CAD万能卸载工具.exe` → **以管理员身份运行**
2. 点击「🔍 扫描已安装产品」
3. 勾选要卸载的产品（默认全选，按厂商分组）
4. 点击「🗑 一键卸载并清理」
5. 等待完成，建议重启计算机

## 系统要求

- Windows 10/11 (x64)
- 无需安装 .NET 运行时（已自包含）

## 编译

```bash
dotnet publish -c Release --self-contained true -r win-x64 -p:PublishSingleFile=true
```
