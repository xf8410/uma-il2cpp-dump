# 赛马娘日服 · 官方域名与代理白名单（活进程内存实测）

采集时间：2026-12-09 10:20 CST
采集方式：插件 `/debug/mem_scan_hex`（在 `jp.co.cygames.umamusume` 进程内扫 ASCII）→ `/il2cpp/read_mem` 读上下文
**不是抄文档，是从内存里挖出来的。**

## 一、验证过的域名

| 域名 | 用途 | 证据 |
|---|---|---|
| `api.games.umamusume.jp` | 游戏 API（信封协议走这里） | 命中 4 处，读出完整 `https://api.games.umamusume.jp` |
| `prd-info-umamusume.akamaized.net` | 公告 / info | 命中 4 处，读出完整主机名 |
| `umamusume.jp` | 通配，覆盖 `api.games.umamusume.jp` 等所有子域 | 由上一条推导 |
| `prd-storage-app-umamusume.akamaized.net` | 热更资源（Akamai） | 内存只命中 1 处片段，未取到完整串 |
| `prd-storage-game-umamusume.akamaized.net` | 游戏资源（Akamai） | 同上 |
| `api-common01.cygames.jp` | Cygames 公共 API（账号/common） | 命中并读出，位于 libc_malloc 区 |

复现命令：

```bash
# 十六进制 = ASCII 的 hex
GET /debug/mem_scan_hex?hex=6170692e67616d65732e756d616d7573756d652e6a70   # "api.games.umamusume.jp"
GET /debug/mem_scan_hex?hex=756d616d7573756d652e6a70                        # "umamusume.jp"
GET /debug/mem_scan_hex?hex=616b616d61697a6564                              # "akamaized"
GET /il2cpp/read_mem?addr=0x<命中地址-64>&size=192
```

## 二、当前网络状态（实测）

```
网易UU加速器   已停（am force-stop com.netease.uu；进程 0，tun0 消失）
BlackHole      已停
NekoBox        运行中（moe.nb4a），未连接
出口 IP        101.25.144.242  石家庄 / Hebei / CN / AS4837 联通
官方响应       https://api.games.umamusume.jp/ → HTTP 403 Access Denied（Akamai 边缘按 IP 拦）
```

## 三、NekoBox 里的日本节点状态（实测）

```
🇯🇵 日本 | JPN #4   VLESS   不可用
🇯🇵 日本 | JPN #5   VLESS   不可用
🇯🇵 日本 | JPN #6   VLESS   超时
🇯🇵 日本 | JPN #7   VLESS   超时
```

四个全死 → **先更新订阅（长按「WB-自动订阅」卡片 → 更新），再选可用节点**。

## 四、推荐配置：分应用代理（比域名表省事）

```
NekoBox → 设置 → 路由 / 分应用代理 → 白名单
→ 勾选 jp.co.cygames.umamusume
```

## 五、若坚持域名路由（NekoBox / v2rayNG 通用）

```json
{
  "domainStrategy": "AsIs",
  "rules": [
    { "type": "field",
      "domain": ["domain:umamusume.jp",
                 "domain:prd-info-umamusume.akamaized.net",
                 "domain:prd-storage-app-umamusume.akamaized.net",
                 "domain:prd-storage-game-umamusume.akamaized.net",
                 "domain:cygames.jp"],
      "outboundTag": "proxy" }
  ]
}
```

**为什么用 `AsIs` 而不是 `IPIfNonMatch`**：本地 DNS 被污染时 `IPIfNonMatch` 拿到的是污染 IP，域名规则会静默失效；
`AsIs` 把域名原样交给代理端解析，绕开这个问题。若客户端支持「remote DNS / DNS 走代理」，两种策略都行。

## 六、验证信封是否被官方接受（关键一步）

裸 GET 只会得到 403，**不能**用来判断信封对错。必须走完整信封：

```bash
node ~/uma_meta/wire/cli2.mjs tool_get_server_time \
  --host api.games.umamusume.jp --port 443 --prefix /umamusume/ \
  [--proxy http://127.0.0.1:PORT]

# 判定：
#   result_code = 1        → 信封/加密/版本常量全对，2.33.5 可通
#   维护类错误码            → 信封对，服务器在维护
#   HTTP 403 / 解密失败     → 才是算法或版本常量的问题
```
