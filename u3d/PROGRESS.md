# APK assets 盘点（2026-12-09）

## 已解出来的东西

```
APK assets 解包：/sdcard/umameta/apkall/assets  → 442 MB, assets/bin/Data 下 4,089 个文件
格式：SerializedFile v22，Unity 2022.3.62f2，targetPlatform=13(Android)，enableTypeTree=0（类型树被剥）
这 4,089 个是**明文**，不需要解密（与 CDN 的 UnityFS 不同）
```

## 名字盘点（从 4,089 个文件里提取的可读串）

```
utx_btn_s_00_sl, utx_ico_menu_14, utx_frm_line_00_sl, utx_sld_00_sl, utx_txt_recommended_00 …
chr_icon_1001_100101_01 …
bg_0003_00110, BgRoot, BgController, BgObjectManager …
AnimationRoot, PartsCharacterCardReleasableAnim, ItemIconAnim, RightTopAnimationRoot …
```

⇒ **UI 贴图（utx_*）、角色图标（chr_icon_*）、背景（bg_*）、UI 动画节点（*Anim）都在 APK 内**。

## 解析进度

| 环节 | 状态 |
|---|---|
| header（BE: metadataSize/fileSize/dataOffset） | ✅ 已解：1598 / 5728 / 1648 |
| unityVersion / targetPlatform / enableTypeTree / typeCount | ✅ 已解：`2022.3.62f2` / 13 / 0 / 11 |
| 类型表 | ❌ 11 条约占 1019 字节，不符合「classID+isStripped+scriptTypeIndex+hash」标准 23 字节布局 |
| 对象表 | ✅ 已定位：objectCount @1088 = 28 条，每条 20 字节（pathID i64 / byteStart i32 / byteSize i32 / typeID i32），结束时落在 metadata 末尾 |
| texture/mesh 提取 | ⏳ 依赖类型表 + Texture2D 手工布局 |

## 下一步

1. 用对象表（已可解）+ 手工布局解析 `Texture2D`（classID 28）：`m_Name` → 宽高 → `m_TextureFormat` → 图像数据，导出 PNG（ASTC/ETC2 解码）；
2. 类型表布局用「对象表反推」：已知 28 个对象的 typeID 取值集合，用组合搜索确定类型表边界；
3. CDN 那批仍卡在数据块变换（明文头 149 字节 + 加密尾部），需内存抓明文。
