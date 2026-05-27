---
name: ue5-cpp-standards
description: UE5 纯 C++ 编码规范——类型前缀命名、UPROPERTY/UFUNCTION 宏用法、指针与内存管理、Epic 代码风格。触发词：UE5规范，写C++类，建Actor、建Component、UPROPERTY怎么用、UE5命名。
user-invocable: true
allowed-tools: Read, Write, Edit, Glob, Grep
model: sonnet
---

# UE5 C++ 编码规范

neotown 项目全部使用 C++，不使用 Blueprint。你生成的代码必须严格遵守本规范。

## 一、类型前缀（强制）

| 前缀 | 对应类型 | 示例 |
|------|---------|------|
| `A` | Actor 子类 | `AneotownCharacter` |
| `U` | UObject 子类（含 Component） | `UCombatComponent` |
| `F` | 纯结构体 / 非反射类 | `FDamageInfo`, `FItemData` |
| `E` | 枚举 | `EWeaponType` |
| `I` | 接口 | `IInteractableInterface` |
| `S` | Slate Widget | `SMainMenuWidget` |
| `T` | 模板 / 容器 | `TArray`, `TMap` |

**命名格式**：类型 PascalCase，变量/函数 camelCase。布尔变量前缀 `b`（`bIsAlive`），输出参数前缀 `Out`（`OutResult`）。

## 二、UCLASS 规范

```cpp
UCLASS(ClassGroup=(Combat), meta=(BlueprintSpawnableComponent))
class NEOTOWN_API UCombatComponent : public UActorComponent
{
    GENERATED_BODY()

public:
    UCombatComponent();

    virtual void BeginPlay() override;
    virtual void TickComponent(float DeltaTime, ELevelTick TickType,
        FActorComponentTickFunction* ThisTickFunction) override;
};
```

- `GENERATED_BODY()` 必须是类体内第一行。
- 头文件用 `#pragma once`。
- 模块 API 宏修饰类（`NEOTOWN_API`）。

## 三、UPROPERTY 规范

```cpp
// 编辑器可改 + 蓝图只读
UPROPERTY(EditAnywhere, BlueprintReadOnly, Category = "Combat|Stats")
float MaxHealth = 100.0f;

// 仅类默认值可改
UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category = "Combat|Stats")
float DamageMultiplier = 1.0f;

// 运行时复制
UPROPERTY(ReplicatedUsing = OnRep_Health)
float CurrentHealth;

// GC 追踪（不加 UPROPERTY 的 UObject* 会被 GC 回收！）
UPROPERTY()
TArray<UObject*> ActiveBuffs;
```

**核心规则**：
- **所有 UObject* 成员必须加 `UPROPERTY()`**——即使用不到编辑器/蓝图，也必须用它防止 GC 回收。
- 始终指定 `Category`，用 `|` 分隔层级。
- 优先用 `EditDefaultsOnly` 而非 `EditAnywhere`（减少实例化时的意外修改）。
- 不加 `BlueprintReadWrite` 除非蓝图确实需要写权限。

### 常用属性说明符速查

| 说明符 | 含义 |
|--------|------|
| `EditAnywhere` | 原型 + 实例均可编辑 |
| `EditDefaultsOnly` | 仅类默认值可编辑（推荐默认） |
| `EditInstanceOnly` | 仅关卡实例可编辑 |
| `VisibleAnywhere` | 可见但不可编辑 |
| `BlueprintReadOnly` | 蓝图可读（只生成 Get 节点） |
| `BlueprintReadWrite` | 蓝图可读写（生成 Get/Set 节点） |
| `Transient` | 不序列化、不保存 |
| `Replicated` | 网络复制 |
| `ReplicatedUsing=OnRep_X` | 复制时回调 OnRep_X 函数 |
| `Instanced` | 为该属性生成独立实例 |

### 常用元数据 (meta)

`meta=(ClampMin="0", UIMin="0", ToolTip="生命值上限")`

## 四、UFUNCTION 规范

```cpp
// 蓝图可调用的普通函数
UFUNCTION(BlueprintCallable, Category = "Combat")
void TakeDamage(float Damage, const FDamageInfo& DamageInfo);

// 纯函数（无副作用，const 修饰）
UFUNCTION(BlueprintPure, Category = "Combat")
float GetHealthPercent() const;

// C++ 有默认实现，蓝图可覆盖
UFUNCTION(BlueprintNativeEvent, Category = "Combat")
void OnDeath();
virtual void OnDeath_Implementation();

// 仅蓝图实现（C++ 不写函数体！）
UFUNCTION(BlueprintImplementableEvent, Category = "Combat")
void OnHitFeedback();
```

**核心规则**：
- `BlueprintPure` 必须配合 `const` 使用——它不该修改状态。
- `BlueprintNativeEvent` 优于 `BlueprintImplementableEvent`——前者提供 C++ 默认回退。
- `BlueprintImplementableEvent` **不要在 .cpp 中定义函数体**——会导致 LNK2005 链接错误。

### 常用函数说明符速查

| 说明符 | 含义 |
|--------|------|
| `BlueprintCallable` | 蓝图可调用（有执行引脚） |
| `BlueprintPure` | 纯 Getter（无执行引脚，不改变状态） |
| `BlueprintNativeEvent` | C++ 默认 + 蓝图可覆盖（函数体写在 `_Implementation` 里） |
| `BlueprintImplementableEvent` | 仅在蓝图中实现（C++ 不写函数体） |
| `Server` | 仅服务器执行（网络 RPC） |
| `Client` | 仅拥有 Actor 的客户端执行 |
| `NetMulticast` | 服务器执行并复制到所有客户端 |
| `CallInEditor` | 可在编辑器 Details 面板中调用 |
| `Exec` | 可从控制台调用 |

## 五、内存与指针——红线

| 禁止 ❌ | 改用 ✅ |
|---------|--------|
| `std::vector` / `std::map` 存 UObject | `TArray` / `TMap` |
| `std::shared_ptr` / `std::unique_ptr` | `TSharedPtr` / `TUniquePtr` |
| 裸 UObject* 未加 `UPROPERTY()` | 加 `UPROPERTY()` 防 GC |
| C 风格强转 `(AClass*)ptr` | `Cast<AClass>(ptr)` 或 `CastChecked<AClass>(ptr)` |
| `new` / `delete` | `NewObject<UMyClass>()` / `MakeShareable()` |
| 循环硬引用 | `TWeakObjectPtr` 打破循环 |
| 硬编码路径字符串 | `FPaths::ProjectDir()` 等 |

**两条最重要的铁律**：
1. **UObject 指针不加 UPROPERTY，GC 会把它当成垃圾回收掉 → 野指针 → 随机崩溃。**
2. **STL 容器存 UObject，打包 (Shipping) 后会因为反射系统无法追踪而导致崩溃。**

## 六、代码风格

### 现代化 C++ 使用规则

- `nullptr` 替代 `NULL`（全局强制）
- `override` 关键字——重写虚函数必须加
- `auto` **仅在 lambda、冗长迭代器、模板场景使用**——其他地方显式写类型
- 范围 for 可直接用于 TArray / TMap / TSet
- `enum class` + `UENUM()` 替代旧式命名空间枚举
- Lambda 必须**显式捕获**（禁用 `[=]` 和 `[&]`）——延迟执行的 Lambda 必须注释安全性

### 文件组织

- 一个类一个 `.h` + `.cpp`，放在对应模块子目录。
- 头文件用 `#pragma once`。
- 头文件必须自包含——include 所有需要的依赖。

### 日志

```cpp
UE_LOG(Logneotown, Log, TEXT("Normal message"));
UE_LOG(Logneotown, Warning, TEXT("Warning: %s"), *SomeString);
UE_LOG(Logneotown, Error, TEXT("Error: %d"), ErrorCode);
```

### 禁止在头文件中

- `using namespace`（UE 禁止）
- 模板实现（放 `.h` 末尾或 `.inl`）
- 不必要的 `#include`（用前置声明减少编译时间）

## 七、组件初始化原则

```cpp
UMyComponent::UMyComponent()
{
    PrimaryComponentTick.bCanEverTick = true;
    // 仅设置 Tick 标志和默认值。
    // 不要在这里获取其他 Component 的引用——它们可能还不存在。
}

void UMyComponent::BeginPlay()
{
    Super::BeginPlay();
    // 在这里获取其他 Component 引用、绑定委托。
}
```

## 八、性能——铁则

- 能用 Timer / Delegate 就不要用 `Tick()`。
- 频繁生成/销毁的 Actor 使用对象池。
- 用 `TSoftObjectPtr` 异步加载资源。
- Shipping 配置下必须测试——编辑器性能不可信。
- `SCOPE_CYCLE_COUNTER` 在关键路径上做性能标记。
- 每帧都用的组件引用要缓存到成员变量，不要反复 `GetComponentByClass()`。

## 参考来源

- [Epic C++ Coding Standard (UE 5.5)](https://dev.epicgames.com/documentation/unreal-engine/epic-cplusplus-coding-standard-for-unreal-engine)
- [grug-sensei-ue5-cpp on Continue.dev](https://www.continue.dev/goblin-dev/grug-sensei-ue5-cpp)
