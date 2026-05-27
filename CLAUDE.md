# neotown

UE 5.7.4 开放世界探索游戏，使用 **VS Code** 开发，**全部 C++，不使用 Blueprint**。

## 语言规范

- **所有文档、注释、技能文件使用中文编写。** 代码标识符和 UE 引擎 API 调用除外。
- 所有项目配置和技能文件放在项目目录下（`.claude/`、`docs/` 等），受 git 管理。

## 游戏设计概要

- **场景**：新风小镇上的一栋 1000 层宿舍楼，每层约 500 名学生。每层有独特设计，部分镂空形成挑高空间。楼内包含图书馆、餐厅、洗衣房、咖啡厅等设施。
- **玩家**：扮演一名学生，自由探索整栋建筑和小镇。
- **玩法**：剧情故事线、战斗系统、收集要素、建造系统。

---

## 模块架构

项目按功能拆分为独立模块，每个模块自包含，模块间通过最小接口通信。

```
Source/neotown/
├── Core/                  # 游戏框架层
│   ├── neotownGameMode      — 游戏模式（规则、胜利条件）
│   ├── neotownGameState     — 游戏状态（全局数据）
│   ├── neotownPlayerController — 玩家控制器
│   ├── neotownCharacter     — 玩家角色（基础移动、视角）
│   └── neotownGameInstance  — 游戏实例（跨关卡数据）
│
├── Combat/                # 战斗系统
│   ├── CombatComponent       — 战斗组件（血量、伤害、Buff）
│   ├── WeaponBase            — 武器基类
│   └── DamageTypes           — 伤害类型定义
│
├── Quest/                 # 剧情任务系统
│   ├── QuestManager          — 任务管理器
│   ├── QuestNode             — 任务节点
│   └── DialogueComponent     — 对话组件
│
├── Inventory/             # 收集/背包系统
│   ├── InventoryComponent    — 背包组件
│   ├── ItemBase              — 物品基类
│   └── ItemData              — 物品数据结构
│
├── Building/              # 建造系统
│   ├── BuildingComponent     — 建造组件
│   ├── PlaceableBase         — 可放置物基类
│   └── BuildPreview          — 建造预览
│
├── Interaction/           # 交互系统
│   ├── InteractComponent     — 交互组件（射线检测、提示）
│   ├── InteractableInterface — 可交互接口
│   └── InteractableActor     — 可交互物基类
│
├── AI/                    # NPC AI
│   ├── AIControllerBase      — AI 控制器基类
│   ├── NPCCharacter          — NPC 角色基类
│   └── BehaviorTreeTasks     — 自定义行为树任务
│
├── UI/                    # UMG 界面
│   ├── HUDWidget             — 主 HUD
│   ├── InventoryWidget       — 背包界面
│   ├── DialogueWidget        — 对话界面
│   └── BuildWidget           — 建造界面
│
├── World/                 # 世界/关卡
│   ├── FloorManager          — 楼层生成与管理
│   ├── StreamingManager      — 流式加载
│   └── RoomGenerator         — 房间生成
│
├── Data/                  # 数据资产（纯数据，无逻辑）
│   ├── ItemTable             — 物品表
│   ├── QuestTable            — 任务表
│   ├── NPCData               — NPC 数据
│   └── RoomTemplate          — 房间模板
│
├── neotown.h              # 模块入口 + 日志分类
├── neotown.cpp            # 模块实现
└── neotown.Build.cs       # 模块构建规则
```

### 模块间依赖规则

- Core 不依赖任何其他模块（只依赖引擎）
- Data 不依赖任何其他模块（纯结构体 + DataAsset）
- Combat/Quest/Inventory/Building/Interaction 依赖 Core + Data
- AI 依赖 Core + Combat（AI 需要知道战斗接口）
- UI 依赖 Core + Data（显示数据）
- World 依赖 Core + Data

---

## 构建系统

### 项目文件生成

```powershell
# 在项目根目录执行，生成 VS Code 工作区文件
& "C:\Program Files\Epic Games\UE_5.7\Engine\Build\BatchFiles\Build.bat" -projectfiles -project="c:\Users\shuidun\f\code\neotown\neotown.uproject" -game -engine
```

### 编译

```powershell
# 编译编辑器（Development Editor 配置）
& "C:\Program Files\Epic Games\UE_5.7\Engine\Build\BatchFiles\Build.bat" neotownEditor Win64 Development -project="c:\Users\shuidun\f\code\neotown\neotown.uproject" -progress

# 编译游戏（Development Game 配置）
& "C:\Program Files\Epic Games\UE_5.7\Engine\Build\BatchFiles\Build.bat" neotown Win64 Development -project="c:\Users\shuidun\f\code\neotown\neotown.uproject" -progress
```

### Live Coding

在编辑器运行时，按 `Ctrl+Alt+F11` 触发 Live Coding 热编译，无需重启编辑器。

---

## 模块依赖（Build.cs 管理）

当前 PublicDependencyModuleNames：
- Core, CoreUObject, Engine, InputCore
- EnhancedInput（增强输入系统）
- AIModule, NavigationSystem（AI + 导航）
- StateTreeModule, GameplayStateTreeModule（StateTree 状态机）
- UMG, Slate, SlateCore（UI 系统）

---

## 编码规范

### UE 类型前缀（必须遵守）

| 前缀 | 含义 | 示例 |
|------|------|------|
| `A` | Actor | `AneotownCharacter` |
| `U` | UObject 派生类 | `UCombatComponent` |
| `F` | 纯结构体/数据 | `FItemData`, `FDamageInfo` |
| `E` | 枚举 | `EWeaponType` |
| `I` | 接口 | `IInteractableInterface` |
| `S` | Slate Widget | `SMainMenuWidget` |
| `T` | 模板类 | `TArray`, `TMap` |

### 文件组织

- 每个类一个 `.h` + `.cpp` 文件，放在对应模块目录下。
- 接口类放在模块内的 `Interfaces/` 子目录。
- 数据结构放在 `Data/` 模块或模块内的 `Data/` 子目录。
- 新增 C++ 类时，头文件必须能独立编译（include 所有需要的头文件）。

### UCLASS/UPROPERTY/UFUNCTION 规范

```cpp
// 示例：一个战斗组件的标准写法
UCLASS(ClassGroup=(Combat), meta=(BlueprintSpawnableComponent))
class NEOTOWN_API UCombatComponent : public UActorComponent
{
    GENERATED_BODY()

public:
    UCombatComponent();

    // 属性
    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category = "Combat|Stats")
    float MaxHealth = 100.0f;

    UPROPERTY(EditAnywhere, BlueprintReadOnly, Category = "Combat|Stats")
    float CurrentHealth = 100.0f;

    // 方法
    UFUNCTION(BlueprintCallable, Category = "Combat")
    void TakeDamage(float Damage, const FDamageInfo& DamageInfo);

    UFUNCTION(BlueprintPure, Category = "Combat")
    float GetHealthPercent() const;

protected:
    virtual void BeginPlay() override;

private:
    UPROPERTY()
    TArray<UObject*> ActiveBuffs;  // UPROPERTY 确保 GC 追踪
};
```

### 日志

```cpp
// 使用项目统一的日志分类
UE_LOG(Logneotown, Log, TEXT("消息"));
UE_LOG(Logneotown, Warning, TEXT("警告"));
UE_LOG(Logneotown, Error, TEXT("错误：%s"), *ErrorMessage);
```

---

## AI 辅助开发体系

### MCP Server：控制 UE 编辑器

本项目已集成 **UnrealClaudeMCP**（[GitHub](https://github.com/NAJEMWEHBE/UnrealClaudeMCP)），通过 MCP 协议使 Claude Code 能直接操控 UE5 编辑器（105 个工具，~50ms 往返延迟）。

**架构**：
```
Claude Code ←→ .mcp.json ←→ Python Bridge (stdio ↔ TCP) ←→ UE 编辑器插件 (127.0.0.1:18888)
```

**状态**：
- 插件代码已克隆到 `Plugins/UnrealClaudeMCP/`（v0.9.1，MIT 许可）
- `.mcp.json` 已配置完毕，指向 `Plugins/UnrealClaudeMCP/bridge/unreal_ai_connection_bridge.py`
- Python Bridge 无运行时依赖（纯 stdlib），已验证语法正确（348KB）
- **待完成**：编译 UE 编辑器以构建插件 C++ 代码

**首次启动步骤**：
1. 生成项目文件：
   ```powershell
   & "C:\Program Files\Epic Games\UE_5.7\Engine\Build\BatchFiles\Build.bat" -projectfiles -project="c:\Users\shuidun\f\code\neotown\neotown.uproject" -game -engine
   ```
2. 编译编辑器（含插件，首次 5–15 分钟）：
   ```powershell
   & "C:\Program Files\Epic Games\UE_5.7\Engine\Build\BatchFiles\Build.bat" neotownEditor Win64 Development -project="c:\Users\shuidun\f\code\neotown\neotown.uproject" -progress
   ```
3. 启动 `.uproject` 打开编辑器，确认 Output Log 中出现：
   - `[LogUnrealClaudeMCP] Module started`
   - `[LogUnrealClaudeMCP] Registered handler 'execute_unreal_python'`（+71 个 handler）
   - `[LogUnrealClaudeMCP] Listening on 127.0.0.1:18888`
4. 重启 Claude Code，首次连接时批准 MCP Server
5. 验证：输入 `/mcp` 应显示 `unreal-ai-connection` 已连接（105 个工具）

**常见问题**：
- 如 `py` 命令不可用，在 PowerShell 中运行 `python` 确认已安装 Python 3.11+
- 端口 18888 仅绑定 `127.0.0.1`，不可从外部网络访问
- 编辑器关闭后 MCP 服务自动停止，重新打开编辑器即可恢复

### Sub-Agent 体系（3 个分身）

| Agent | 模型 | 权限 | 绑定 Skill | 用途 |
|-------|------|------|-----------|------|
| `ue5-cpp-dev` | Sonnet | 全量读写 + Bash | `ue5-cpp-standards` + `ue5-build` | 写代码、改代码、编译 |
| `ue5-reviewer` | Sonnet | 只读（Read/Glob/Grep） | `ue5-code-review` + `ue5-cpp-standards` | 审查代码，绝不改文件 |
| `ue5-explorer` | Haiku | 只读 + WebSearch | `ue5-cpp-standards` | 搜索代码、查 API |

配置目录：`.claude/agents/`

### Skills 体系（3 个技能）

| Skill | 类型 | 内容 |
|-------|------|------|
| `/ue5-cpp-standards` | 编码规范 | UE5 类型前缀、UPROPERTY/UFUNCTION 宏、指针管理、Epic 风格 |
| `/ue5-build` | 构建辅助 | UBT 编译、Live Coding、错误排查、Build.cs 管理 |
| `/ue5-code-review` | 代码审查 | GC 安全检查、Super 调用链、组件初始化、性能风险 |

配置目录：`.claude/skills/`

### 典型工作流

```
你："用 ue5-cpp-dev 帮我写一个角色移动基类"
  ↓
我（主 Agent）→ 调用 /ue5-cpp-standards 加载规范
  → 派发 ue5-cpp-dev sub-agent：创建 AneotownCharacter 代码
  ↓
代码写完 → 派发 ue5-reviewer sub-agent：审查代码
  ↓
审查通过 → 编译 → 完成
```

### Sub-Agent 分配原则

1. **按模块边界分配。** 每个 sub-agent 只负责一个模块的工作。
2. **主 Agent（我）做架构决策。** 模块拆分、接口设计、跨模块修改。
3. **并行派发独立任务。** 互不依赖的任务同时分配给多个 sub-agent。
4. **上下文隔离。** 每个 sub-agent 只读自己模块的文件，利用模块自包含性。

---

## 禁止事项（AI 不得执行）

- **不要修改 `.uproject` 的 `EngineAssociation`**（会破坏引擎版本绑定）
- **不要删除 `Config/` 下的 ini 文件**（引擎和游戏配置）
- **不要在 `Source/` 外创建 C++ 文件**
- **不要修改引擎源码**（`C:\Program Files\Epic Games\UE_5.7\Engine\` 下的文件）
- **新建 C++ 类必须带 UE 类型前缀**（A/U/F/E/I/S/T）
- **不要在头文件中写 `using namespace`**（UE 禁止）
- 不要使用蓝图

---

## 当前状态

项目基于 UE5 第三人称模板创建。`Source/neotown/` 下存在 `Variant_Combat/`、`Variant_Platforming/`、`Variant_SideScrolling/` 三个模板变体目录，这些是模板遗留代码，将在后续模块化重构中逐步替换为新的模块结构。
