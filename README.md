# uma-il2cpp-dump

用 GitHub Actions 跑 Il2CppDumper：719 build 的 `libil2cpp.so`（从公开分片仓库拼回 config.apk 后解出）+ 12-05 备份的 `global-metadata.dat`（v31，43.3MB）。

- `meta_001.bin` / `meta_002.bin`：metadata 的 32MB 切片
- workflow `il2cpp-dump`：拼 metadata → 拉分片仓库拼 config.apk → 解出 libil2cpp.so → 源码构建 Il2CppDumper → 跑 → 上传 `dump-out` artifact（out/ + dump.log）
