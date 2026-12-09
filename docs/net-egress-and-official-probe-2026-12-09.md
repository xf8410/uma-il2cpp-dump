# 网络出口切换与官方接口首测记录（2026-12-09 10:20–11:45 CST）

目标：把出口切到日本，然后对 `api.games.umamusume.jp` 发一条只读请求，用以区分
「信封/加密错」与「服务器维护」，为 2.33.5 的协议常量验证开路。

---

## 一、出口切换过程（全部实机操作）

| 步骤 | 操作 | 结果 |
|---|---|---|
| 1 | `am force-stop com.netease.uu`（网易UU加速器） | 进程 0 个，`tun0` 消失 |
| 2 | `am force-stop com.blackhole.hd1763494114`（黑洞） | 已停 |
| 3 | NekoBox `moe.nb4a` 打开 → 菜单「更新当前组订阅」 | `WB-自动订阅: 更新了 256 个节点` |
| 4 | 搜索「日本」检查可用性 | 日本2/3/4 不可用，日本 超时 → **订阅里的日本节点全死** |
| 5 | 导入朋友给的 Hysteria2 节点（名称 `uma1-hy2-ipv6`，主机 `uma1.erohime.top:17329`，SNI 同名，密码已脱敏不入库） | NekoBox「已添加 1 个配置」，类型 Hysteria2 |
| 6 | `appops set moe.nb4a ACTIVATE_VPN allow` | `ACTIVATE_VPN: allow` |
| 7 | 选中该节点 → 点右下圆形「连接」 | 状态 `已连接` |

## 二、出口验证

```
切换前：101.25.144.242   Shijiazhuang / Hebei / CN / AS4837 CHINA UNICOM
切换后：45.192.197.227   Tokyo / Tokyo / JP / AS401615 ACCK LLC     ✅
```

## 三、对官方接口的两次探测（关键对照）

### 探测 A：CN 出口（未过代理）

```
GET https://api.games.umamusume.jp/
→ HTTP 403  text/html  "Access Denied ... You don't have permission to access
   http://api.games.umamusume.jp/ on this server."
GET https://api.games.umamusume.jp/umamusume/tool_get_server_time
→ 同样 403
```

判读：**Akamai 边缘按 IP 直接拒绝**（geo-block），请求根本没到源站。

### 探测 B：JP 出口（Hysteria2 节点）+ 完整信封

用自研信封客户端 `wire/cli2.mjs`（X25519 + AES-256-CTR 头 + AES-128-GCM body）：

```
POST /umamusume/tool_get_server_time                              → 504
POST /umamusume/2.33.5/tool_get_server_time                       → 504
POST /umamusume/2.33.4/tool_get_server_time                       → 504
共同响应：HTTP 504  280 B  text/html
body = "<HTML><HEAD><TITLE>Error</TITLE></HEAD><BODY>An error occurred ..."
```

判读：**IP 关已过**（403 → 504），请求到达 Akamai 边缘但转不到 origin。
结合用户说明「服务器在维护」，504 是维护期的正常表现。
⇒ **此刻无法用 504 判断信封对错**，必须等开服后重测。

> 另一个可能因素：路径前缀（是否带版本段）与必带头部（`APP-VER`/`RES-VER`/`Device`/`ViewerID`）
> 尚无从核对——`.so` 里搜 `2.33.5`、`APP-VER`、`RES-VER`、`Device-SubType` **全部 0 命中**，
> 说明这些是运行时拼出来的，只能靠抓包。

## 四、版本常量现状

| 常量 | 来源 | 状态 |
|---|---|---|
| `APP-VER` = `2.33.5` | `dumpsys package` → `versionName` | ✅ 已确认（静态可得） |
| `RES-VER` = `10021300:xxxx` | 启动时从资源版本/CDN 取 | ❌ 待抓包（`.so` 内无该串） |
| `tail20`（每版本 KDF 常量） | 客户端内常量 / 抓包 | ⚠️ 手上是旧版本值，需按 2.33.5 复核 |
| `Device` / `Device-SubType` | 请求头 | ⚠️ 需抓一次真实请求 |

## 五、插件状态时间线（本轮）

```
10:14  游戏运行中，/status = {"game_initialized":false,"phase":"boot"}
10:15  /api/auth/toggle?on=1 → enabled=true, hooks_installed=true
        SetRequestHeader @0x70ca0369bc / GetResponseHeader @0x70ca036b34
10:16  /api/sniff → enabled=true, requests=[]（尚无请求）
10:4x  /status 超时 → ECONNRESET → ECONNREFUSED
11:4x  进程列表无 jp.co.cygames.umamusume，18765 无监听（游戏已退出）
```

插件在启用 auth hook 后出现 HTTP 线程无响应，随后随游戏退出。
下次启动时建议：**先只在开服瞬间开 hook**，抓完立即 `toggle?on=0`，避免长时间挂着。

## 六、下次开服的验证清单（按顺序）

```bash
# 0) 出口确认
curl -s https://ipinfo.io/json | grep -E '"country"|"city"'      # 期望 JP / Tokyo

# 1) 起游戏 + 确认插件
curl -s 127.0.0.1:18765/status

# 2) 开抓包（只在需要时开）
curl -s "127.0.0.1:18765/api/auth/toggle?on=1"
curl -s 127.0.0.1:18765/api/sniff        # 期望出现第一条 /umamusume/... 请求

# 3) 用抓到的真实路径/头部，对官方重发信封
node ~/uma_meta/wire/cli2.mjs tool_get_server_time --host api.games.umamusume.jp --prefix /umamusume/

# 判定
#   result_code=1        → 信封正确，2.33.5 可通
#   维护/业务错误码        → 信封正确，仅业务被拒
#   403                  → IP 又被拦（节点掉了）
#   504 + 维护           → 仍未开服
```
