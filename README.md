# 兵分八路

> 以「八卦」为题的 3D 动作 RPG 原型 —— 八边形囚笼世界里，八位角色从八个角落出发，一路斩杀敌人前往世界中心，最终八人合一击败魔王。

![Unity](https://img.shields.io/badge/Unity-2022.3.62f3c1-000000?logo=unity&logoColor=white)
![URP](https://img.shields.io/badge/Render%20Pipeline-URP%2014.0.12-2f6fed)
![Input](https://img.shields.io/badge/Input%20System-1.14.0-0b5fff)
![C#](https://img.shields.io/badge/C%23-9.0-239120)

> **项目信息**：米哈游游戏策划大赛参赛作品（2 人队：1 策划 + 1 程序，负责全部程序）。开发周期 2025.10，代码整理与开源 2026.12。
> **状态说明**：这是参赛的**原型**版本，完整设计（8 角色 / 8 地图 / 最终 BOSS）尚未全部实现，下方「设计 vs 现状」一节如实列出了已做与未做的部分。
> **许可**：本仓库的代码、Shader 与文档以 [MIT](LICENSE) 开源；第三方美术 / 字体 / 动作资源版权归原作者，**未随仓库分发**（见文末「第三方素材与致谢」）。

---

## 世界观与玩法设定

- **世界观**：这个世界其实是一个八边形囚笼。TA 召唤分散在世界八个角落的八位角色，一路斩杀敌人前往世界中心，最终与同伴一起在世界中心打败魔王。
- **角色**：乾、兑、离、震、巽、坎、艮、坤，每人对应一种能力（如离控火、坎控水、艮控巨石、乾以阳光驱散迷雾……）。
- **地图**：八张地图对应八种场景表现与效果，与角色卦象一一对应。
- **核心机制「怪物视野」**：玩家能确认敌人存在的视野只有前、后、左、右及四个斜向中的一个，范围 45°；从玩家视角看，这 45° 之外的景色是灰白的，怪物进入视野锥后才会显形。
- **成长**：角色通关后获得与卦象对应的能力；最终 BOSS 战中玩家视角会在各角色间移动，最后一击融合八种能力。

> 游戏里画面灰蒙蒙、看不清远处**是刻意设计**：场景的 `RenderSettings` 距离雾（Unity 内置雾，URP Lit 的 `MixFog` 生效）被刻意设得很浓（`ExponentialSquared`、密度 `0.25`、灰色），配合角色正前方 45°、长度 3 米的视野锥，构成「只看得清眼前」的压迫感。视野锥本身由 `VisionConeView` 在地面画出半透明扇形提示玩家边界。

### 设计 vs 现状（原型实现范围）

| 设计文档要点 | 当前原型 |
| --- | --- |
| 8 位角色 | ✅ 数据结构按多角色设计（`CharacterName.PlayerEnum` + `PlayerController.playerList`），**当前只做了 1 位**（`Human`，主菜单可切换、多角色槽位已跑通） |
| 8 张地图 | ✅ `MapManager.maps` 支持多地图配置，**当前只做了 1 张**（`Map1Qian`） |
| 45° 怪物视野 | 🟡 部分实现：① 玩家脚下的 45° / 3m 视野锥可视化（`VisionConeView`）✅；② 敌人本体只在视野锥内可见（`bone_Fog.mat` + `ConeMask`）✅；③ 敌人侦测范围扇形可视化 ✅；④ 「锥外整体灰白化」的全屏效果未完成 |
| 八种元素能力 | 🔴 规划中。已有通用技能槽与 4 个技能：**光球（乾：阳光驱散迷雾 —— 已实现：雾气线性消散 + 全部敌人可见，结束后平滑恢复）**、冰霜（冻结减速）、尖刺球（击退）、冲刺 |
| 关卡任务 | ✅ 击败 5 只骷髅 → 任务计数 → 解锁终点门 → 走到终点回到主菜单 |
| 最终 BOSS 战 / 八合一 | 🔴 未实现 |

---

## 快速开始

1. 安装 **Unity 2022.3.62f3c1**（2022.3 LTS 任意小版本通常也能打开）并使用 **URP** 管线。
2. 用 Unity Hub 打开本仓库根目录，等待 Package Manager 自动还原依赖（URP 14.0.12、Cinemachine 2.10.5、Input System 1.14.0、AI Navigation 1.1.7、TextMesh Pro 3.0.7、Timeline 1.7.7）。
3. 打开场景 `Assets/Scenes/SampleScene.unity`，点击 **Play**。

> 仓库只包含**代码、Shader、场景、预制体、导航网格与自建资源**；第三方模型 / 贴图 / 字体 / 动作素材因版权原因未随仓库分发，所以直接 clone 后场景会缺模型与字体，需要按文末「第三方素材与致谢」从 Unity Asset Store 获取对应资源包放回原路径后才能运行。代码、Shader、行为树、事件系统不依赖这些素材即可阅读；实际效果可看下方演示。
>
> 首次运行弹出 **TMP 字体/资源**确认窗口时选择 Import。

### 一局流程

主菜单（选择关卡/角色）→ 点「开始」→ 在峡谷河道出生 → 沿峡谷前进，与骷髅战斗（任务：击败骷髅 0/5）→ 5 只骷髅全部击败后，峡谷尽头的终点门 `Goal` 解锁 → 走进终点完成关卡 → 回到主菜单。

### 操作

| 输入 | 行为 | 实现位置 |
| --- | --- | --- |
| `W A S D` / 方向键 | 移动 | `PlayerController.GetMoveInput` → Animator 速度参数 |
| 鼠标移动 | 旋转角色与镜头（游玩时鼠标**隐藏并锁定在窗口内**，转动视角不会移出游戏界面） | `PlayerController.GetLookInput` / `PlayerCameraRotate`，鼠标状态由 `CursorState` 统一管理 |
| `E` | 固定 / 恢复镜头旋转（固定后鼠标不再转动镜头，再按一次恢复） | `PlayerController.HandleCameraLockInput` → `ToggleCameraLock` → `CameraManager.SetLookInputEnabled` |
| `1` `2` `3` | 选择技能槽进入瞄准：**强制固定镜头旋转 + 显示鼠标并限制在窗口内**；**鼠标左键**确认落点释放；再按一次同一按键取消。取消或释放后恢复原来的镜头/鼠标状态（含 E 键的固定偏好） | `PlayerController.ItemRelease` / `ShowRange` / `CancelAiming`，`SectorIndicator` |
| `F`（按住） | 拾取道具 / 交互：按住读条，**中途松开 F 或离开范围即取消** | `IceObject` / `hazzard` 的 `Update` |
| `Esc` | 打开暂停面板（时间缩放为 0，同时退出瞄准并释放鼠标） | `PlayerInput` → `UIManager.Stop` |
| `Left Shift` | 冲刺（技能槽 4，`SprintPrefab`，CD 2.5s） | `PlayerController.ItemRelease` / `Sprint` |
| `T` | 切换视野 / 雾模式原型开关（调试用；原为 E 键，为避让镜头固定给 `T`） | `FogManager.Update` |

---

## 演示（GIF 录制中）

> 演示 GIF 正在录制，齐了会直接贴在这里。文件名与 `Docs/Gifs/` 目录一致（详细镜头脚本见 `Docs/Gifs/README.md`）：

| 文件 | 内容 |
| --- | --- |
| `01-start-menu.gif` | 主菜单、注意事项面板与关闭、选择角色后开始游戏 |
| `02-combat.gif` | 战斗：巡逻 → 发现 → 追击 → 挥砍，玩家掉血闪红、反击击杀 |
| `03-skill-aim.gif` | 技能瞄准（鼠标出现、镜头固定）与释放，技能槽冷却与恢复 |
| `04-vision-cone.gif` | 45° 视野机制：锥外敌人不可见，进入视野锥后显形 |
| `05-pickup.gif` | 按住 F 拾取道具（松开取消），拿到新技能后释放 |
| `06-clear.gif` | 击败 5 只骷髅 → 终点门解锁 → 走到终点通关 |
| `07-light-dispel.gif`（可选） | 1 号技能「光球」：雾气消散、全部敌人可见，随后平滑恢复 |
| `08-pause-menu.gif`（可选） | Esc 暂停 → 继续 / 返回主页 |
| `09-camera-lock.gif`（可选） | E 固定镜头与恢复；瞄准时强制锁镜头 |

---

## 技术实现

### 目录结构（`Assets/Scripts`）

```text
Assets/Scripts
├─ SingletonMono.cs               单例基类（懒创建 + DontDestroyOnLoad）
├─ PrefabSpawnerOnNavMesh.cs      开局在 NavMesh 上随机撒 30 个道具/陷阱
├─ BehaviorTree/                  手写行为树
│  ├─ BTNode.cs                   BTStatus / Selector / Sequence / Condition / ActionNode / RandomSelector
│  ├─ NormalEnemyAI.cs            骷髅 AI：巡逻 → 追击 → 攻击
│  └─ PlayerAI.cs                 玩家 NavMeshAgent 容器
├─ Enemy/
│  ├─ EnemyBase.cs                敌人基类（血量、IDamage、受击反馈、死亡事件）
│  ├─ EnemyDetectRange.cs         侦测触发区（运行时生成凸 MeshCollider Trigger）
│  ├─ EnemyAttackOKRange.cs       可攻击范围标记
│  ├─ EnemyCantDetectRange.cs     脱离侦测
│  └─ EnemyWeapon.cs              武器触发区 → 对 IDamage 造成伤害与击退
├─ GameManager/
│  ├─ GameManager.cs              入口：帧率、初始角色、打开主菜单
│  ├─ EventManager.cs             全局事件总线（泛型订阅/退订）
│  ├─ CameraManager/              Cinemachine：Level / Player / World 三套相机切换
│  ├─ FogManager/                 视野锥全局参数、VisionConeView（视野锥可视化）
│  ├─ MapManager/                 地图切换、关卡任务（计数、解锁终点）
│  └─ UIManager/                  UI 框架（UIBase / UIManager / 各 Panel，含 TipsPanel）
├─ Interface/                     IDamage、IUIBehavior
├─ Name/                          TagName、CharacterName
├─ Object/                        hazzard、hazzardDamage、IceObject（可拾取道具与陷阱）
├─ Player/
│  ├─ Player.cs                   角色本体：血量、技能槽、冷却、受击/击退反馈
│  ├─ PlayerController.cs         3C：输入、移动、镜头旋转、瞄准指示
│  └─ Item/                       技能数据（ItemInfo）与实现（Light / Ice / SpikedBall / Sprint、SectorIndicator）
├─ Pool/                          对象池：BasePool<T> / NormalEnemyPool / NormalEnemySpawner / EnemyRecycle
└─ Tool/                          RendererTint（属性块染色）/ CursorState（鼠标锁定与可见性）/ YieldTool / DisplayOnly
```

自定义 Shader：

- `Assets/Resources/Shader/Fog/`：`NewLit.shader`（Shader 名 `Custom/Lit`）、`MyLitForwardPass.hlsl`（其中 `ConeMask` 为视野锥遮罩）、`MySurfaceData.hlsl`。
- `Assets/Resources/Shader/Vision/IndicatorUnlit.shader`（`Custom/Indicator/Unlit`）：视野锥 / 范围指示器专用的无光照、不受雾影响的半透明 Shader。

### 视野与雾效的实现关系

| 层 | 用的是什么 | 作用 |
| --- | --- | --- |
| 环境距离雾 | Unity 内置距离雾 `RenderSettings.fog`（URP Lit 的 `MixFog` 生效，参数：`ExponentialSquared` / `0.25` / 灰色） | 刻意保留的玩法参数：看不见远处 |
| 敌人可见性遮罩 | `FogManager` 写入全局变量 `_Origin/_Target/_Angle/_Distance`（来自角色下的 `FogStart`/`FogEnd`，`ConeAngle=45`、`ConeDistance=3`）+ `Custom/Lit` 的 `ConeMask` | 骷髅本体材质 `bone_Fog.mat` 在视野锥外 alpha→0，进入锥内才显形；全局 `_RevealAll`（0~1）由 1 号技能「光球」驱动，`lerp(coneMask, 1, _RevealAll)` 把全部敌人淡入可见 |
| 技能「光球」驱散迷雾 | `Lights.cs` 协程：`RenderSettings.fogDensity` 线性 Lerp 到 0 / 恢复，同时写 `_RevealAll` 0→1→0 | 默认节奏：消散 1.2s → 保持 2.0s → 恢复 1.2s（Inspector 可调）；中途对象被销毁时 `OnDestroy` 兵底恢复雾与可见性 |
| 玩家视野锥可视化 | `Human/VisionCone` 上的 `VisionConeView` + `VisionCone.mat`（`Custom/Indicator/Unlit`） | 在地面画出 45° / 3m 的半透明青色扇形，跟着玩家转向；每帧同步 `FogManager` 的角度/距离，不受浓雾影响 |
| 敌人侦测扇形 | 骷髅 `DetectPlayerRange` 的 `SectorIndicator` + `EnemyDetectCone.mat` | 半透明橙色扇形（半径 2.5m、张角 100°），提示敌人视野边界 |

### 核心模块

| 模块 | 说明 |
| --- | --- |
| **事件总线** `EventManager` | 单例 + 枚举事件名，支持 `Subscribe<T>` / `Subscribe<T,U>` / `TriggerEvent`。UI 面板、地图任务、相机等全部通过事件解耦（如 `EventOnEnemyDeath` → `MapManager.Map1Mision` 计数 → `EventOnMisionDescriptionChange` → `GamePanel` 刷新文本）。 |
| **UI 框架** `UIManager` + `UIBase<T>` + `IUIBehavior` | 预制体登记在 `UIManager.uiList`，首次 `Show` 实例化并缓存到字典；`OnShow/OnClose` 回调驱动面板逻辑（面板在 `OnEnable/OnDisable` 里订阅/退订事件）。同时根据面板类型切换 PlayerInput 的 ActionMap（`UI` / `Player`）。 |
| **3C** `PlayerController` + `Player` | 输入统一走 Input System（`PlayerInput` 的 Unity Events 绑定到 `PlayerController` 方法）；移动用 Animator 速度参数 + `CharacterController.SimpleMove`，转向由相机 yaw 与输入方向夹角计算；技能释放先启动扇形范围指示器，左键确认后实例化技能物体并进入冷却。**鼠标与镜头**：`CursorState` 集中管理三种鼠标状态（菜单：释放可见 / 游玩：`Locked` 隐藏 / 瞄准：`Confined` 可见）；`CanRotateCamera = !isAiming && !cameraRotationLocked && !UIMode` 决定能否转镜头，并同步给 `CameraManager.SetLookInputEnabled` 开关 Cinemachine 的鼠标输入源；`CancelAiming` 负责退出瞄准并恢复原来的鼠标与镜头偏好。 |
| **行为树 AI** `BTNode` + `NormalEnemyAI` | `Selector / Sequence / Condition / ActionNode / RandomSelector` 组合根节点：巡逻(Sequence) → 追击 → 攻击。AI 在 `FixedUpdate` 执行一次树，耗时行为用协程表达 `Running`，状态用枚举优先级（None < Idle < Pursue < Attack）防重入。敌人移动由 NavMeshAgent 寻路 + `OnAnimatorMove` 回写根运动。 |
| **对象池刷怪** `BasePool<T>` + `NormalEnemySpawner` | `BasePool<T>` 封装 `UnityEngine.Pool.ObjectPool<T>`；刷怪器按间隔补怪、死亡事件回池、`EnemyRecycle` 触发区兜底回收；生成前把随机点采样到 NavMesh 上。 |
| **视野锥** `FogManager` + `Custom/Lit` + `VisionConeView` | `FogManager` 每帧把玩家视野起点/方向/角度/距离写入全局 Shader 变量（`_Origin/_Target/_Angle/_Distance`）；改造后的 URP Lit 在片元里用 `ConeMask` 算角度+距离遮罩写入 alpha，骷髅本体材质 `bone_Fog.mat` 使用该 Shader，于是「锥外不可见、进入 45° 视野才显形」。`VisionConeView` 按同样的角度/距离生成扇形网格，画出玩家自己的视野边界。 |
| **关卡任务** `MapManager` | 地图配置数组（地图本体/出生点/终点），开始游戏时切换地图、放置角色、重置任务；监听敌人死亡事件累计任务进度，达标后激活终点门。 |

---

## 工程整理与优化（2026.12）

开源前对运行期问题做了一轮排查与修复，主要做了这些事：

- **系统与事件**：修复事件总线泛型退订失效导致的监听器累积、重复订阅问题；统一 UI 操作模式与鼠标状态的同步，面板开关不再残留输入或鼠标状态。
- **性能与内存**：清理每帧调试日志（进入游戏 1.5 秒内日志从 1.1 万条降到个位数）；受击变色改用 `MaterialPropertyBlock`，不再修改共享材质、也不再每次受击实例化材质；UI 数值文本按需刷新。
- **敌人与刷怪**：修复敌人死亡后的重复计数与重复回池；刷怪落点改为 NavMesh 采样，对象池改为在落点就位后再启用 NavMeshAgent，启动告警从 43 条降到 1 条；修正刷怪协程在禁用 / 重新启用后的残留。
- **交互与镜头**：补齐注意事项面板的关闭入口与提示文案、修正暂停面板按钮绑定；拾取改为按住 F 读条、松开或离开即取消；鼠标分菜单 / 游玩 / 瞄准三态（释放 / 隐藏锁定 / 限定窗口），新增 `E` 固定镜头，瞄准时强制锁镜头。
- **玩法表现**：新增玩家 45° 视野锥的可视化（按 `FogManager` 的角度 / 距离绘制扇形）；敌人侦测扇形改为半透明；1 号技能「光球」重做为驱散迷雾——雾浓度与敌人可见性一起线性渐变，结束后平滑恢复。
- **工程**：GBK 脚本统一转 UTF-8；补齐 UI 与输入的空引用保护及若干防御性修正。

以上改动逐项在 Unity 2022.3 的 Play 模式下回归验证（关键项做了运行期状态断言与画面截图对比）。

---

## 已知问题与后续计划

- [ ] 暂停面板的「设置」按钮点击后无反应：`UIBase.Set()` 会去开 `SettingPanel`，但 `UIManager.uiList` 里还没有这个预制体（控制台会提示预制体不存在）；可补做设置面板或先把按钮隐藏。
- [ ] `E` 固定 / 恢复镜头旋转目前没有屏幕提示（只在输入上生效），可在 HUD 上加一个小图标或提示文字。
- [ ] `Cursor.lockState` 只对打包后的程序完全生效；在编辑器 Game 视图里需要让 Game 视图获得焦点，编辑器自身也会在按 `Esc` 时解锁鼠标（Unity 行为）。
- [ ] **45° 视野外整体灰白化**（设计核心）：目前靠浓雾 + 锥外敌人不可见来近似；全屏灰白可以走 Volume 后处理，或把场景材质统一接到 `Custom/Lit` 上并配合 `FogManager`/`FogObject` 的材质切换（代码已留原型，未启用）。
- [ ] 8 位角色与各自元素能力、8 张卦象主题地图、最终 BOSS 战与八合一视角切换。
- [ ] 按 `1` / `2` / `3` 瞄准时扇形范围指示器不可见：技能数据 `ItemInfo.range` 都是 `0`，`ShowRange` 传给 `SectorIndicator` 的半径就是 0（当前只有落点小球 `ItemTarget` 可见）；给技能配 `range` 或给 0 一个展示用默认半径后就会显示（骨架已存在，材质待换成半透明指示器材质）。
- [ ] 空技能槽在 `GamePanel` 显示白色六边形占位（槽 1 与槽 4 已有图标），可补空槽 Sprite。
- [ ] 主菜单角色展示背景仍是占位 UI 灰色面板与灰色 `Plane`。
- [ ] 地图由两块 `EA_Terrain_Default`（`EA_Terrain`、`EA_Terrain (1)`）拼接，重叠约 38 米，建议改为单块或调整拼接位置，减少 overdraw 与潜在 z-fighting。
- [ ] 启动时玩家 `NavMeshAgent` 位于场景原点（不在 NavMesh 上）产生 1 条告警，可把角色初始位置挪到出生点。
- [ ] 刷怪在进入主菜单时就开始运行（标题界面期间敌人已经刷满地图），可改为收到 `EventOnStartGame` 后再开刷。
- [ ] `Assets/Resources/` 会随包体全量打包（字体图集等较大），后续可改为 Addressables / 按需加载。

---

## 第三方素材与致谢

本项目使用了以下第三方美术 / 字体 / 动作资源，**版权归原作者所有**（遵循各自的 Unity Asset Store / 原作者许可）。出于版权原因，这些资源**未包含在本仓库中**（已在 `.gitignore` 排除），仅保留在作者本地工程与演示图片里；需要运行请自行从 Unity Asset Store 获取对应资源包并放回相同路径：

| 资源 | 来源 | 本地路径 | 用途 |
| --- | --- | --- | --- |
| EmaceArt – LavaPlant（低多边形地形与调色板贴图） | Unity Asset Store | `Assets/EmaceArt_LavaPlant/` | 地图地形 `Map1Qian` |
| Polygon Characters – Labourer | Unity Asset Store | `Assets/Models/PolygonCharacters-Labourer/` | 主角模型（Human） |
| asoliddev – Low Poly Dynamic Skeleton | Unity Asset Store | `Assets/asoliddev - Low Poly Dynamic Skeleton/` | 骷髅敌人与武器 / 侦测视野网格 |
| Free Lowpoly SciFi Objects | Unity Asset Store | `Assets/FreeLowpolyScifiObjects/` | 场景摆件、道具 |
| UI Icons – 3D Low Poly Style | Unity Asset Store | `Assets/UI Icons - 3D Low Poly Style/` | 技能 / 设置等 UI 图标 |
| 中文字体（TMP 资源） | 字体原作者 / 商用字体 | `Assets/Resources/Fonts/Chinese/` | 中文 UI 字体 |
| Ling 角色与动作库 | 第三方 / 自备 | `Assets/Models/Ling/`、`Assets/Resources/Motions/` | 备用角色与动作库 |

仓库内自己写的代码、Shader、文档以 [MIT](LICENSE) 开源；上述第三方资源不在 MIT 协议范围内。

---

## 作者

- GitHub：[@NengHaoww](https://github.com/NengHaoww)
- 项目用途：米哈游 2028 届早鸟专项 · 游戏客户端开发实习生 投递作品
