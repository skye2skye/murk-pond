# Murk · 一方小池塘

[**打开鱼池**](https://luyining0311.github.io/murk-pond/)　·　[**下载 Windows 11 x64 壁纸**](https://github.com/luyining0311/murk-pond/releases/latest/download/MurkDesktop-Win11-x64.zip)　·　[版本记录](https://github.com/luyining0311/murk-pond/releases)　·　[English](#english)

轻点水面，四条鱼会从池塘各处游来，各吃一粒。等一等，还能看到小龟爬上荷叶，晒一会儿太阳再潜回水下。

[![水面上的睡莲、浮萍与游动的锦鲤](docs/preview.jpg)](https://luyining0311.github.io/murk-pond/)

## 玩一会儿

| 动作 | 池塘里的变化 |
| --- | --- |
| 单击或轻点 | 投喂锦鲤和小鱼 |
| 拖动 | 拨开水面和花瓣 |
| 双击或双点 | 锦鲤摆尾跃出水面 |
| 轻点右下方花苞 | 看睡莲慢慢开放 |

试试一起打开月色、细雨和声音，再按右下角的沉浸按钮。想找回菜单，点右上角的水纹。

## 把鱼池放在 Windows 桌面

1. 从 [Releases](https://github.com/luyining0311/murk-pond/releases/latest) 下载 **MurkDesktop-Win11-x64.zip**，选择“全部解压”。
2. 在解压后的文件夹中打开 **MurkDesktop.exe**。请保留旁边的三个 DLL 文件。
3. 按 **Win + D** 回到主屏桌面，在图标之间的空白处喂鱼。拖动时 Windows 的框选仍然有效。
4. 右键任务栏通知区的小鱼图标，可以开关细雨、月色和环境音，或选择“退出，恢复原壁纸”。

桌面版使用 [Microsoft Edge WebView2](https://developer.microsoft.com/en-us/microsoft-edge/webview2/)，默认不会随开机启动。应用未经代码签名。若系统安全策略限制运行，可直接[在浏览器里玩](https://luyining0311.github.io/murk-pond/)。不同 Windows 版本和桌面管理工具可能影响壁纸显示。

## English

[Play in your browser](https://luyining0311.github.io/murk-pond/) or [get the Windows 11 x64 wallpaper](https://github.com/luyining0311/murk-pond/releases/latest/download/MurkDesktop-Win11-x64.zip).

Tap to feed the fish, drag to make ripples, and double-tap to watch the koi leap. Touch the pink bud on the lower right to open a water lily. The controls toggle moonlight, rain, a turtle visit, ambient sound and a clear view.

For Windows, extract the entire ZIP and run **MurkDesktop.exe**. Keep the three DLLs alongside it. The pond sits behind the icons on your primary screen. Right-click the fish in the system tray to pause the animation or exit and reveal your previous wallpaper. The desktop app is unsigned and requires WebView2. It does not add itself to startup.

## Project files

- [docs/Pond.html](docs/Pond.html) contains the self-contained scene used by both versions. The browser controls live in [docs/index.html](docs/index.html).
- [source/Desktop.cs](source/Desktop.cs) hosts the scene behind Windows desktop icons. The app checks pointer position and left-clicks over desktop space. It does not send your input to a server.
- To build on Windows x64 with .NET Framework 4.8, extract [Microsoft.Web.WebView2 1.0.4402.50](https://www.nuget.org/packages/Microsoft.Web.WebView2/1.0.4402.50) and copy the Core and WinForms DLLs from `lib/net462` plus `WebView2Loader.dll` from `build/native/x64` into the repository root. Run `source/build.ps1` from PowerShell.
- WebView2 redistribution terms are in [third-party](third-party).
