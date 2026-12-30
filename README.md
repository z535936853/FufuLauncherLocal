# fufulauncherlocal

FufuLauncher **1.7.3.0 LocalV4**（本地版 / 离线版）的反编译源码，用于后续排查与开发。

## 来源

| 项 | 值 |
| --- | --- |
| 程序 | `E:\Game\FufuLauncher.LocalV4\FufuLauncher.exe` |
| 主程序集 | `FufuLauncher.dll`（12143616 字节，构建时间 2026-12-23 22:40） |
| 版本 | `1.7.3.0`（LastAppVersion / LastAnnouncedVersion） |
| 反编译工具 | ILSpyCmd 9.1.0.7988（`ilspycmd -p`） |
| 反编译时间 | 2026-12-30 |

`src/FufuLauncher/` 是 ILSpy 以“工程模式”导出的产物（1297 个文件，约 13 MB）。

## 重要限制

- **不能直接编译运行**。原始 `.xaml` 已被编译进 `FufuLauncher.pri` / `*.xbf`，反编译只能得到 `*_obj1_Bindings`、`XamlTypeInfo` 这类生成代码，UI 布局源不可还原。
- `FufuLauncher.csproj` 是 ILSpy 自动生成的壳，缺少真实工程里的资源、XAML 编译项、签名与发布配置。
- 随附插件 `Plugins/FuFuPlugin/FufuLauncher.UnlockerIsland.dll` 是**原生（非托管）DLL**，ILSpy 无法反编译（`PE file does not contain any managed metadata`），因此未纳入本仓库。
- 反编译代码仅作**阅读 / 定位 / 移植参照**，变量名如 `flag4`、`text`、`num` 等为 ILSpy 生成，非原作者命名。

## 目录

```
src/FufuLauncher/
  FufuLauncher.Services/      启动、注入、账号、插件、MiHoYo 相关服务
  FufuLauncher.ViewModels/    页面 ViewModel（MainViewModel 里是启动入口）
  FufuLauncher.Views/         XAML 生成代码（无布局源）
  FufuLauncher.Data/          EF Core 实体、迁移（LocalSettings / Metadata）
  FufuLauncher.Helpers/       AppPaths、注册表快照、序列化、补丁工具
  FufuLauncher.Tray/          托盘
```

## 已知问题 #1：BetterGI 联动启动失效（已定位）

现象：高级设置里 `IsBetterGIIntegrationEnabled` / `IsBetterGICloseOnExitEnabled` 打开，启动游戏后 BetterGI 完全不启动，界面上也没有任何提示。

定位结论：**这份构建里联动启动的调用被删掉了，方法变成死代码。**

| 位置 | 说明 |
| --- | --- |
| `FufuLauncher.Services/GameLauncherService.cs:509` | `LaunchBetterGIAsync` 定义（读开关 → 延迟 → `Process.Start("bettergi://start")`） |
| `FufuLauncher.Services/GameLauncherService.cs:827-831` | `gamePid > 0` 分支只调用了 `NotifyGameStarted` / FPS 遮罩 / 截图服务，**没有**调用 `LaunchBetterGIAsync` |
| `FufuLauncher.Services/GameLauncherService.cs:482` | “附加程序” `LaunchAdditionalProgramAsync` 同样没有任何调用点 |
| `FufuLauncher.Services/GameLauncherService.cs:` `StopBetterGIAsync` | 仅由 `GameSessionService.StopGameAsync` 调用（停止游戏/退出时杀 BetterGI） |

验证过程（运行时证据）：

- 把 `bettergi://` 协议临时指向日志探针后启动游戏：协议**一次都没被调用** → 不是协议注册问题（该协议本身可正常拉起 BetterGI 0.69）。
- 把 `BetterGIStartupDelaySeconds` 改为 0 后重试：依旧无调用 → 不是延迟 + CancellationToken 取消的问题。
- 反编译确认 `LaunchGameAsync` 调用链：`MainViewModel.LaunchGameAsync`(`:2743`) → `GameLauncherService.LaunchGameAsync` → `WaitGenshinStartAsync` → 拿到 PID → 只做 FPS/截图。

参考：上游早期版本（1.4.0.2 源码、1.7.1.1 源码）在 `gamePid > 0` 分支里都有 `_ = LaunchBetterGIAsync(cancellationToken);`，说明这是 1.7.3 LocalV4 构建的回归/裁剪。

### 可选修复方向

1. IL 补丁：在 `GameLauncherService` 的 `LaunchGameAsync` 状态机 `MoveNext` 中，`NotifyGameStarted` 之前注入 `LaunchBetterGIAsync(default(CancellationToken))` 调用（需备份 DLL，升级会覆盖）。
2. 外部守护进程：监听 `YuanShen.exe` 出现 → `bettergi://start`；游戏退出 → 结束 `BetterGI.exe`。
3. 重建可编译工程后从源码修复（工作量最大，但最干净）。

## 已应用的修复：IL 补丁（方案 1，2026-12-30）

- 目标文件：`E:\Game\FufuLauncher.LocalV4\FufuLauncher.dll`
- 注入点：`FufuLauncher.Services.GameLauncherService/<LaunchGameAsync>d__46::MoveNext`，`if (gamePid > 0)` 分支的首条语句（`_quickFpsHotkeyService.NotifyGameStarted()` 之前）插入：
  `LaunchBetterGIAsync(default(CancellationToken))` 的 fire-and-forget 调用
- 补丁工具源码：[tools/bgi-patch/Patch.cs](tools/bgi-patch/Patch.cs)（依赖 dnlib，用 Framework csc 编译即可，无需 .NET SDK）

编译与执行：

```powershell
csc /target:exe /out:patch.exe /r:dnlib.dll Patch.cs
.\patch.exe <原始 FufuLauncher.dll> <输出 FufuLauncher.dll> [preserve|plain]
```

关键坑：新增本地变量必须使用 **ValueTypeSig**（直接取 `LaunchBetterGIAsync` 方法签名的参数类型 `bgi.MethodSig.Params[0]`），
若用 `TypeRef.ToTypeSig()` 会写成 ClassSig，运行时报
`Could not load type 'System.Threading.CancellationToken' from assembly 'FufuLauncher'`。

备份与回滚：

- 原始 DLL 备份：`E:\Game\FufuLauncher.LocalV4\_patch_backup\FufuLauncher.dll.orig`
- 回滚：把备份覆盖回 `FufuLauncher.dll` 即可
- 注意：启动器升级/重装会覆盖补丁，需要重新打

验证结果（2026-12-30 13:44）：

- 点击「启动游戏」→ `YuanShen.exe` 13:44:08 启动 → `BetterGI.exe` 13:44:12 自动启动（窗口标题「更好的原神」）
- 当前 `BetterGIStartupDelaySeconds` = 0（排查时为验证假设改的，可在高级设置里调回）
- `bettergi://` 协议未被修改，仍指向 `E:\download\BetterGI_v0.51.0\BetterGI\BetterGI.exe`（实为 0.69.0）


## 后续开发备忘

- 目标框架：.NET 8 + WinUI 3 / Windows App SDK（工程内可见 `Microsoft.WinUI`、`Microsoft.WindowsAppRuntime`、`app.manifest`）。
- 数据目录：`LocalSettings.db`（EF Core + SQLite）存全部设置，路径由 `%LOCALAPPDATA%\FufuLauncher.Local\Settings\paths.json` 指向 `E:\Game\fufuData`。
- 设置读写：`FufuLauncher.Services/LocalSettingsService.cs`（JSON 值，字符串带引号，布尔为裸 `true`/`false`）。
