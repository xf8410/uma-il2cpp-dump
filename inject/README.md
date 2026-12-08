# inject/ —— 响应替换层

`resp_inject.rs` 是 `hachimi_ura_plugin` 的一个模块（`mod resp_inject;`），不是独立 crate。

## 它解决什么

官方 UI 是 Unity 预制体 + C# 代码自己拼的，复刻没有意义。官方客户端启动后按自己的流程
请求 `/tool/start` → `/load/index` → `/home/index`，只要这些响应能满足，官方引擎就会把
标题页、主页、立绘、模型全部摆回原位——**我们一行 UI 代码都不用写**。

落点：`Gallop.HttpHelper.DecompressResponse(byte[]) -> byte[]`，这是解压后响应体回到 C# 的
唯一出口。在这里按 URL 顶掉 body。

## 接进主 crate 的四处

```rust
mod resp_inject;                                  // 1) 模块声明
let _ = resp_inject::reload();                    // 2) hachimi_init_v3 里，start_http_server() 之后
if let Some(body) = replacement {                 // 3) decompress hook 的返回值
    out = resp_inject::apply(decompressed, &body);
}
// 4) 路由：/api/inject/{status,reload,toggle,rule,seed,pending/clear}
//    并加进 BOOT_SAFE_EXACT，否则开机阶段被拦
```

## 规则

- 目录：`/sdcard/Android/data/jp.co.cygames.umamusume/files/uma_so/inject/`
- 文件名即端点：`tool__start.json` → `/tool/start`
- **只写业务路径**，不要带 `/umamusume/<版本>`，模块会剥掉版本段
- 匹配是**等值**：`/load/index` 不会再去吃 `/single_mode/load/index`

## 归一化顺序（少一步就静默漏命中）

```
去 scheme+host → 去 ?query → 去 #fragment → 去尾斜杠 → 剥 /umamusume/<版本>
```

## 调试

```bash
curl -s http://127.0.0.1:18765/api/inject/status     # 规则数、命中数、pending 列表
curl -s "http://127.0.0.1:18765/api/inject/toggle?on=1"
curl -s http://127.0.0.1:18765/api/inject/seed      # 把本次抓到的响应按端点落盘
```

日志（`logcat -s Unity | grep resp_inject`）：

```
resp_inject: hit exact=/tool/start rule=/tool/start bytes=4211
resp_inject: hit-but-off exact=/tool/start rule=/tool/start
resp_inject: miss exact=/load/index (rules=37)
```

## 边界

只换 body 不换头（`sid`、`result_code`、`data_headers` 得自带且正确）；默认关闭，
`toggle?on=1` 才生效；任何异常都退回原响应（hook 内 `catch_unwind`）。
