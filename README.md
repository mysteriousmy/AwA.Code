# AwA.Code 0.1.15 · Linux 桌面回归用例

使用 .NET SDK 11.0.100、Linux x64 NativeAOT，应用基线为 `6070bd4`。两个修复各自基于同一份主线源码和仓库锁定的 AwAUI 版本。该分支只保存演示和样例。

## 图片预览

[前后对照录像](preview.mp4) · [动画预览](preview.gif) · [SVG 样例](Preview.svg)

在 Xvfb 中用原版打开 `Preview.svg` 并选择适应窗口，程序因 `System.InvalidProgramException` 退出，录屏出现黑屏。切换到 `3f1559d`，对相同文件重复切换适应窗口与原始大小。缩放率取决于视口尺寸，检查重点是图片比例、缩放可逆和进程保持运行。

## 宿主选择

在同一测试环境同时提供 `WAYLAND_DISPLAY` 和 `DISPLAY`。每轮单独启动编辑器并打开 [Motion.cs](hosts/Motion.cs)。`origin` 表示原版，`pick` 表示 `494d499`。

| 环境变量 `AWAUI_LINUX_BACKEND` | 原版 | 修改后 |
| --- | --- | --- |
| 未设置 | GTK | [GTK](hosts/gtk.png) |
| `wayland` | GTK | [原生 Wayland](hosts/wayland.png) |
| `x11` | GTK | [原生 X11](hosts/x11.png) |

通过 Sway 窗口树读取 `app_id`，X11 通过 `xprop` 读取 `WM_CLASS`。三者使用同一套编辑器界面，具体宿主以[窗口标识记录](hosts/results.txt)为准。应用默认继续使用可用的 GTK 宿主，以便加载 WebKitGTK。
