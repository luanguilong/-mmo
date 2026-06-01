# GM MMO 游戏服务端

C# 多进程 MMO 游戏服务端，配合 Unity 客户端使用。独立开发，涵盖登录、选服、创角、进世界、移动同步、怪物 AI 与战斗等核心流程。

## 架构

```
Unity 客户端
    ↓
LoginServer (10120)  →  账号注册/登录
    ↓
CenterServer (10110) →  选服、创角、角色数据、MySQL 持久化
    ↓
GateServer (10140)   →  客户端与 GameServer 之间的网关转发
    ↓
GameServer (10130)   →  世界逻辑、AOI 同步、怪物 AI、战斗
```

## 技术栈

- **语言 / 框架**：C# (.NET Framework)、Visual Studio
- **网络**：自研 TCP 协议（Protobuf 生成 `RequestEntity` / `ResultEntity`）
- **数据库**：MySQL + SqlSugar（CenterServer）
- **配置表**：Luban（`Network/LubanManager`）
- **公共库**：`Network`（协议、Socket、工具类）

## 已实现功能

- 注册 / 登录 / 获取服务器列表
- 创建角色、开始游戏、进入世界
- 多人在线 AOI 同步（移动、状态、进出场）
- 怪物生成、巡逻、追击与攻击
- 伤害计算与受击同步
- 背包、装备、技能升级等基础玩法协议

## 环境要求

- Windows + Visual Studio 2019/2022
- MySQL 5.7+（数据库名 `gm_game`，首次运行 CenterServer 会自动建表）

## 本地运行

1. 用 Visual Studio 打开 `GM_Servers.sln`
2. 修改 `CenterServer/DB/DBMgr.cs` 中的 MySQL 连接字符串
3. 按顺序启动（每个项目设为「多个启动项目」或分别运行）：
   - `01_CenterServer`
   - `02_LoginServer`
   - `04_GateServer`
   - `03_GameServer`
4. Unity 客户端连接 `127.0.0.1`（端口见 `Network/socket/com/NetDefine.cs`）

## 项目结构

| 目录 | 说明 |
|------|------|
| `CenterServer` | 中心服：账号、角色、数据库 |
| `LoginServer` | 登录服 |
| `GateServer` | 网关服 |
| `03_GameServer` | 游戏逻辑服 |
| `Network` | 公共网络库、协议、Luban 配置 |

## 说明

本仓库为服务端代码。Unity 客户端为独立工程，未包含在此仓库中。
