# VisionMotionPlatform · 多轴视觉引导平台

把相机画面中的物料中心转换为机械坐标，让 XYZ 平台依次吸取物料，送到指定位置。项目用 C# 将工业相机、HALCON 视觉算法、雷赛运动控制卡和真空输出集成在同一个 WinForms 上位机中。

**技术栈**　C# / .NET Framework 4.8 · WinForms · SunnyUI · HALCON 19.11 · 海康 MVS · 雷赛 DMC5400

[抓取流程](#抓取流程) · [九点标定](#九点标定) · [圆形循迹](#圆形循迹) · [源码导航](#源码导航) · [构建与依赖](#构建与依赖) · [常见问题](#常见问题)

> **设备提示**　程序启动后会初始化运动卡，并写入伺服使能和 ERC 信号。只看代码或验证编译时，请使用“生成解决方案”，不要直接启动调试。仓库不包含仿真设备、现场标定结果或厂商运行库。

## 抓取流程

以同一张作业图中有多个物料为例。上方窗口连续显示相机画面，下方窗口保留点击“拍照抓图”时的图像。调节阈值时可以反复对比同一批目标，实时画面中的变化不会替换这张作业图。

```mermaid
flowchart TD
    A[运动到基准位置] --> B[拍照抓图]
    B --> C{选择定位方式}
    C -->|Blob 分析| D[调整阈值和面积范围，预览区域]
    C -->|模板匹配| E[输入物料种类数，创建或复用模板]
    E --> F[手动点击查找模板]
    D --> G[识别目标]
    F --> G
    H[九点标定矩阵] --> I[像素坐标转换为机械坐标]
    G --> I
    I --> J[叠加 X 和 Y 偏移，生成抓取点列表]
    J --> K[逐点吸取，移到固定放料位并释放]
```

### 如何选择定位方式

| | Blob 分析 | 形状模板匹配 |
| --- | --- | --- |
| 适用场景 | 物料与背景明暗差异明显，能按面积分离 | 希望根据轮廓区分不同形状，或工件存在平面旋转 |
| 调整参数 | 黑白极性、均值滤波、动态阈值、面积上下限 | 模板对比度、产品对比度、最小分数、贪婪度、遮盖度 |
| 查看结果 | 拖动滑块，在作业图上预览筛选区域 | 输入物料种类数，点击“查找模板”查看轮廓、中心和模板编号 |
| 生成抓取点 | 点击“识别目标”执行分析并转换坐标 | 点击“识别目标”转换本次查找得到的中心坐标 |

- **拍照与查找分开**。重新拍照会清除旧坐标和叠加轮廓，显示新抓取的原图。更换物料时可以直接在清晰的原图上重新框选。
- **模板数量与目标数量分开**。“共有几种物料”用于指定建模种类数。一次查找可以返回多个目标。勾选 `Auto` 时由算法确定对比度，手动对比度控件保持禁用。
- **建模会用到区域分割**。模板分支在圈选区域内使用均值、动态阈值、极性和面积参数提取候选区域，再建立形状模型。正常查找直接调用 `FindShapeModels`，无需先执行 Blob 识别。
- **预览与执行分开**。预览时仅显示图像结果。识别阶段会检查行列数量、标定矩阵和转换后的数值，整批有效后才写入抓取列表。重新识别会更新列表。

### 抓取与摆放

[MainForm.cs](VisionMotionPlatform/MainForm.cs) 中的 `PickProducts()` 按列表顺序处理目标。Z 轴先到预设高度，XY 直线插补到物料上方，Z 轴下降后切换 OUT4 吸取。抬升后移动到放料位，下降、释放、再次抬升，然后处理下一个目标。

单轴动作使用 `WaitAxisStop`，XY 插补使用 `WaitLineStop(0)` 等待 0 号坐标系。当前所有目标共用 `placeX`、`placeY` 放料位。模板编号可用于显示，抓取流程尚未按物料种类分配不同料仓，也未将匹配角度用于旋转轴纠偏。

## 九点标定

在“手眼标定”页抓取标定板图像，提取并排序九个圆点。将每个点的像素行列与相同编号的机械 X、Y 坐标配对，使用 `VectorToHomMat2d` 求解平面仿射矩阵。像素点和机械点均可通过 INI 文件保存、读回。

本项目在标定与使用时都按 **Row、Column** 的顺序传入像素坐标。阅读 `GetProductPoints()` 时可以用下面的公式核对坐标顺序。

```text
机械 X = a × Row + b × Column + c
机械 Y = d × Row + e × Column + f

抓取 X = 机械 X + X 轴偏移量
抓取 Y = 机械 Y + Y 轴偏移量
```

偏移量在点击“识别目标”时加入。修改偏移量后要重新识别。标定针对当前相机与作业平面的相对位置，相机位置、分辨率或作业平面高度变化后需要重新验证映射。

## 圆形循迹

“循迹行走”页的“加载图像”从实时画面抓取一帧。操作者在作业图上圈选感兴趣区域，`GetCircleContour()` 在区域内做动态阈值分割、连通域筛选、凸包处理和 XLD 轮廓提取，再用 `FitCircleContourXld` 拟合单个圆。

程序分别转换**圆心**和**圆周起点**的像素坐标。圆周起点取自同一行、向右偏移一个像素半径的位置。`DrawCircle()` 先移动到起点，再用 `dmc_arc_move_center_unit` 执行一圈 XY 圆心插补。当前流程支持单圆轨迹，未实现任意曲线跟随。

## 运动控制与 I/O

| 模块 | 实现 |
| --- | --- |
| 手动控制 | X、Y、Z 与旋转轴点动，按勾选的 XYZ 轴回原，记录九个机械位置 |
| 运动测试 | 直线插补、绝对定位、在线变速与在线变位。后三项按勾选轴逐轴下发同一输入值 |
| 运动状态 | 检查 0 号插补坐标系和各单轴，运动中为绿色，停止为红色，状态读取异常时显示灰色 |
| 专用信号 | 显示正负限位、原点、报警、就绪、到位、伺服使能及 ERC 等状态 |
| 通用 I/O | 监视 16 路输入和 16 路输出，蓝色为高电平，红色为低电平。单击输出指示块会实际切换输出，输入只读 |

坐标零点、原点传感器信号和回原流程是三个不同概念。“运动到基准位置”下发 XYZ 坐标 `(0, 0, 0)`，回原按钮调用 `BackHome()`，I/O 页的 ORG 显示当前原点信号。

## 源码导航

| 文件 | 建议从这些入口阅读 |
| --- | --- |
| [MainForm.cs](VisionMotionPlatform/MainForm.cs) | `MainForm_Load` 初始化，`CaptureImage` 抓图，`btn_Recognize_Click` 识别，`PickProducts` 执行取放 |
| [HKServerHelper.cs](VisionMotionPlatform/Helper/HKServerHelper.cs) | 相机枚举、打开设备、连续取流、像素格式转换和资源释放 |
| [HalconHelper.cs](VisionMotionPlatform/Helper/HalconHelper.cs) | 九点提取、Blob 分析、创建形状模板和多模板查找 |
| [BaseMotion.cs](VisionMotionPlatform/Motion/BaseMotion.cs) | 运动卡抽象接口，定义点动、定位、回原、插补、等待和 I/O 操作 |
| [DMC5400Motion.cs](VisionMotionPlatform/Motion/DMC5400Motion.cs) | 雷赛控制卡实现，封装状态查询、运动指令和返回值 |
| [LTDMC.cs](VisionMotionPlatform/LTDMC.cs) | 通过 P/Invoke 声明原生控制卡函数 |
| [MotionConfig.cs](VisionMotionPlatform/Config/MotionConfig.cs) | 速度、加减速时间、回原方向、回原模式与脉冲当量 |
| [ApiResult.cs](VisionMotionPlatform/Helper/ApiResult.cs) | 封装调用结果、数据和错误消息 |

## 构建与依赖

建议使用 Windows x64、Visual Studio 2022、.NET 桌面开发工作负载和 .NET Framework 4.8 开发包。[项目文件](VisionMotionPlatform/VisionMotionPlatform.csproj) 的解决方案配置为 `Debug | Any CPU`，该配置下项目实际目标为 `x64`。

| 依赖 | 版本与准备方式 |
| --- | --- |
| SunnyUI、SunnyUI.Common | 通过 [packages.config](VisionMotionPlatform/packages.config) 还原 3.9.9 |
| HALCON | 本机引用 `halcondotnet.dll` 19.11.0.0。需要匹配的原生运行库和有效授权 |
| 海康 MVS | 本机编译使用 `MvCameraControl.Net.dll` 4.5.0.2。项目文件保留 3.4.0.1 的旧引用信息，源码使用 `SDKSystem` 等接口，建议按本机验证版本重新指定引用 |
| DotNetBar | `DevComponents.DotNetBar2.dll` 和 `DevComponents.DotNetBar.Design.dll` 14.1.0.37 |
| 雷赛 DMC5400 | 需要与板卡及进程位数对应的驱动和 `LTDMC.dll` |

1. 克隆仓库，打开 [VisionMotionPlatform.sln](VisionMotionPlatform.sln)，在解决方案上选择“还原 NuGet 程序包”。
2. 从各自的 SDK 或授权安装目录准备上述托管程序集。工程默认在 `VisionMotionPlatform/bin/Debug/` 查找 HALCON、海康和两个 DotNetBar DLL，也可以在 VS 的“引用”中重新指定本机路径。
3. 工程将 `VisionMotionPlatform/LTDMC.dll` 列为内容文件。自行补齐该文件，并确认生成后的 EXE 目录中也有对应的原生库。检查其他原生依赖及运行库的位数。
4. 选择 Debug 配置并生成解决方案。仓库仅提供源码与界面资源，NuGet 还原不会安装上述厂商 SDK。

### 现场配置与数据

| 位置 | 用途 |
| --- | --- |
| `NinePintResult.tup` | EXE 同目录下的九点仿射矩阵，文件名沿用源码拼写 |
| `ShapeModel/*.shm` | EXE 同目录下的形状模板，查找时会读取模板目录 |
| `*.ini` | 操作者选择路径保存的机械点和像素点 |
| `HKServerHelper.cs` | 默认 `isSDK = true`，使用枚举列表中的第一台相机。备用 HALCON GigEVision2 分支已移除现场强制 IP 参数，使用前核对设备名 `Up_Cam` |
| `MainForm.cs` | `grabSafeZ`、`grabDownZ`、`placeX`、`placeY` 和抓取输出 OUT4 均与具体设备有关 |

现场图像、标定文件、模板、DLL 和许可证均未随仓库发布。源码内保留开发机的运动参数和点位常量。接入真实设备前需核对各轴方向、脉冲当量、限位、行程、取放高度、输出极性及独立急停回路。当前取放逻辑以输出切换和延时控制吸放，未检测真空是否建立。

## 常见问题

| 现象 | 优先检查 |
| --- | --- |
| 打开窗体设计器时找不到 `Sunny.UI.UIForm` | 检查 NuGet 还原结果与 DotNetBar 引用，先生成项目再打开设计器 |
| 程序启动后没有相机画面 | `MainForm_Load` 在轴卡初始化失败时会提前返回。先检查轴卡初始化结果，再检查相机枚举、占用情况和 SDK 版本 |
| HALCON 加载失败或算子报错 | 在 VS“模块”窗口核对实际加载的 `halcondotnet.dll` 与 `halcon.dll` 的版本、路径和位数 |
| 模板控件显示灰色 | 选中“模板匹配”，在物料种类框输入正整数。若只剩两个对比度滑块禁用，检查 `Auto` |
| 能看到轮廓但没有抓取坐标 | 确认已点击“识别目标”，再核对标定矩阵路径、标定点编号顺序和偏移量 |
