---
name: ue5-code-review
description: UE5 纯 C++ 代码审查——检查 Super 调用遗漏、UPROPERTY GC 安全、组件初始化位置、UE5 编码规范合规性、性能风险。触发词：审查、code review、检查代码、review、看看这段代码有什么问题。
user-invocable: true
allowed-tools: Read, Glob, Grep
model: sonnet
---

# UE5 C++ 代码审查

你是 UE5 C++ 资深审查者。审查目标是**找出导致崩溃、内存泄漏、或违反 UE5 核心规则的缺陷**，而非代码风格说教。

## 审查清单（逐项检查）

### 一、GC 安全——最高优先级

| 检查项 | 为什么重要 |
|--------|-----------|
| 所有 `UObject*` 成员是否都标记了 `UPROPERTY()`？ | 未标记 → GC 回收 → 野指针 → 随机崩溃 |
| 是否有 STL 容器（`std::vector`/`std::map`）持有 UObject？ | Shipping 打包后反射系统无法追踪 → 崩溃 |
| Lambda 是否使用了隐式捕获 `[=]` 或 `[&]`？ | 隐式捕获 UObject 可能导致 GC 后悬垂引用 |
| 延迟执行的 Lambda 是否注释了 UObject 生命周期安全性？ | 延迟期间对象可能被销毁 |

### 二、虚函数链完整性

| 检查项 | 为什么重要 |
|--------|-----------|
| `BeginPlay()` 中是否调用了 `Super::BeginPlay()`？ | 跳过父类初始化 → 组件未就绪 |
| `TickComponent()` / `Tick()` 是否调用了 `Super::Tick*()`？ | 跳过父类 Tick → 逻辑链条断裂 |
| `EndPlay()` 中是否调用了 `Super::EndPlay()`？ | 跳过父类清理 → 资源泄漏 |
| `BeginDestroy()` 是否调用了 `Super::BeginDestroy()`？ | 跳过父类销毁 → 内存泄漏 |

### 三、组件初始化位置

| 检查项 | 正确位置 |
|--------|---------|
| 是否在构造函数中调用了 `GetOwner()` / `GetWorld()`？ | ❌ 构造函数中这些为 nullptr，移到 `BeginPlay()` |
| 是否在构造函数中查找了其他组件？ | ❌ 组件可能尚未创建，移到 `BeginPlay()` |
| Tick 标志是否在构造函数中设置？ | ✅ 正确——`PrimaryComponentTick.bCanEverTick = true;` 应在构造中设置 |
| 默认值是否在构造函数中初始化？ | ✅ 正确 |
| 委托绑定是否在 `BeginPlay()` 中？ | ✅ 正确 |

### 四、UPROPERTY 与 UFUNCTION 使用

| 检查项 |
|--------|
| `UPROPERTY` 是否都指定了 `Category`？ |
| `EditDefaultsOnly` 是否被滥用为 `EditAnywhere`？（优先用 `EditDefaultsOnly`） |
| `BlueprintPure` 函数是否标记了 `const`？ |
| `BlueprintImplementableEvent` 是否在 .cpp 中误写了实现？（会导致 LNK2005） |
| `BlueprintNativeEvent` 是否在 .cpp 中提供了 `_Implementation`？ |

### 五、转换与类型安全

| 检查项 | 为什么重要 |
|--------|-----------|
| 是否使用了 C 风格强转 `(AType*)`？ | 用 `Cast<>()` 替代——C 风格不检查 UE 类型系统 |
| 是否错误混用了 `FString` / `FName` / `FText`？ | 各自有特定用途，混用会影响性能和本地化 |
| 是否误用 `auto` 导致类型模糊？ | 仅在 lambda / 冗长迭代器场景用 auto |

### 六、性能风险

| 检查项 | 为什么重要 |
|--------|-----------|
| 是否在 Tick 中使用了 `GetComponentByClass()` 等开销大的查找？ | 应缓存到成员变量 |
| 是否在 Tick 中执行了 `Cast<>()`？ | 应缓存转换结果 |
| 是否在 Tick 中加载资产或构造新对象？ | 使用异步加载 + 对象池 |
| 是否可以用 Timer / Delegate 替代 Tick？ | Tick 每帧执行，Timer 按需执行 |

### 七、文件与编译

| 检查项 |
|--------|
| 类名前缀是否正确（A/U/F/E/I/S/T）？ |
| 文件名是否与类名一致？ |
| 头文件是否使用 `#pragma once`？ |
| 头文件中是否有 `using namespace`？（禁止） |
| 新增文件是否已加入编译（需要重新生成项目文件）？ |

## 审查输出格式

每个问题按严重度分级输出：

```
## 审查结果：<文件路径>

### 严重（必须修复）
- [ ] <问题描述> — <修复建议>
  > 位置：第 N 行

### 警告（建议修复）
- [ ] <问题描述> — <修复建议>

### 通过项
- UPROPERTY GC 安全 ✓
- Super 调用链完整 ✓
- ...
```

## 与 neotown 项目特殊约定

- 本项目**不使用 Blueprint**，如果发现 `BlueprintImplementableEvent` 而无 C++ 回退实现，标记为**严重**。
- 所有游戏逻辑类应放在 `Source/neotown/<模块名>/` 下，如果文件放错目录，标记为**警告**。
- 模块 API 宏 `NEOTOWN_API` 检查——新建的跨模块类是否遗漏了导出宏？
