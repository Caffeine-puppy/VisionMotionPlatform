# VisionMotionPlatform · 多轴视觉引导平台

这是一套用 C# 开发的工业视觉与运动控制上位机。它把相机图像中的像素位置换算成运动平台上的机械坐标，用同一份九点标定结果完成两类任务。

- **多目标抓取摆放**　从一张作业图中定位多个物料，按识别结果依次控制 XY 定位、Z 轴升降和真空吸放。当前批次共用一个放料位。
- **单圆循迹**　在选定区域中拟合一个圆，把圆心和圆周起点转换为机械坐标，由 XY 两轴完成整圆插补。

**技术栈**　C# / .NET Framework 4.8 · WinForms · SunnyUI · HALCON 19.11 · 海康 MVS · 雷赛 DMC5400

[系统结构](#系统结构) · [抓取流程](#抓取流程) · [九点标定](#九点标定) · [圆形循迹](#圆形循迹) · [运动与信号](#运动与信号) · [源码导航](#源码导航) · [构建与依赖](#构建与依赖) · [常见问题](#常见问题)

> **设备提示**　程序启动后会初始化运动卡，并写入伺服使能和 ERC 信号。只看代码或验证编译时，请使用“生成解决方案”，不要直接启动调试。仓库不包含仿真设备、现场标定结果或厂商运行库。

## 系统结构

主窗体负责组织操作步骤。相机模块提供图像，视觉模块返回像素坐标，标定矩阵负责坐标转换。运动模块接收转换后的机械坐标并向控制卡下发指令。

```mermaid
flowchart LR
    A[海康工业相机] --> B[实时帧]
    B --> C[作业图像副本]
    C --> D[九点提取]
    C --> E[物料定位]
    C --> F[圆轮廓拟合]
    G[机械示教点] --> H[平面仿射矩阵]
    D --> H
    H --> I[坐标转换]
    E --> I
    F --> I
    I --> J[抓取点列表]
    I --> K[圆心和起点]
    J --> L[雷赛 DMC5400]
    K --> L
    L --> M[运动轴与真空输出]
```

### 从相机到作业图像

| 环节 | 代码如何处理 | 在界面上看到的结果 |
| --- | --- | --- |
| 打开设备 | [初始化主窗体](VisionMotionPlatform/MainForm.cs#L85) 先检查轴卡，成功后初始化图像窗口和相机。默认由海康 SDK 打开枚举到的第一台设备 | 轴卡初始化失败时，后续相机初始化也会跳过 |
| 连续取流 | [相机采集](VisionMotionPlatform/Helper/HKServerHelper.cs#L206) 获取图像缓冲区，根据像素格式创建 HALCON 图像，然后归还 SDK 缓冲区 | 上方窗口连续刷新 |
| 保存最新帧 | [采集循环](VisionMotionPlatform/MainForm.cs#L227) 在 `liveImageLock` 内释放上一帧并替换 `liveImage` | 采集失败时清空缓存，避免下次抓取过期帧 |
| 固定作业图 | [CaptureImage](VisionMotionPlatform/MainForm.cs#L627) 在同一把锁内调用 `CopyImage`，取得副本后才替换当前页的作业图 | 点击抓图取得最近一帧，后续相机画面变化不会改写这张照片 |

三个页面共用下方显示窗口，各自保留独立的图像对象。手眼标定使用 `newImage`，多产品定位抓取使用 `productImage`，循迹行走使用 `followImage`。重新显示原图会清掉窗口里的轮廓和编号，磁盘上的形状模板仍然保留。

## 抓取流程

例如，画面中有 3 个同种垫片。在模板匹配模式下，“共有几种物料”填 **1**，为这种垫片建立一个模板。如果查找返回 3 个有效中心，“识别目标”就会生成 3 组机械坐标。物料种类数、匹配到的实例数和放料位数量分别由不同逻辑决定。

```mermaid
flowchart TD
    A[运动到基准位置] --> B[拍照抓图]
    B --> C{选择定位方式}
    C -->|Blob 分析| D[设置极性、阈值和面积范围]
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
| 查看结果 | 调参后点击“识别目标”，查看筛选区域 | 输入物料种类数，点击“查找模板”查看轮廓、中心和模板编号 |
| 生成抓取点 | 点击“识别目标”执行分析并转换坐标 | 点击“识别目标”转换本次查找得到的中心坐标 |

### Blob 分析如何取点

[ToolBox_BlobCourse](VisionMotionPlatform/Helper/HalconHelper.cs#L296) 先用均值图作为局部亮度参考，再按黑白极性做动态阈值分割。它将相连像素划分为独立区域，按面积筛选，对保留区域求凸包并按行排序，最后调用 `SmallestRectangle2` 取得最小外接矩形的中心和方向。

| 参数 | 对处理结果的影响 |
| --- | --- |
| 黑 / 白 | 黑对应 `dark`，提取比局部背景暗的区域。白对应 `light`，提取较亮区域 |
| 均值滤波 | 决定局部参考区域大小。`GetBlobMeanSize()` 会按图像短边限制窗口，并将偶数调整为奇数 |
| 动态阈值 | 决定目标和局部均值需要相差多少灰度。过低时容易保留背景纹理，过高时目标可能断裂 |
| 面积下限 / 上限 | 按连通区域的像素面积筛选。两件物料若在分割后连在一起，可能只产生一个候选区域 |

**定位中心的含义**　Blob 取外接矩形中心，九点标定取区域重心。对于有缺口或形状不对称的物料，外接矩形中心可能落在空隙里，需单独核对吸取位置。

### 模板如何创建、查找和复用

1. **创建模板**。选择“模板匹配”并填写正整数。按物料种类圈选感兴趣区域（ROI）。[建模函数](VisionMotionPlatform/Helper/HalconHelper.cs#L487) 复用均值滤波、动态阈值、面积和极性参数进行局部分割。候选区域圆度低于 0.85 时，代码还会估计方向并旋转图像，再调用 `CreateShapeModel`。勾选 `Auto` 时两个手动对比度滑块保持禁用。
2. **复用模板**。创建成功后，程序在内存保留模型句柄，并将模型写入 `ShapeModel/`。[LoadProductModels](VisionMotionPlatform/MainForm.cs#L1331) 优先使用当前内存中的模型。内存为空时会读取目录下的全部 `.shm` 文件，输入框中的数量不会限制读入文件数。
3. **查找模板**。点击“查找模板”才对整张作业图执行 [FindShapeModels](VisionMotionPlatform/Helper/HalconHelper.cs#L893)。界面将最小分数、遮盖度和贪婪度的滑块数值除以 100 后传入算法。窗口显示匹配轮廓、中心和模板编号，程序缓存行列坐标。
4. **识别目标**。模板分支读取已经缓存的 `templateRows`、`templateColumns`，再执行坐标转换。调整匹配参数后需重新点击“查找模板”，否则“识别目标”仍可能使用上一次的匹配结果。

创建模板和查找模板使用不同的处理步骤。建模时需要从圈选区域中分离目标，查找已有模板时直接调用形状匹配，无需先运行 Blob 识别。

### 哪些操作会改变当前结果

| 操作 | 作业图像与抓取坐标 |
| --- | --- |
| 重新拍照 | 清除旧坐标和模板查找结果，成功后显示没有轮廓叠加的新原图 |
| 切换定位模式 | 保留本次照片，清除旧结果，重新显示原图 |
| 拖动 Blob 滑块 | 更新参数并清空旧抓取点。当前公开版的 [PreviewTimer_Tick](VisionMotionPlatform/MainForm.cs#L1234) 仍为空，实际分析由“识别目标”触发 |
| 点击“查找模板” | 清除之前的结果，匹配成功后只缓存像素坐标 |
| 点击“识别目标” | 重新生成机械坐标，重复点击不会一直追加同一批点 |
| 退出抓取流程 | [按钮事件的 finally 块](VisionMotionPlatform/MainForm.cs#L1590) 清空点列表、释放本次作业图并恢复定位控件。下一批需要重新抓图 |

### 抓取与摆放

[PickProducts](VisionMotionPlatform/MainForm.cs#L1599) 将当前列表中的第一组 X、Y 作为本次目标。下面展示一个正常批次的执行顺序。

```mermaid
sequenceDiagram
    participant UI as 主窗体
    participant Z as Z 轴
    participant XY as XY 插补坐标系
    participant IO as 真空输出 OUT4
    UI->>Z: 到预设高度 grabSafeZ
    Z-->>UI: 等待单轴停止
    loop 每个识别目标
        UI->>XY: 直线插补到物料上方
        XY-->>UI: 等待坐标系停止
        UI->>Z: 到取料高度 grabDownZ
        UI->>IO: 吸取并延时 100 ms
        UI->>Z: 回到 grabSafeZ
        UI->>XY: 直线插补到固定放料位
        XY-->>UI: 等待坐标系停止
        UI->>Z: 到放料高度 grabDownZ
        UI->>IO: 释放并延时 100 ms
        UI->>Z: 回到 grabSafeZ
        UI->>UI: 移除已处理的坐标
    end
    UI->>UI: 调用回原、等待和清零
```

每次 Z 轴定位后，程序调用 `WaitAxisStop`。XY 插补则使用 `WaitLineStop(0)`。取料和放料共用一个 `grabDownZ`，放料位置由 `placeX`、`placeY` 指定。当前程序没有根据模板编号分仓，也没有把匹配角度传给旋转轴。

## 九点标定

手眼标定页建立的是**图像平面到机械 XY 平面**的映射。它解决了“目标在照片的第几行、第几列，平台应该对应哪个 X、Y”的问题。Z 轴高度仍由程序中的工艺参数给定。

| 阶段 | 处理方法 | 核对重点 |
| --- | --- | --- |
| 筛选标定点 | [GetSelectedRegions](VisionMotionPlatform/Helper/HalconHelper.cs#L31) 提取暗区域，联合筛选面积和圆度，圆度范围为 0.7～1.0 | 手眼标定页的红色区域应覆盖标定点，避免把边框或背景当成点 |
| 排序与取中心 | [ToolBox_NinePointCalibration](VisionMotionPlatform/Helper/HalconHelper.cs#L96) 对区域求凸包、按行排序，再用 `AreaCenter` 求重心 | 数量必须为 9，图像标号为 1～9 |
| 配对机械点 | [记录位置事件](VisionMotionPlatform/MainForm.cs#L806) 根据按钮的 `Tag` 把当前机械 X、Y 填到对应位置 | 控件索引为 0～8。图中第 1 点对应索引 0，第 9 点对应索引 8 |
| 计算与保存 | [开始标定](VisionMotionPlatform/MainForm.cs#L829) 通过 `VectorToHomMat2d` 求六参数矩阵，[保存标定结果](VisionMotionPlatform/MainForm.cs#L887) 将矩阵写入文件 | 像素点、机械点的 INI 文件用于保留原始点对，运行时读取的矩阵为 `NinePintResult.tup` |

图像编号与控件索引的对应关系如下。实际物理位置以标定图中显示的编号为准。

```text
画面标号          控件索引
1   2   3        0   1   2
4   5   6        3   4   5
7   8   9        6   7   8
```

本项目在标定与使用时都按 **Row、Column** 的顺序传入像素坐标。阅读 `GetProductPoints()` 时可以用下面的公式核对坐标顺序。

```text
机械 X = a × Row + b × Column + c
机械 Y = d × Row + e × Column + f

抓取 X = 机械 X + X 轴偏移量
抓取 Y = 机械 Y + Y 轴偏移量
```

偏移量在点击“识别目标”时加入。修改偏移量后要重新识别。标定针对当前相机与作业平面的相对位置，相机位置、分辨率或作业平面高度变化后需要重新验证映射。

### 如何核对标定效果

“标定成功”表示程序已经算出矩阵。若要评估位置精度，可以另外选取没有参与求解的检查点，对比其转换结果与独立测得的机械坐标。

```text
ΔX = 转换得到的 X − 检查点实际 X
ΔY = 转换得到的 Y − 检查点实际 Y
平面误差 = √(ΔX² + ΔY²)
```

各处偏差大小和方向近似一致时，可优先核对工具中心偏移。若偏差随视野位置明显变化，应检查九点配对、拍照位置和作业平面。此处给出的是验证方法，仓库尚未提供实测精度数据。

## 圆形循迹

**当前支持在一张图上提取一个圆，沿该圆运动一整圈。** 鼠标圈选的区域只限定算法去哪里找目标。即使圈选区域是矩形，运动控制卡收到的仍是圆心与圆周起点。

### 从轮廓到轨迹

| 步骤 | 源码入口 | 处理结果 |
| --- | --- | --- |
| 1. 加载图像 | [btn_LoadImage_Click](VisionMotionPlatform/MainForm.cs#L1706) | 从实时帧复制到 `followImage`，重置 `circleReady` |
| 2. 选择区域 | [DrawRegion 和 ReduceDomain](VisionMotionPlatform/MainForm.cs#L1809) | 将选定区域作为后续分割的处理范围 |
| 3. 分离目标 | [局部阈值与连通域](VisionMotionPlatform/MainForm.cs#L1817) | 当前使用 200 × 200 像素的均值窗口、阈值偏移 20、暗目标模式。这组参数独立于抓取页的 Blob 滑块 |
| 4. 提取边界 | [凸包与 XLD 轮廓](VisionMotionPlatform/MainForm.cs#L1827) | 选取大面积区域，求凸包并提取边界。轮廓数量必须为 1 |
| 5. 拟合圆 | [FitCircleContourXld](VisionMotionPlatform/MainForm.cs#L1843) | 以 `atukey` 方法求圆心和半径，检查返回数量及半径。红线表示拟合圆，黄色十字表示圆心 |
| 6. 换算坐标 | [两次 AffineTransPoint2d](VisionMotionPlatform/MainForm.cs#L1874) | 分别转换圆心和圆周上一点。两点不重合且转换通过后，将 `circleReady` 置为真 |
| 7. 自动绘制 | [DrawCircle](VisionMotionPlatform/MainForm.cs#L1972) | XY 先直线到圆周起点，Z 到 `grabDownZ`，再用 0 号坐标系下发整圆插补。等待完成后进入回原流程 |

### 为什么只转换两个点

假设图像中的圆心是第 240 行、第 320 列，半径为 50 像素。代码沿图像列增加的方向取圆周起点。下图为计算示例，数值仅用于说明坐标关系。

```text
                  列增加方向 →
圆心 C (240, 320) ●────────────● S (240, 370) 圆周起点
                      50 px

C 经标定转换 → (circleCenterX, circleCenterY)
S 经标定转换 → (startX, startY)

机械圆半径 = √((startX − circleCenterX)² + (startY − circleCenterY)²)
```

程序把起点和圆心交给 [dmc_arc_move_center_unit](VisionMotionPlatform/MainForm.cs#L2017)。发出圆弧指令时，XY 已在起点，终点也填同一坐标，圈数为 1。这样避免了直接把像素半径当成机械距离。抓取页的 X、Y 偏移量只在 `GetProductPoints()` 中应用，循迹分支直接使用标定后的坐标。

**两处需要区分的限制**

- 只有一条轮廓、拟合半径大于零，仍不足以说明工件确实是圆。当前代码没有用拟合残差剔除非圆目标。对矩形或缺口工件，算法也可能画出一个拟合圆。
- 如果标定矩阵在两个方向的缩放比例不同，或包含剪切，图像圆映射到机械平面后可能成为椭圆。控制卡仍会按转换后的圆心和起点走圆，不能保证整圈都与原边界重合。

<details>
<summary>若要扩展到矩形、折线或不规则轮廓，需要改哪些环节？</summary>

下表是后续扩展思路，当前版本只实现了第一行。

| 轨迹类型 | 视觉侧需要保留的数据 | 运动侧需要的轨迹 |
| --- | --- | --- |
| 整圆 | 圆心、圆周起点 | 一圈圆心插补 |
| 矩形、多边形 | 顺序一致的顶点，首尾闭合 | 相邻顶点之间的连续直线段 |
| 直线与圆弧混合 | 轮廓分段、各段端点及圆弧几何参数 | 顺序衔接的直线段和圆弧段 |
| 带凹槽的不规则外形 | 保留原始有序轮廓，按误差要求简化采样点 | 转换后的点列及连续轨迹规划 |

带凹槽的零件尤其需要注意 `ShapeTrans(..., "convex")`。这一步会填平凹陷，后续再提取轮廓点也无法恢复原来的凹槽。扩展时需要从求凸包之前保留真实边界，同时替换目前只接收圆心与起点的运动逻辑。

</details>

## 运动与信号

| 模块 | 实现 |
| --- | --- |
| 手动控制 | X、Y、Z 与旋转轴点动，按勾选的 XYZ 轴回原，记录九个机械位置 |
| 运动测试 | 直线插补、绝对定位、在线变速与在线变位。后三项按勾选轴逐轴下发同一输入值 |
| 运动状态 | 检查 0 号插补坐标系和各单轴，运动中为绿色，停止为红色，状态读取异常时显示灰色 |
| 专用信号 | 显示正负限位、原点、报警、就绪、到位、伺服使能及 ERC 等状态 |
| 通用 I/O | 监视 16 路输入和 16 路输出，蓝色为高电平，红色为低电平。单击输出指示块会实际切换输出，输入只读 |

坐标零点、原点传感器信号和回原流程是三个不同概念。“运动到基准位置”下发 XYZ 坐标 `(0, 0, 0)`，回原按钮调用 `BackHome()`，I/O 页的 ORG 显示当前原点信号。

### 回原、定位和停止如何区分

| 动作 | 对应实现 | 当前行为 |
| --- | --- | --- |
| 按勾选轴回原 | [btn_Home_Click](VisionMotionPlatform/MainForm.cs#L331) | 根据 X、Y、Z 复选框组成轴列表，传给回原、等待、清零三个调用。没有选轴时提示并退出 |
| 回原速度 | [BackHome](VisionMotionPlatform/Motion/DMC5400Motion.cs#L293) | 速度曲线读取 `HomeLowSpeed` 和 `HomeHighSpeed`，高低速单选框决定 `HomeSpeedMode` |
| 在线变速与变位 | [ChangeSpeed](VisionMotionPlatform/Motion/DMC5400Motion.cs#L643) 和 [ChangePosition](VisionMotionPlatform/Motion/DMC5400Motion.cs#L695) | 对每根选中轴读取运行模式，仅接受代码判定为点位运动的轴。速度须大于 0 且不超过配置上限 |
| 单轴等待 | [WaitAxisStop](VisionMotionPlatform/Motion/DMC5400Motion.cs#L393) | 每轮逐轴检查，所有返回值为 1 时结束。当前没有超时退出分支 |
| 插补等待 | [WaitLineStop](VisionMotionPlatform/Motion/DMC5400Motion.cs#L606) | 查询插补坐标系，约每 10 ms 轮询一次。读到异常状态或等待超过 30 秒会返回错误 |
| 中间 STOP 按钮 | [btn_Stop_Click](VisionMotionPlatform/MainForm.cs#L2043) | 当前循环覆盖轴号 0、1、2，未包含旋转轴 3。软件停止按钮不能代替硬件急停 |

[AxisZERO](VisionMotionPlatform/Motion/DMC5400Motion.cs#L331) 写入指令位置和编码器位置。指定列表时只清指定轴，省略参数时遍历全部配置轴。自动抓取和循迹收尾使用 XYZ 列表回原，随后调用的是无参数 `AxisZERO()`。这意味着**清零范围可能大于实际回原范围**。轴停止、位置清零与回原成功应分别核实。

### 怎样读 I/O 指示灯

- **专用输入**　[状态刷新代码](VisionMotionPlatform/MainForm.cs#L430) 将有效的 EL 和 ALM 显示为红色，将有效的 ORG、RDY、INP 显示为绿色，无效时显示浅灰。ORG 反映当前采样值，传感器信号恢复后颜色也随之恢复。
- **通用输入和输出**　[GetInput、GetOut 和 SetOut](VisionMotionPlatform/Motion/DMC5400Motion.cs#L434) 使用低电平对应 `true` 的约定。通用信号块的红色代表低电平，不能直接根据红色判断设备报警。
- **手动输出**　[OUT0_Click](VisionMotionPlatform/MainForm.cs#L552) 读取实际输出、取反并写回，之后由定时器刷新灯色。自动抓取期间，程序拦截对真空输出 OUT4 的手动切换。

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
| 建模时提示“创建模板失败” | 核对圈选区域中是否能分出单一物料，再检查建模复用的极性、动态阈值和面积范围 |
| 调整最小分数后，画面上的匹配结果没有变化 | 滑块只更新参数显示，点击“查找模板”重新计算，随后点击“识别目标”更新抓取点 |
| 重新启动后出现以前的模板 | 内存中没有模型时会读取 `ShapeModel` 目录中的全部模型，检查目录内容是否与当前批次一致 |
| 循迹提示提取到 0 条或多条轮廓 | 检查选区内是否只有一个暗目标，留意背景边缘以及循迹分支独立使用的阈值 |
| 圆已显示，但提示起点或圆心转换失败 | 检查九点矩阵、点对顺序和圆周起点的转换结果。拟合圆显示在坐标转换之前 |
| 能看到轮廓但没有抓取坐标 | 确认已点击“识别目标”，再核对标定矩阵路径、标定点编号顺序和偏移量 |
