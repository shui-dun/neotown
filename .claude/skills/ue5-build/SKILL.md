---
name: ue5-build
description: UE5.7 编译构建辅助——UBT 编译触发、Live Coding 热重载、链接错误诊断、Build.cs 模块依赖修复。触发词：编译、build、编译报错、链接错误、LNK2019、Live Coding、生成项目文件。
user-invocable: true
allowed-tools: Read, Write, Edit, Glob, Grep, Bash
model: sonnet
---

# UE5 编译构建辅助

## 编译命令（UE 5.7.4 + VS Code）

### 生成 VS Code 项目文件

```powershell
& "C:\Program Files\Epic Games\UE_5.7\Engine\Build\BatchFiles\Build.bat" -projectfiles -project="c:\Users\shuidun\f\code\neotown\neotown.uproject" -game -engine
```

在以下情况后执行：新增 C++ 文件、修改 Build.cs、更换第三方库。

### 编译编辑器（Development Editor）

```powershell
& "C:\Program Files\Epic Games\UE_5.7\Engine\Build\BatchFiles\Build.bat" neotownEditor Win64 Development -project="c:\Users\shuidun\f\code\neotown\neotown.uproject" -progress
```

### 编译游戏（Development Game）

```powershell
& "C:\Program Files\Epic Games\UE_5.7\Engine\Build\BatchFiles\Build.bat" neotown Win64 Development -project="c:\Users\shuidun\f\code\neotown\neotown.uproject" -progress
```

## Live Coding（热编译）

在 UE 编辑器运行期间：

1. 按 `Ctrl+Alt+F11` 触发 Live Coding。
2. 适用范围：`.cpp` 文件修改、函数体变更。
3. **不适用**：新增类、修改头文件结构、修改 Build.cs——这些需要完整编译 + 重启编辑器。

**Live Coding 失败时**：直接关闭编辑器，完整编译，再重新打开。不要反复重试 Live Coding。

## 常见编译错误排查

### LNK2019 未解析的外部符号

```
error LNK2019: unresolved external symbol "..."
```

**原因**：Build.cs 缺少模块依赖，或 .cpp 文件没被编译。

**排查步骤**：
1. 确认报错函数/类属于哪个引擎模块（查 UE5 文档或引擎源码）。
2. 打开 `Source/neotown/neotown.Build.cs`，在 `PublicDependencyModuleNames` 或 `PrivateDependencyModuleNames` 中添加对应模块名。
3. 重新生成项目文件，完整编译。

**常见模块速查**：
| 用到的功能 | 需要的模块 |
|-----------|-----------|
| AI Controller、Behavior Tree | `AIModule`, `NavigationSystem` |
| UMG UI | `UMG`, `Slate`, `SlateCore` |
| Enhanced Input | `EnhancedInput` |
| StateTree | `StateTreeModule`, `GameplayStateTreeModule` |
| Gameplay Ability System | `GameplayAbilities`, `GameplayTags`, `GameplayTasks` |
| Niagara 粒子 | `Niagara` |
| 物理 | `PhysicsCore` |
| 网络 | `OnlineSubsystem`, `OnlineSubsystemUtils` |

### C2065 未声明的标识符

**原因**：缺少 `#include`。

**排查步骤**：
1. 确定未声明符号来自哪个头文件。
2. 在前置声明和 `#include` 之间选择——头文件中能用前置声明就用前置声明（减少编译时间），.cpp 中直接 include。

### C2440 类型转换错误

**原因**：UE 类使用了不正确的类型转换。

**排查步骤**：
1. UObject 派生类间的转换用 `Cast<T>(ptr)` 或 `CastChecked<T>(ptr)`。
2. 检查是否混淆了 `FString` / `FName` / `FText` 类型。

### 编译后崩溃

```
Access Violation / EXCEPTION_ACCESS_VIOLATION
```

**排查步骤**：
1. 检查最近新增的 `UPROPERTY()` 是否遗漏——GC 可能回收了正在使用的 UObject。
2. 检查是否在构造函数中调用了 `GetOwner()` / `GetWorld()` 等需要运行时上下文的方法。
3. 检查 BeginPlay 中是否有 `Super::BeginPlay()` 遗漏。
4. 检查是否有 Lambda 隐式捕获 `[=]` 导致 UObject 悬垂引用。

## Build.cs 依赖管理

### Public vs Private 依赖

- **PublicDependencyModuleNames**：头文件中引用了某模块的类型/函数（会传递给依赖本模块的其他模块）。
- **PrivateDependencyModuleNames**：只在 .cpp 中引用的模块（不会传递）。

能用 Private 就用 Private——减少编译依赖链。

### 当前 neotown 模块依赖

```
PublicDependencyModuleNames:
  Core, CoreUObject, Engine, InputCore
  EnhancedInput
  AIModule, NavigationSystem
  StateTreeModule, GameplayStateTreeModule
  UMG, Slate, SlateCore
```

## 编译工作流

### 新增一个 C++ 类后

1. 写好 `.h` + `.cpp`。
2. 如果文件是全新的（之前不在项目中），执行"生成项目文件"。
3. 运行编译。
4. 如果编译通过，启动编辑器验证。

### 修改现有类后

1. 如果只改了 `.cpp` → Live Coding (`Ctrl+Alt+F11`)。
2. 如果改了 `.h` 或新增类 → 关闭编辑器 → 完整编译 → 重新打开。
