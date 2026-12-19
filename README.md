# MSIInstaller

适用于部分无法直接双击运行 `.msi` 安装包的 Windows 电脑，通过封装 Windows 官方 `msiexec` 实现正常安装流程。


---

## 应用信息

直接打开 MSIInstaller.exe 可以选择安装文件。传入 MSI 文件时沿用 Windows Installer 安装流程。应用信息依次为「检查更新」「开放源代码许可」「隐私政策」「关于应用」。许可和隐私政策均可离线阅读。

点击「检查更新」会按上次选择的正式版或预发行版通道查询一次 GitHub Releases。切换通道只保存选择，点击弹窗内的「检查更新」可重新查询。发现新版后，点击「下载更新」会用浏览器打开安装包直链。没有匹配的安装包时，可点击「查看发行页」。

Windows 工作流从 src 目录构建便携程序，使用模拟发行记录检查界面和版本选择。旧安装版的文件关联配置由原安装程序维护。

## ✨ 功能特点

- 支持双击 `.msi` 文件直接安装
- 支持拖拽 `.msi` 到程序上安装
- 自动调用 Windows Installer (`msiexec`)
- 自动请求管理员权限，兼容性更强
- 同时提供安装版与免安装便携版

---

## 📦 版本说明

### 🔧 安装版（推荐）

适合长期使用，一次安装后系统级生效。

功能：

- 自动接管 `.msi` 默认打开方式
- 双击即可进入安装流程
- 支持卸载并恢复系统默认行为

使用方式：

1. 在 [Releases](https://github.com/Chengeeker/MSIInstaller/releases) 下载安装版 `MSIInstaller-Setup.exe`
2. 双击安装完成
3. 之后直接双击任意 `.msi` 文件即可安装

---

### 📁 免安装便携版

适合临时使用或无管理员权限环境。

使用方式：

1. 在 [Releases](https://github.com/Chengeeker/MSIInstaller/releases) 下载 `MSIInstaller.exe`
2. 手动绑定 `.msi` 默认打开方式：

   - Windows 设置 → 应用 → 默认应用 → 按文件类型选择
   - 找到 `.msi` → 选择 `MSIInstaller.exe`

   或：

   - 右键 `.msi` → 打开方式 → 选择 `MSIInstaller.exe`

3. 双击 `.msi` 即可安装

---

## ⚙ 工作原理

```text
msiexec /i "yourfile.msi"
```
