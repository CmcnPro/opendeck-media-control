# OpenDeck 媒体控制

[English](README.md) | 简体中文

Windows 媒体控制插件，提供七个独立按键：播放、暂停、停止、快进 10 秒、快退 10 秒、上一集、下一集。上一集和下一集对应 Windows 的上一曲 / 下一曲命令。

## 功能

- 提供独立的播放、暂停、停止、上一曲和下一曲动作。
- 在播放器报告的可跳转范围内，向前或向后跳转 10 秒。
- 控制 Windows 当前媒体会话，无需在插件中指定播放器。
- 跟随 OpenDeck 的 English 或简体中文语言设置。

## 下载与安装

1. 从 [GitHub Releases](https://github.com/CmcnPro/opendeck-media-control/releases) 下载 `media-win-x64.zip`。Windows x64 版本为自包含构建，无需另行安装 .NET。
2. 完全退出 OpenDeck（包括系统托盘），解压后将其中的 `com.local.mediacontrol.sdPlugin` 文件夹复制到 `%APPDATA%\opendeck\plugins\`。更新时先备份旧插件目录中需要保留的文件，再用解压出的文件夹替换旧目录。
3. 重新启动 OpenDeck，将需要的动作添加到按键。按键设置由 OpenDeck 保存，不在插件目录中。

## 安装与使用

先在本目录按下方命令发布插件，再运行 `powershell -ExecutionPolicy Bypass -File .\install.ps1`，将插件复制到 `%APPDATA%\opendeck\plugins\com.local.mediacontrol.sdPlugin`。然后完全退出 OpenDeck（含托盘），重新打开，在「Media Control」分类中把需要的动作拖到设备上。安装脚本不会覆盖已安装的插件；更新时请重新发布，完全退出 OpenDeck，备份并移除旧插件目录，再运行安装脚本。删除前请备份需要保留的日志等文件。

插件控制 Windows **当前媒体会话**，不固定到某一个播放器。如果同时打开多个播放器，由 Windows 选择当前会话。请先在目标播放器中开始播放，使其成为活动媒体会话。

快进、快退通过移动播放进度实现，步长为 10 秒，并限制在播放器报告的可跳转区间内。停止不会替代为暂停；每个动作都要求播放器实现对应的 Windows 系统媒体接口。不支持该操作、没有当前会话或请求失败时，按键显示警告。直播流、某些网页播放器、DRM 内容可能不支持跳转或停止。无法保证能控制所有应用。

需要 Windows 10 版本 2004（19041）或更新版本及 **.NET 10 Windows Desktop Runtime x64**。插件与应用切换插件相互独立。

## 语言

插件跟随 OpenDeck 的语言设置，支持 English 和简体中文；其他语言回退到 English。切换语言后必要时重启 OpenDeck。目前 OpenDeck 直接使用 manifest 中的分类标题，因此分类标题保持英文。

## 已测试环境

以下是本机自动测试使用的环境，并非完整兼容性列表：

| 项目 | 环境 |
| --- | --- |
| 操作系统 | Windows 11 Pro x64，构建号 26300.10251 |
| .NET SDK | 10.0.203 |
| .NET Windows Desktop Runtime | 已安装 10.0.7 和 10.0.16 |
| Node.js | 26.12.1 |
| OpenDeck | 已安装 2.14.3；协议测试使用模拟宿主，而非运行中的 OpenDeck |
| 设备 | Mirabox M18 是目标设备；上述自动测试未验证实体设备 |

自测使用模拟媒体会话，已通过七个动作的分发和跳转边界测试；协议测试已通过注册、访问 Windows 媒体管理器和未知动作报警检查。这些测试未验证实际播放器的播放控制。

## 构建和测试

以下命令均在本插件目录执行。发布的可执行文件和依赖不纳入 Git；克隆仓库后需要先执行 `dotnet publish` 才能安装或测试。

```powershell
dotnet publish .\src\MediaControl.csproj -c Release -r win-x64 --self-contained false -o .\plugin\com.local.mediacontrol.sdPlugin
.\plugin\com.local.mediacontrol.sdPlugin\MediaControl.exe --self-test
node .\tests\protocol.cjs
```

自动测试覆盖七个动作的分发、跳转边界、注册与失败提示；不会操作实际播放器。实际兼容性需要在播放器及 M18 上测试。异常写入插件目录的 `plugin.log`。

## 发布新版本

推送版本标签（例如依次执行 `git tag v1.2.0` 和 `git push origin v1.2.0`）后，GitHub Actions 会构建自包含的 Windows x64 ZIP 并发布 GitHub Release。包含 `-` 的标签会标记为预发布。打标签前请更新 manifest 版本号。

## 许可证

本项目采用 [GNU Affero General Public License v3.0 only](LICENSE)（AGPL-3.0-only）许可证。
