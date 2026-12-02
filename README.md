# VpetAPI 多开补丁（VpetAPI Multi-Instance Port Patch）

源码仓库：https://github.com/TianYa-DAO/vpetapi-multiopen-patch

基于 [MadeSpark/Vpet.Plugin.VpetAPI](https://github.com/MadeSpark/Vpet.Plugin.VpetAPI) 的补丁分支：
让 VPet 桌宠多开时 VpetAPI 的 HTTP 端口从 52814 起自动递增分配，解决第二只桌宠因端口被占用
弹「VpetAPI HTTP 服务启动失败」的问题。

- 上游仓库：https://github.com/MadeSpark/Vpet.Plugin.VpetAPI
- 基于 commit：`0baff636354cdd20fafc5a61eae25854aceb5be6`（2026-10-12，refactor: 移除 Harmony 补丁改用独立 UI 同步兼容 .NET 10）
- 上游版本：ver 10030，gamever 11073；目标 VPet 1.0 build 11081 / VPet-Simulator.Core 1.1.0.50
- 本分支发布版本：ver 10030（补丁修订，见下文）

## 改动（两处）

1. **`LoadPlugin()` 端口自动递增**：原代码直接 `new HttpControlServer(stateController)`，端口写死 52814。
   现在从起始端口开始依次尝试 20 个端口（起始 ~ 起始+19），第一个能监听即使用；
   全部失败才弹窗，错误提示改为「已依次尝试端口 X-Y，全部无法监听」。
2. **新增 `ResolveStartPort()`**：读取环境变量 `VPETAPI_PORT` 覆盖起始端口（默认 52814），
   便于端口被系统占用或需要固定偏移的环境。

除 `VpetApiHttpPlugin.cs` 外，其余文件与上游 commit 一致（仅移除了仓库内的构建产物）。

## 构建

需要 .NET 8 SDK（Windows）：

```powershell
dotnet build -c Release
```

产物：`bin\Release\net8.0-windows\VPet.Plugin.VpetAPI.dll`。

制作可分发的 MOD 目录：`info.lps` + `icon.png` + `plugin\VPet.Plugin.VpetAPI.dll`。

## 安装

- 创意工坊订阅；或
- 把 MOD 目录放进 VPet 游戏根目录的 `mod` 文件夹（本地 MOD 不做工坊完整性校验）。

多开时：第一只占 52814，第二只 52815，第三只 52816 …… 最多尝试到 52833（20 个端口）。
**外部脚本请按 52814-52833 扫描端口**，不要只写死 52814。
设置环境变量 `VPETAPI_PORT` 可指定起始端口（扫描范围 = 起始端口 ~ 起始端口+19）。

## 接口

与原版一致，详见上游 README（本仓库保留为 `README.upstream.md`）。

## 许可证

Apache License 2.0，见 [LICENSE](LICENSE)。
本仓库基于 MadeSpark/Vpet.Plugin.VpetAPI，其 README 声明遵循 VPet 项目的 Apache License 2.0。

## 创意工坊发布要求（重要）

- 必须使用 VPet 内置的创意工坊上传工具上传/更新（不能手工上传 zip）。
- 代码插件 MOD 必须在物品描述中提供与发布版本对应的**完整源码链接**（如本仓库的 GitHub 地址）；
  发布版代码更新时，公开源码必须同步更新。
- 代码插件 MOD 必须保持评论区开放。
- 上传代码插件 MOD 的账号 Steam 游戏时长必须 **≥ 10 小时**（服务端校验，不足会返回
  LowPlayTimeForCodePluginMessage，客户端提示「Steam 游戏时长不足，暂不能上传包含代码的 MOD」）。
- Steam 物品名称与 MOD 名称需唯一，首个上传承诺后者不能复用同名。
