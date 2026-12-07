# synth/

从 `/debug/class_full` 的 JSONL 生成两份产物：

| 脚本 | 产物 | 说明 |
|---|---|---|
| `synth_metadata.py` | `global-metadata.dat` | 按 il2cpp **v31** 表结构合成；header 合法可被工具打开 |
| `make_dumpcs.py` | `dump.cs` | 直接用导出数据渲染，不依赖 Il2CppDumper |

## 输入格式

每行一个类（`/debug/class_full?name=` 的返回体）：

```json
{"ok":true,"class":"WorkSingleModeCharaData","ns":"Gallop.Model","token":259,"flags":161,
 "is_generic":false,"parent":"Object","ifaces":["IDisposable"],"nested":[],
 "methods":[{"name":"get_Id","token":100663297,"flags":6,"iflags":0,"static":false,
             "rva":"0x7a3c1f0","ret":"System.Int32","params":[]}],
 "fields":[{"name":"_id","offset":16,"flags":1,"type":"System.Int32"}]}
```

## 合成的局限（脚本会写进 `synth_report.txt`）

- **空段**：`stringLiteral`、`stringLiteralData`、`attributeData`、`attributeDataRange`、
  `fieldDefaultValues`、`fieldMarshaledSizes`、`events`、`properties`、
  `genericContainers`、`vtableMethods`、`interfaceOffsets`
- **占位索引 `-1`**：`byvalTypeIndex` / `declaringTypeIndex` / `parentIndex` /
  `elementTypeIndex` / `genericContainerIndex` / 方法 `returnType` / 字段与参数 `typeIndex`
- 原因：这些都需要 `Il2CppType` 表或字面量池，il2cpp API 不暴露；我们只有类型名字符串。

结论：这个 `.dat` **结构自洽、能过 header 校验**，但不是字节级原件；要精确值请用 `dump.cs` 或 JSONL。

## 用法

```bash
python3 synth_metadata.py --self-test          # 用 1 个类验证二进制布局
python3 synth_metadata.py class_full.jsonl     # 全量
python3 make_dumpcs.py class_full.jsonl --ns-filter Gallop > dump.cs
```
