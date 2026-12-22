# recovery719/scripts 说明

本目录保存 719 合成 metadata 与字符串字面量解密的脚本。脚本中的绝对路径当前按 `/home/user/work/...` 写死，换机器复现时请统一替换输入/输出路径。

## 构建顺序

1. `build_719_metadata_v3.py`：解析 `dump.cs` + 运行时表，生成 synthetic metadata v31。
2. `inject_literals_719.py`：注入 `strlit_719_dec.bin` / `literal_719_dec.bin`。
3. `inject_enum_defaults.py`：注入枚举常量。
4. `inject_fields_defaults.py`：注入字段/常量默认值。
5. `patch_typedef_layout.py`：修复值类型布局标志。
6. `restore_vtable_and_slots.py`：恢复 vtable、interfaceOffsets、method slot。
7. `patch_719_race_metadata.py`：对 Race/RaceInstance 同名 helper 类型误指、RaceInfo 方法/参数类型、以及 `RaceReplayCheckInfoDaily::.ctor` 的嵌套 `DailyRaceReplayCheckResponse.CommonResponse` 参数进行精确行修补；输出 sha256 `27301d3f31d1db03d95b95e52629300c135f524a6e5a35b3fe3ab6edd7926e0e`。

## 文件角色

- `build_719_metadata.py`：v1 辅助库（`parse_type_block`、`StrPool`、`split_top`、常量）。
- `build_719_metadata_v3.py`：最新合成 metadata 构建器（依赖 `uma719_lib.py`、`rt_sig_lib.py`、`build_719_metadata.py`）。
- `uma719_lib.py`：ELF 段、重定位表、运行时类型表解析。
- `rt_sig_lib.py`：运行时签名匹配辅助。
- `inject_literals_719.py` / `inject_enum_defaults.py` / `inject_fields_defaults.py` / `patch_typedef_layout.py` / `restore_vtable_and_slots.py`：metadata 后处理。
- `literals/`：`.data` 4 字节周期 XOR 页 key 估计、字符串区域切分、stringLiteral 表 key 恢复：
  - `unigram_keys.py`、`string_regions.py`、`bigram_refine.py`、`segment_strings.py`、`refine_pool_segments.py`
  - `lit_recover_keys.py`、`lit_viterbi.py`、`solve_strlit_keys.py`

## 依赖的中间输入（不随仓库保存）

- `data_seg_719_disk.bin`（53MB 解密后的 `.data`）
- `dump.cs` 合并结果（可由仓库 `data_cs/dump_cs_001.bin` + `dump_cs_002.bin` 合并得到）
- 运行时类表/泛型/排序 pickle：`runtime_classes_full.pkl`、`runtime_to_gtd.pkl`、`dump_types.pkl`、`type_order_v2.json`、`type_blocks_simple.pkl`、`method_blocks.pkl`、`generics_state.pkl`、`rt_sig_results.pkl`、`old_gpnames.pkl`、`type_token_known.pkl`
- 字符串表产物：`page_string_keys.json`、`strlit_719_dec.bin`、`literal_719_dec.bin`