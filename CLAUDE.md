# neotown

UE 5.7.4 项目，使用 **VS Code** 进行开发。

## 语言与配置规范

- **所有文档、注释、技能文件、配置文件内容一律使用中文编写。** 代码标识符和 UE 引擎 API 调用除外。
- **所有项目相关的配置和技能文件都放在项目目录下**（如 `.claude/`、`docs/` 等），不要放到 home 目录的全局配置中。这些文件应受 git 版本控制管理。
- 当用户说"安装 skill"或"安装技能"时，指的是项目级别的技能文件，**不是 MCP，也不是 plugin**。

## 游戏设计愿景

使用 UE 5.7.4 开发一款开放世界探索游戏。

### 核心设定

- **主场景**：一栋 1000 层的宿舍楼，每层约 500 名学生居住。
- **功能设施**：图书馆、餐厅、洗衣房、咖啡厅等日常生活设施一应俱全。
- **场景设计**：每层都有独特的设计，场景建模极其丰富。为避免过于拥挤，会镂空部分房间，加入空旷宏伟的挑高空间。
- **世界背景**：这栋建筑位于**新风小镇**上。
- **玩家角色**：扮演一名学生，可以自由探索整栋建筑和小镇。

### 玩法系统

- **剧情**：游戏有丰富的剧情故事线。
- **战斗**：有战斗系统。
- **收集**：有收集要素。
- **建造**：有建造系统。

## 构建

通过 Unreal Build Tool (UBT) 生成项目文件并构建。使用 UE 的"Generate Project Files"生成 VS Code 工作区文件。
`.sln` 文件不提交到版本控制，VS Code 也不依赖 `.sln` 文件进行开发。

## 项目布局

- `Source/neotown/` — C++ 游戏模块（Runtime）
- `Source/neotown.Target.cs` — 游戏 Target
- `Source/neotownEditor.Target.cs` — 编辑器 Target
- `Config/` — 引擎/编辑器/游戏/输入 ini 文件（提交到版本控制，团队共享）
- `Content/` — 资产文件（提交到版本控制）

## 依赖

- AIModule、UMG（基于 Slate 的 UI）
- 插件：StateTree、GameplayStateTree、ModelingToolsEditorMode

## 编码规范

- 新建 C++ 类放在 `Source/neotown/` 下，遵循 UE 命名前缀（A 前缀表示 Actor，U 前缀表示 UObject，F 前缀表示纯结构体等）。
- Blueprint 资产放在 `Content/` 下对应的功能文件夹中。
