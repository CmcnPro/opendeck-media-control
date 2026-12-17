# OpenDeck Media Control

English | [简体中文](README.zh-CN.md)

A Windows media control plugin for [OpenDeck](https://github.com/nekename/OpenDeck), providing seven independent actions: Play, Pause, Stop, Forward 10 Seconds, Rewind 10 Seconds, Previous Track, and Next Track. Previous and Next send the corresponding Windows media commands.

## Features

- Separate Play, Pause, Stop, Previous Track, and Next Track actions.
- Seek forward or backward by 10 seconds within the player's reported seekable range.
- Control the current Windows media session without selecting a player in the plugin.
- Follow OpenDeck's English or Simplified Chinese language setting.

## Requirements

- Windows 10 version 2004 (build 19041) or later, OpenDeck, and a supported device.
- .NET 10 Windows Desktop Runtime x64 for the framework-dependent build below.
- .NET 10 SDK to build from source; Node.js is needed only for the protocol test.

## Download and install

1. Download `media-win-x64.zip` from [GitHub Releases](https://github.com/CmcnPro/opendeck-media-control/releases). The Windows x64 build is self-contained and does not require a separate .NET installation.
2. Completely exit OpenDeck, including the system tray. Extract the archive and copy the enclosed `com.local.mediacontrol.sdPlugin` folder into `%APPDATA%\opendeck\plugins\`. For updates, back up any files you want to keep in the old plugin folder, then replace it with the extracted folder.
3. Restart OpenDeck and add the desired action to a key. Existing key settings are stored by OpenDeck, not in the plugin folder.

## Build and install from source

Run these commands in this plugin's directory in PowerShell:

```powershell
dotnet publish .\src\MediaControl.csproj -c Release -r win-x64 --self-contained false -o .\plugin\com.local.mediacontrol.sdPlugin
powershell -ExecutionPolicy Bypass -File .\install.ps1
```

The installer copies the plugin to `%APPDATA%\opendeck\plugins\com.local.mediacontrol.sdPlugin` and will not overwrite an existing installation. Completely exit OpenDeck, including the system tray, and restart it. Drag actions from **Media Control** onto your device's keys.

To update, rebuild, completely exit OpenDeck, back up and remove the existing plugin directory, then run the installer again. The installer does not provide an in-place update. Back up any logs or other files you wish to keep before removing the directory.

## Usage and limitations

The plugin controls the **current Windows media session**, not a specific player. When multiple players are open, Windows chooses the current session. Start playback in the desired player first so it becomes an active media session.

Forward and Rewind move the playback position by 10 seconds, bounded by the player's reported seekable range. Stop is not replaced with Pause. Each action requires the player to support the corresponding Windows media operation. The key shows an alert if the operation is unsupported, no current session exists, or the request fails. Live streams, some web players, and DRM content may not support seeking or stopping; compatibility with every app is not guaranteed.

## Language

The plugin supports English and Simplified Chinese, following OpenDeck's language setting. Other languages fall back to English. Restart OpenDeck if needed after changing the language. OpenDeck currently displays plugin category names from the manifest, so the category remains in English.

## Tested environment

The following local environment was used for the automated tests; it is an example of what was tested, not a complete compatibility list:

| Component | Environment |
| --- | --- |
| OS | Windows 11 Pro x64, build 26300.10251 |
| .NET SDK | 10.0.203 |
| .NET Windows Desktop Runtime | 10.0.7 and 10.0.16 installed |
| Node.js | 26.12.1 |
| OpenDeck | 2.14.3 installed; protocol tests use a mock host, not the running application |
| Device | Mirabox M18 is a target device; physical-device behavior was not verified by these automated tests |

The self-test passed for seven-action dispatch and seek boundaries using a fake media session. The protocol test passed for registration, access to the Windows media manager, and an unknown-action alert. Neither test verifies playback control in a real player.

## Tests

After publishing, run:

```powershell
.\plugin\com.local.mediacontrol.sdPlugin\MediaControl.exe --self-test
node .\tests\protocol.cjs
```

The automated tests cover dispatch of all seven actions, seek boundaries, registration, and failure alerts; they do not control a real player. Test player compatibility and device behavior manually. Exceptions are written to `plugin.log` in the plugin directory.

## Publishing a release

Push a version tag (for example, `git tag v1.2.0` followed by `git push origin v1.2.0`) to build a self-contained Windows x64 ZIP and publish it as a GitHub Release. Tags containing `-` are marked as prereleases. Update the manifest version before tagging.

## License

This project is licensed under the [GNU Affero General Public License v3.0 only](LICENSE) (AGPL-3.0-only).
