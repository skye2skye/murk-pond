# Murk · 一方小池塘

轻点水面，四条鱼会从池塘各处游来，各吃一粒。等一等，还能看到小龟爬上荷叶，晒一会儿太阳再潜回水下。

| 项目 | 体验方式 | 源码 |
| --- | --- | --- |
| **互动网页 · 浅水池** | [打开原版网页](https://luyining0311.github.io/murk-pond/web/) · Pond radio、池塘图鉴和气泡罐 | [网页](docs/web/index.html) |
| **桌面壁纸 · Windows 11 x64** | [在线预览](https://luyining0311.github.io/murk-pond/) · [下载桌面版 ZIP](https://github.com/luyining0311/murk-pond/releases/latest/download/MurkDesktop-Win11-x64.zip) · [版本记录](https://github.com/luyining0311/murk-pond/releases) | [桌面程序](desktop/) · [鱼池场景](docs/Pond.html) |

[English](#english)

[![水面上的睡莲、浮萍与游动的锦鲤](docs/preview.jpg)](https://luyining0311.github.io/murk-pond/)

## 互动网页 · 浅水池

[进入浅水池](https://luyining0311.github.io/murk-pond/web/)，点左侧 **Pond radio** 的播放键，用左右箭头切换轻雨、水下和夜曲。点右上角的放大镜可以查阅图鉴。按 **H** 隐藏界面，按 **Esc** 恢复。

网页和桌面都支持以下互动。

| 动作 | 池塘里的变化 |
| --- | --- |
| 单击或轻点 | 投喂锦鲤和小鱼 |
| 拖动 | 拨开水面和花瓣 |
| 双击或双点 | 锦鲤摆尾跃出水面 |
| 轻点右下方花苞 | 看睡莲慢慢开放 |

## 桌面壁纸 · Windows 11 x64

[预览壁纸](https://luyining0311.github.io/murk-pond/)时，点击底部声波按钮播放或暂停，用旁边的下拉菜单切换环境音。右下角可以隐藏控件，点右上角的水纹恢复。

1. 从 [Releases](https://github.com/luyining0311/murk-pond/releases/latest) 下载 **MurkDesktop-Win11-x64.zip**，选择“全部解压”。
2. 在解压后的文件夹中打开 **MurkDesktop.exe**。请保留旁边的三个 DLL 文件。
3. 按 **Win + D** 回到主屏桌面，在图标之间的空白处喂鱼。拖动时 Windows 的框选仍然有效。
4. 右键任务栏通知区的小鱼图标，打开 **环境音**，选择 **轻雨**、**水下**、**夜曲** 或 **关闭**。默认静音。月色、细雨画面和声音可自由搭配。暂停动画时，已选的声音会继续播放。
5. 选择“退出，恢复原壁纸”即可关闭。升级时先退出旧版，再打开新版本。

桌面版使用 [Microsoft Edge WebView2](https://developer.microsoft.com/en-us/microsoft-edge/webview2/)，默认不会随开机启动。应用未经代码签名。若系统安全策略限制运行，可直接[在浏览器里玩](https://luyining0311.github.io/murk-pond/)。不同 Windows 版本和桌面管理工具可能影响壁纸显示。

## English

- [Interactive web edition](https://luyining0311.github.io/murk-pond/web/) · Browse the field guide and use the arrows on Pond radio to switch soundscapes.
- [Desktop wallpaper preview](https://luyining0311.github.io/murk-pond/) · [Download for Windows 11 x64](https://github.com/luyining0311/murk-pond/releases/latest/download/MurkDesktop-Win11-x64.zip).

Tap to feed the fish, drag to make ripples, and double-tap to watch the koi leap. Touch the pink bud on the lower right to open a water lily. The controls toggle moonlight, rain, a turtle visit, ambient sound and a clear view.

For Windows, extract the entire ZIP and run **MurkDesktop.exe**. Keep the three DLLs alongside it. The pond sits behind the icons on your primary screen. Right-click the fish in the system tray and open **环境音** for Light rain, Underwater, Night song or Off. The desktop app is unsigned and requires WebView2. It does not add itself to startup.

## Project files

- [docs/web/index.html](docs/web/index.html) is the original standalone interactive website.
- [docs/Pond.html](docs/Pond.html) is embedded in the Windows app. [docs/index.html](docs/index.html) previews the wallpaper online.
- [desktop/Desktop.cs](desktop/Desktop.cs) hosts the scene behind Windows desktop icons. The app checks pointer position and left-clicks over desktop space. It does not send your input to a server.
- To build on Windows x64 with .NET Framework 4.8, extract [Microsoft.Web.WebView2 1.0.4402.50](https://www.nuget.org/packages/Microsoft.Web.WebView2/1.0.4402.50) and copy the Core and WinForms DLLs from `lib/net462` plus `WebView2Loader.dll` from `build/native/x64` into the repository root. Run `desktop/build.ps1` from PowerShell.
- WebView2 redistribution terms are in [third-party](third-party).
