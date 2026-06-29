# ModUI 与配置中枢 V1.0.0

跨模组配置 API + 配置管理界面。

## 功能

- **配置 API** - 标准化注册/读取/写入配置项
- **JSON 持久化** - 自动保存，支持默认值
- **配置管理界面** - 按 F6 打开
- **优雅降级** - 未安装时其他 Mod 使用默认值

## 安装

1. 安装 [00HarmonyLoader](https://steamcommunity.com/sharedfiles/filedetails/?id=3716839341)（可选）
2. 复制到 `LocalMods/ModUIConfigHub/`
3. 启动游戏

## 开发者

### 注册配置

```csharp
ConfigAPI.Register("MyMod", "damage", 1.5f, "伤害倍率", "调整伤害");
```

### 读取配置

```csharp
float dmg = ConfigAPI.GetFloat("MyMod", "damage", 1.0f);
```

### 反射调用（零依赖）

复制 `ConfigAPIHelper.cs` 到其他 Mod：

```csharp
ConfigAPIHelper.TryInitialize();
float dmg = ConfigAPIHelper.GetFloat("MyMod", "damage", 1.0f);
```

## 快捷键

- **F6** - 打开/关闭配置管理界面

## 编译

```bash
cd CodeMods
dotnet build -p:GameManagedPath="你的游戏路径\DemonLordJustABlock_Data\Managed"
```

## 版本

- V1.0.0 - 配置 API + F6 管理界面
