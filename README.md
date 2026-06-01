# GM MMO（客户端 + 服务端）

独立开发的 Unity 联机 ARPG Demo：**四进程 C# 服务端** + **HybridCLR / YooAsset 热更 Unity 客户端**。

```
mmo/  （本仓库）
├── README.md
├── Client/          ← Unity 2022 客户端工程
├── CenterServer/
├── LoginServer/
├── GateServer/
├── 03_GameServer/
└── Network/
```

## 架构

```
Unity Client (Client/)
    ↓ TCP + Protobuf
LoginServer (10120)   → 注册 / 登录
    ↓
CenterServer (10110)  → 选服、创角、MySQL 持久化
    ↓
GateServer (10140)    → 网关转发
    ↓
GameServer (10130)    → 世界逻辑、AOI、怪物 AI、战斗
```

## 技术栈

| 客户端 | 服务端 |
|--------|--------|
| Unity 2022 · C# | C# .NET Framework |
| HybridCLR 热更 | TCP + Protobuf |
| YooAsset Host 资源 | MySQL + SqlSugar |
| Luban 配置表 | Luban 配置表 |
| CharacterController · FSM | 四进程 + Session 路由 |

## 客户端（Client/）

> **Git 仓库里只提交客户端源码**（C# 脚本、HybridCLR、Editor 工具、工程配置）。  
> 美术、场景、Prefab、特效等大资源在本地 Unity 工程中，不推送 GitHub（体积过大）。

### 仓库内包含的客户端代码

| 路径 | 说明 |
|------|------|
| `Client/Assets/Boot/` | Boot 启动脚本（`Load.cs` 等，AOT） |
| `Client/Assets/GM_Game/scripts/` | 热更游戏逻辑（UI、网络、FSM、主城同步等） |
| `Client/Assets/Editor/` | HybridCLR / YooAsset / Shader 收集工具 |
| `Client/Assets/HybridCLRGenerate/` | AOT 泛型引用、link.xml |
| `Client/ProjectSettings/`、`Client/Packages/` | Unity 工程配置 |

本地完整工程请保留你的 Unity 项目目录；克隆本仓库后可将 `Client/` 与本地资源合并，或仅作代码阅读/简历展示。

### 环境

- Unity **2022.3 LTS**（与 `ProjectSettings/ProjectVersion.txt` 一致）
- Windows 64 位

### 首次打开

1. 用 Unity Hub 打开 `Client/` 文件夹（**不要**打开上一级 GM_Servers）
2. 等待导入完成（首次较慢，会生成 `Library/`，已在 `.gitignore` 中忽略）
3. 菜单 **Build → BuildDll**（HybridCLR 热更 DLL）
4. Build Settings 仅勾选 `Boot/Scene_Boot`，Host 模式配置见 `Assets/Boot/Load.cs`

### 与服务器联调

1. 先按下方「服务端」顺序启动四个进程
2. Unity 中 `_playMode` 设为 **HostPlayMode**，资源地址指向本地或你的 Host 服务器
3. 网络地址见 `Network/socket/com/NetDefine.cs`（默认 `127.0.0.1`）

### 发布流程（简要）

```
Build → BuildDll → YooAsset Force Rebuild → 上传 Bundles 到 Host → Clean Build EXE
```

改 `Assets/GM_Game/` 热更代码：**不必**重打 EXE；改 `Assets/Boot/`：**需要**重打 EXE。

---

## 服务端

### 环境

- Windows + Visual Studio 2019/2022
- MySQL 5.7+（库名 `gm_game`，CenterServer 首次运行可自动建表）

### 本地运行

1. 打开 `GM_Servers.sln`
2. 修改 `CenterServer/DB/DBMgr.cs` 中的 MySQL 连接字符串（**勿提交真实密码**）
3. 按顺序启动：
   - `CenterServer`
   - `LoginServer`
   - `GateServer`
   - `03_GameServer`

### 项目结构

| 目录 | 说明 |
|------|------|
| `CenterServer` | 中心服：账号、角色、数据库 |
| `LoginServer` | 登录服 |
| `GateServer` | 网关 |
| `03_GameServer` | 游戏逻辑服 |
| `Network` | 公共协议、Socket、Luban |

---

## 已实现功能

- 注册 / 登录 / 选服 / 创角 / 进世界
- 多人 AOI 同步（移动、状态、进出场）
- 怪物生成、巡逻、追击、攻击与伤害同步
- 背包、装备、技能升级等玩法
- 客户端热更资源下载与 GM_Game 热更程序集加载

---

## 克隆说明

- **不要**提交 `Client/Library/`、`Bundles/`、`HybridCLRData/`、本地 `Build/` 输出
- `Assets` 体积较大，若 push 失败请检查单文件是否超过 GitHub 100MB 限制，必要时使用 **Git LFS** 或精简美术资源后再公开

## License

个人学习 / 作品集项目。
