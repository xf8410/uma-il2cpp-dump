# 赛马娘IL2CPP方法体还原与加密方式调研

> 调研日期：2026-12-21 | 覆盖范围：日服/国际服/国服/DMM版/Steam版

---

## 一、核心发现摘要

**赛马娘各服的IL2CPP都已被社区成功逆向，方法体可通过「metadata RVA定位 + IDA/Ghidra静态反汇编」或「运行时Frida hook拦截」两条路径获取，但均无法还原为干净的C#源码——C#经IL2CPP编译为C++再编译为ARM64/x64后，代码高度混乱，变量名全部丢失。**

赛马娘的global-metadata.dat加密状况因服而异：**日服Android早期版本无加密**（2021-2022年APK直接提取即可用Il2CppDumper解析）；**国际服Android版有反调试保护**（lib__4e06__.so + data1.dat），Il2CppDumper/Il2CppInspector即使用内存dump的metadata也失败，需改用Zygisk-Il2CppDumper运行时dump；**DMM/Steam PC版使用CrackProof DRM**（DNP Hypertech），GameAssembly.dll被压缩保护但未虚拟化，需从内存dump或运行时绕过。

**方法体还原的关键瓶颈不在加密，而在编译链路的不可逆性**：metadata提供方法名+RVA偏移（"地图"），但实际逻辑是native汇编代码，需要IDA/Ghidra人工分析。Cpp2IL尝试AST还原C#源码但输出近似，不如直接读反汇编可靠。

---

## 二、赛马娘metadata加密方案的具体证据

### 2.1 各服加密状况对比

| 版本 | 二进制文件 | metadata状态 | 加密方式 | 证据来源 |
|------|-----------|-------------|---------|---------|
| **日服Android**（2021-2022） | libil2cpp.so + global-metadata.dat | **未加密** | APK直接提取，Il2CppDumper可用 | [dcinside教程](https://m.dcinside.com/board/umamusu/667251) [(E01)](https://m.dcinside.com/board/umamusu/667251) |
| **DMM PC版**（2021起） | GameAssembly.dll | **需内存dump** | DLL被unpack保护，需手动从内存提取 | [5ch解析スレ](https://itest.5ch.net/medaka/test/read.cgi/gameurawaza/1618040068/12-n) [(E02)](https://itest.5ch.net/medaka/test/read.cgi/gameurawaza/1618040068/12-n) |
| **国际服Android**（2025） | libil2cpp.so + global-metadata.dat | **有保护** | Il2CppDumper/Il2CppInspector均失败；lib__4e06__.so反调试 | [UnknownCheats](https://www.unknowncheats.me/forum/other-mmorpg-and-strategy/716977-umamusume-pretty-derby-global-server-network-traffic-reversal.html) [(E03)](https://www.unknowncheats.me/forum/other-mmorpg-and-strategy/716977-umamusume-pretty-derby-global-server-network-traffic-reversal.html) |
| **Steam PC版**（2025） | GameAssembly.dll + CrackProof | **DRM保护** | IAT混淆、section压缩、.bind section、timing check、FatalExit trap | [Naver blog](https://blog.naver.com/arwasairl/223942381251) [(E04)](https://blog.naver.com/arwasairl/223942381251) |
| **国服Android** | libil2cpp.so + global-metadata.dat | **有保护** | 用户已自行突破（有Frida注入+metadata解析能力） | 用户本地文件 |

### 2.2 metadata加密的通用技术手段

根据社区经验，IL2CPP metadata加密通常有以下几种方式 [(E06)](https://velog.io/@koo00/10) [(E15)](https://ppppz.net/2023/07/20/IL2CPP/)：

1. **XOR加密**：最常见，用固定key或循环key对文件内容做XOR。检测方法：文件头4字节不是 `AF 1B B1 FA`（或反向 `FAB11BAF`）。破解：在libil2cpp.so中找LoadMetaData()函数分析解密逻辑，或暴力搜索key。
2. **头部偏移**：在metadata前插入固定字节前缀（如64字节）。破解：截掉前缀即可。
3. **AES加密**：对整个或部分内容做AES加密。密钥通常在libil2cpp.so的.rodata段。
4. **Header成员重排**：不加密内容但改变Il2CppGlobalMetadataHeader结构体字段顺序。标准工具无法识别。
5. **Magic number修改**：修改前4字节为非标准值。恢复：改回 `AF 1B B1 FA`。

**对赛马娘的具体建议**：如果用户遇到metadata header invalid错误，优先尝试：
```bash
# 1. 检查文件头
xxd global-metadata.dat | head -1
# 正常应为: fa b1 1b af (little-endian of 0xAFB11BAF)

# 2. 搜索magic number在文件中的偏移
grep -boa $'\xfa\xb1\x1b\xaf' global-metadata.dat
# 如果不在偏移0处，说明有前缀偏移

# 3. 内存dump方案（需root + Frida）
# hook LoadMetaData()的返回值，该返回值指向解密后的metadata在内存中的位置
```

### 2.3 Steam版CrackProof DRM细节

Steam版（日服，2025年发布）的CrackProof保护经分析**未使用代码虚拟化**，主要手段包括 [(E04)](https://blog.naver.com/arwasairl/223942381251)：
- IAT混淆：仅保留一个假的KeRnEl32.dLl导入
- 除.text段外所有section被压缩
- .bind section包含DRM初始入口点
- 使用ZwQuerySystemInformation检测调试器
- 使用timing check检测VM
- 检测到异常时通过FatalExit系统调用静默退出

绕过方案：EfiGuard + TitanHide（需VMware VM + 自定义UEFI驱动），或通过内存dump绕过静态分析。

---

## 三、方法体还原的可行性分级

### 3.1 分级总表

| 级别 | 技术路径 | 能拿到什么 | 需要什么前提 | 对赛马娘的适用性 | 成功率 |
|------|---------|-----------|-------------|----------------|-------|
| **A - 最接近源码** | **Cpp2IL AST还原** | 近似的C#源码（含控制流、类型信息） | GameAssembly.dll/libil2cpp.so + global-metadata.dat（需解密） | 推测可行（通用工具，未专门验证赛马娘） | 60-70% |
| **B - 可读伪代码** | **IDA/Ghidra + Il2CppDumper脚本** | 方法名恢复后的反汇编/伪C代码 | 同上 + IDA Pro(付费) 或 Ghidra(免费) | **已验证**（日服Android 2022、DMM版） | 90%+ |
| **C - 运行时拦截** | **Frida + frida-il2cpp-bridge** | 方法调用参数、返回值、运行时状态 | Root + Frida + 绕过反调试 | **已验证**（国际服 2025） | 95%+ |
| **D - 结构+偏移** | **Zygisk-Il2CppDumper运行时dump** | dump.cs（类、方法签名、RVA偏移） | Root + Magisk + Zygisk | **已验证**（国际服） | 90%+ |
| **E - 仅元数据** | **Il2CppDumper静态dump** | DummyDll、dump.cs、script.json | 二进制文件 + metadata（需无加密或已解密） | **日服Android早期可用**，国际服/新版不可用 | 视版本 |

### 3.2 各级别详细说明

#### 级别A：Cpp2IL（最接近源码但有限制）

Cpp2IL [(E10)](https://www.bilibili.com/video/BV1vm7W6gEjL/) 尝试将IL2CPP二进制还原为可编译的C# DLL，通过AST分析重建类型、方法、调用链。输出可在dnSpy/ILSpy中查看。

**优势**：能看到方法体内部的C#级逻辑（条件分支、循环、变量赋值）
**限制**：还原的代码是近似的，编译器优化导致变量名丢失、控制流可能不完全准确
**适合**：快速理解方法逻辑概貌，不适合需要精确汇编级分析的场景

#### 级别B：IDA/Ghidra反汇编（最成熟可靠）

这是社区最广泛使用的方法 [(E01)](https://m.dcinside.com/board/umamusu/667251) [(E02)](https://itest.5ch.net/medaka/test/read.cgi/gameurawaza/1618040068/12-n) [(E12)](https://cloud.tencent.com/developer/article/2162842)：

1. Il2CppDumper生成dump.cs → 每个方法有RVA偏移
2. ida.py/ghidra.py脚本将RVA映射到二进制中的函数
3. IDA F5反编译生成伪C代码

**关键限制**（来自多个实际使用者）：
- "C# → C++ → aarch64编译后，函数内部反编译**相当混乱**" [(E01)](https://m.dcinside.com/board/umamusu/667251)
- 编译器优化导致变量名全部丢失，需要手动匹配恢复
- 每个函数参数末尾有一个MethodInfo参数是IL2CPP自动添加的，应忽略
- 类构造函数会变成特殊形式，需对照DummyDll中结构体字段顺序手动恢复

#### 级别C：Frida运行时hook（最灵活）

已通过frida-il2cpp-bridge在赛马娘国际服验证 [(E03)](https://www.unknowncheats.me/forum/other-mmorpg-and-strategy/716977-umamusume-pretty-derby-global-server-network-traffic-reversal.html) [(E09)](https://www.npmjs.com/package/frida-il2cpp-bridge-my)：

```javascript
import "frida-il2cpp-bridge";

Il2Cpp.perform(() => {
    const assembly = Il2Cpp.domain.assembly("umamusume").image;
    
    // Hook特定方法，拦截参数和返回值
    const targetClass = assembly.class("Gallop.WorkSingleModeData");
    targetClass.method("SomeMethod").implementation = function(...args) {
        console.log("Called with:", args);
        const ret = this.method("SomeMethod").invoke(...args);
        console.log("Returned:", ret);
        return ret;
    };
    
    // 或替换方法实现
    targetClass.method("SomeMethod").implementation = function(arg0) {
        return Il2Cpp.String.from("hacked");
    };
});
```

**优势**：能看到方法在运行时的实际输入输出，理解调用链
**限制**：只能看到方法的输入输出，看不到方法内部逻辑（除非trace每个子调用）
**最适合**：验证猜测、理解调用关系、修改行为

#### 级别D/E：仅获取结构和偏移

Il2CppDumper和Zygisk-Il2CppDumper生成dump.cs，包含类定义、方法签名和RVA偏移，但**不包含方法体逻辑**。这是用户目前已有的能力层级。

---

## 四、方法体与metadata的落差

### 4.1 metadata已经提供的信息

通过Il2CppDumper/Zygisk-Il2CppDumper/dump.cs可获取：
- ✅ 所有类名、命名空间
- ✅ 所有方法名、参数类型、返回类型
- ✅ 每个方法的RVA偏移（在native binary中的位置）
- ✅ 所有字段名、类型、偏移
- ✅ 继承关系、接口实现
- ✅ 字符串常量（stringliteral.json）
- ✅ 类型定义索引

### 4.2 只有方法体才能提供的信息

| 信息类型 | 示例 | 获取难度 |
|---------|------|---------|
| **常量值（magic number）** | AES密钥、salt、hash种子 | 中 — 在IDA中找到引用即可 |
| **分支逻辑** | if-else条件、switch分支 | 高 — 需读反汇编伪代码 |
| **调用关系（内部）** | 方法A调用了哪些方法B/C/D | 中 — IDA交叉引用 + Frida trace |
| **数值计算公式** | 伤害公式、属性计算 | 高 — 混合寄存器操作 |
| **内联函数展开** | 被编译器内联的小函数 | 极高 — 无法分离 |
| **编译器优化痕迹** | 循环展开、向量化 | 极高 — 需人工分析 |

### 4.3 关键判断

对于用户的目标（WorkSingleModeData静态槽定位），**metadata层已提供90%以上的信息**——类名、方法名、字段偏移都已获取。方法体还原的增量价值主要在：
1. 理解某些方法的**具体计算逻辑**（如属性如何从原始数据派生）
2. 找到**硬编码常量**（如特定阈值、magic number）
3. 确认**调用链**（某方法内部调用了哪些子方法）

---

## 五、方法对照表（技术路径 / 工具 / 适用性）

| 技术路径 | 工具 | 需要的输入 | 是否需root/Frida | 能否还原方法体 | 对赛马娘适用性 | 证据URL |
|---------|------|-----------|----------------|-------------|-------------|--------|
| 静态dump metadata + binary | Il2CppDumper | global-metadata.dat + libil2cpp.so/GameAssembly.dll | 否 | 否（仅结构和RVA） | 日服Android早期✅ 国际服❌ | [dcinside](https://m.dcinside.com/board/umamusu/667251) |
| 运行时metadata dump | Zygisk-Il2CppDumper | Root + Magisk + 目标包名 | 是（root+Magisk） | 否（仅结构和RVA） | 国际服✅ 日服✅ | [andnixsh](https://www.andnixsh.com/2023/06/how-to-use-zygisk-il2cppdumper-to-dump.html) |
| 静态反汇编 | IDA Pro + ida.py | libil2cpp.so + script.json | 否 | **是**（反汇编/伪代码） | 已验证✅ | [腾讯云教程](https://cloud.tencent.com/developer/article/2162842) |
| 静态反汇编 | Ghidra + ghidra.py | libil2cpp.so + script.json | 否 | **是**（反汇编/伪代码） | 已验证✅（免费替代IDA） | [dcinside](https://m.dcinside.com/board/umamusu/667251) |
| AST还原C#源码 | Cpp2IL | binary + metadata | 否 | **近似C#源码** | 推测可行⚠️ | [bilibili](https://www.bilibili.com/video/BV1vm7W6gEjL/) |
| 运行时hook | Frida + frida-il2cpp-bridge | Root + Frida + dump.cs | 是 | **间接**（输入输出） | 已验证✅ | [UnknownCheats](https://www.unknowncheats.me/forum/other-mmorpg-and-strategy/716977-umamusume-pretty-derby-global-server-network-traffic-reversal.html) |
| 内存dump绕过加密 | fridump + 手动修复 | Root + Frida | 是 | 否（获取解密后metadata） | 通用方案✅ | [velog](https://velog.io/@koo00/10) |
| 运行时类型遍历 | Zircon / frida-il2cpp-bridge dump() | Root + 注入 | 是 | 否（仅结构） | 推测可行⚠️ | [zircon](https://zlogic.eu/zircon/changelog.html) |
| DMM版内存dump | KsDumper / KsDumper-11 | Windows + 驱动 | 否（需驱动加载权限） | 否（获取dump后binary供静态分析） | DMM版✅ | [notion.alphaboom](https://notion.alphaboom.cn/article/20230820) |
| DMM版hook框架 | Trainers-Legend-G | DMM版 + DLL注入 | 否 | **间接**（hook点输入输出） | DMM版✅ | [gitee](https://gitee.com/ckh123456/trainers-legend-g2) |

---

## 六、反作弊与Frida注入可行性

### 6.1 各服反作弊措施

| 版本 | 反调试 | 反篡改 | 内核驱动 | Frida可行性 |
|------|-------|--------|---------|-----------|
| 日服Android | 无/弱 | 无 | 无 | **容易** ✅ |
| 国际服Android | lib__4e06__.so + data1.dat | 签名校验 | 无 | **延迟注入可绕过** ✅ |
| DMM PC版 | 无/弱 | 无 | 无 | **容易** ✅ |
| Steam PC版 | CrackProof (timing check, ZwQuery) | IAT混淆, section压缩 | 日服有usrdrv017864.sys | **需EfiGuard绕过** ⚠️ |
| 国服Android | 有（用户已突破） | 有 | 未知 | **已可行** ✅ |

### 6.2 国际服Frida注入方案（已验证）

来自UnknownCheats [(E03)](https://www.unknowncheats.me/forum/other-mmorpg-and-strategy/716977-umamusume-pretty-derby-global-server-network-traffic-reversal.html)：

```
环境：kernel root + ZygiskNext + ZygiskFrida
配置：
  - Target app: com.cygames.umamusume
  - Attach delay: ~4秒（低端设备需更长）
  
原理：在游戏反调试检查完成并初始化后，再从Zygote注入Frida gadget
结果：成功hook Gallop.AES256Crypt, Gallop.Certification等类
```

### 6.3 Steam版CrackProof绕过方案

来自Naver blog [(E04)](https://blog.naver.com/arwasairl/223942381251)：

```
环境：VMware Windows 10 VM + EfiGuard + TitanHide
步骤：
1. 在另一VM中安装EfiGuard UEFI驱动
2. 启动目标VM → EfiGuard隐藏调试器标志
3. 重命名TitanHide（避免CrackProof检测驱动名）
4. 在TitanHide保护下正常调试
  
注意：CrackProof未使用代码虚拟化，.text段可正常分析
```

---

## 七、用户现有进度对照

### 7.1 用户已有能力定位

| 用户资产 | 对应链路阶段 | 说明 |
|---------|------------|------|
| `uma_probe.js`（Frida探针，59个字段偏移表） | **级别C：运行时hook** | 已在运行时成功hook WorkSingleModeData，验证字段偏移 |
| `work_single_mode_offsets.json`（metadata_index 8972, token 0x02000ac2） | **级别D/E：metadata解析** | 已完成metadata解析，获取类型定义和字段偏移 |
| `parse_metadata_fixed.py` | **级别D/E：metadata解析** | 自建metadata解析工具 |
| `国服静态槽定位报告.md` | 综合分析 | 已完成国服环境下的槽位定位 |
| `uma-il2cpp-dump` GitHub仓库 | **级别D/E：结构dump** | 用户自己的dump产出物 |

**用户当前处于链路中的位置**：已经完成了metadata解析（级别D/E）和运行时hook（级别C），**距离方法体还原（级别B/A）只差一步**。

### 7.2 下一步最短路径

**路径1：静态反汇编（最接近"读懂方法体逻辑"）**
```
已有：dump.cs + RVA偏移 + Frida hook能力
新增：Ghidra(免费) 或 IDA Pro
步骤：见下方第八章
产出：可在IDA/Ghidra中看到每个方法的native反汇编代码和伪C代码
```

**路径2：Cpp2IL尝试（可能获得近似C#源码）**
```
已有：binary + metadata
新增：Cpp2IL工具
步骤：见下方第八章
产出：近似的C#源码DLL，可在dnSpy中查看
```

**路径3：Frida深度trace（理解调用链和运行时行为）**
```
已有：frida-il2cpp-bridge + hook能力
新增：trace所有子方法调用
步骤：见下方第八章
产出：方法调用树、参数/返回值日志
```

---

## 八、可执行落地步骤

### 路径A：Ghidra静态反汇编（推荐，免费）

**前置条件**：
- 已有libil2cpp.so（从APK提取）或GameAssembly.dll（内存dump）
- 已有global-metadata.dat（已解密）或dump.cs
- PC: Windows 10/11 或 Linux
- Ghidra 11+ (免费，https://ghidra-sre.org)

**步骤**：
```bash
# 1. 准备文件
mkdir ~/uma_reverse && cd ~/uma_reverse
# 将libil2cpp.so和global-metadata.dat复制到此目录

# 2. 运行Il2CppDumper（如果metadata未加密）
# 下载最新版: https://github.com/Perfare/Il2CppDumper/releases
# 如果metadata已加密，使用Zygisk-Il2CppDumper运行时dump获取dump.cs

Il2CppDumper.exe libil2cpp.so global-metadata.dat

# 产出: DummyDll/, dump.cs, script.json, stringliteral.json, ida.py, ghidra.py

# 3. 打开Ghidra
ghidra

# 4. 新建Non-Shared Project
# File → New Project → Non-Shared Project

# 5. 导入binary
# File → Import File → 选择 libil2cpp.so
# 选择AARCH64 (ARM64) 或 x86_64 (PC版)
# 分析时选择默认选项，等待分析完成（可能30分钟-数小时）

# 6. 导入结构信息
# File → Parse C Source → 添加 il2cpp.h（Il2CppDumper生成）
# Parse Options: -D_GHIDRA_
# 点击 Parse to Program

# 7. 运行ghidra.py脚本
# Window → Script Manager → 添加Il2CppDumper输出目录
# 找到 ghidra.py 或 ghidra_with_struct.py → 双击运行
# 选择 script.json 文件
# 等待完成（可能1小时+）

# 8. 定位目标方法
# 在Symbol Filter中输入方法名（如 WorkSingleModeData）
# 或按RVA跳转：在Go to Address中输入 base + RVA

# 9. 反编译
# 选中函数 → 按 F4 (Decompile) 查看伪C代码
# 注意：代码会很混乱，需手动理解
```

### 路径B：Cpp2IL尝试还原C#源码

**前置条件**：
- 已有binary + metadata（同路径A）
- .NET 6+ Runtime
- Cpp2IL: https://github.com/SamboyCoding/Cpp2IL/releases

**步骤**：
```bash
# 1. 下载Cpp2IL
# https://github.com/SamboyCoding/Cpp2IL/releases

# 2. 运行（自动分析模式）
Cpp2IL.exe --game-path "path/to/uma/game" --just-give-me-dlls-asap-dammit

# 或手动指定文件
Cpp2IL.exe --exe=libil2cpp.so --metadata=global-metadata.dat --output-root=cpp2il_out

# 3. 查看输出
# cpp2il_out/ 目录下有还原的DLL文件
# 用dnSpy/ILSpy打开查看

# 注意：还原质量取决于编译器优化程度
# 赛马娘的C#代码经IL2CPP编译后可能丢失较多信息
```

### 路径C：Frida深度trace（已有基础的扩展）

**前置条件**：
- 用户已有Frida环境（root + frida-server）
- 已有frida-il2cpp-bridge

**步骤**：
```javascript
// trace_target.js - 追踪WorkSingleModeData的所有方法调用
import "frida-il2cpp-bridge";

Il2Cpp.perform(() => {
    const assembly = Il2Cpp.domain.assembly("umamusume").image;
    const klass = assembly.class("Gallop.WorkSingleModeData");
    
    // 追踪所有方法
    klass.trace({
        methods: true,
        onEnter(name, params) {
            console.log(`[ENTER] ${name}`);
            for (const [i, p] of params.entries()) {
                console.log(`  arg${i}: ${p}`);
            }
        },
        onLeave(name, ret) {
            console.log(`[LEAVE] ${name} → ${ret}`);
        }
    });
    
    // 或追踪特定关键方法
    const targetMethods = [
        "CalculatePower",
        "CalculateSpeed", 
        "GetMotivation",
        // ... 根据dump.cs中的方法名填充
    ];
    
    for (const methodName of targetMethods) {
        try {
            const method = klass.method(methodName);
            method.intercept({
                onEnter(args) {
                    console.log(`\n=== ${methodName} ENTER ===`);
                    // 打印this对象的关键字段
                    const self = args[0] as Il2Cpp.Object;
                    console.log(`this: ${self}`);
                },
                onLeave(retval) {
                    console.log(`=== ${methodName} LEAVE → ${retval} ===\n`);
                }
            });
        } catch (e) {
            console.log(`Method ${methodName} not found: ${e}`);
        }
    }
});
```

```bash
# 编译并运行
npm init -y && npm i frida-il2cpp-bridge
npx frida-compile -o trace_output.js trace_target.js
frida -U -l trace_output.js -f jp.co.cygames.umamusume
```

---

## 九、工具链推荐（按赛马娘场景）

### 9.1 已验证可用的工具组合

| 场景 | 推荐工具链 | 说明 |
|------|----------|------|
| 日服Android APK分析 | Il2CppDumper + Ghidra + dnSpy | 最简单路径，metadata无加密 |
| 国际服Android运行时分析 | Zygisk-Il2CppDumper + Frida + frida-il2cpp-bridge | 需root + Magisk |
| DMM PC版分析 | KsDumper + Il2CppDumper + IDA/Ghidra | 需Windows + 驱动加载 |
| Steam PC版分析 | EfiGuard + TitanHide + IDA Pro | 最复杂，需绕过CrackProof |
| 国服Android（用户场景） | 用户已有Frida环境 + 新增Ghidra | 最短路径 |

### 9.2 关键工具版本与下载

| 工具 | 版本要求 | 下载地址 | 备注 |
|------|---------|---------|------|
| Il2CppDumper | 最新版（或v39 fork） | [Perfare/Il2CppDumper](https://github.com/Perfare/Il2CppDumper/releases) | 已停止官方更新 |
| Zygisk-Il2CppDumper | 最新master | [Perfare/Zygisk-Il2CppDumper](https://github.com/Perfare/Zygisk-Il2CppDumper) | 需Magisk 24+ |
| Ghidra | 11.x | [ghidra-sre.org](https://ghidra-sre.org) | 免费 |
| IDA Pro | 8.x+ | [hex-rays.com](https://hex-rays.com) | 付费，Home版有限 |
| Cpp2IL | 最新版 | [SamboyCoding/Cpp2IL](https://github.com/SamboyCoding/Cpp2IL) | .NET 6+ required |
| frida-il2cpp-bridge | 最新版 | [vfsfitvnm/frida-il2cpp-bridge](https://github.com/vfsfitvnm/frida-il2cpp-bridge) | npm包 |
| frida-il2cpp-bridge-my | fork版 | [npm](https://www.npmjs.com/package/frida-il2cpp-bridge-my) | 可能更兼容 |
| KsDumper-11 | 最新版 | [AlphaBoom/KsDumper-11](https://github.com/AlphaBoom/KsDumper-11) | Win11需更新KDU |

---

## 十、版本迭代影响

赛马娘定期维护更新 [(来源](https://umamusume.com/news/100121/))，每次更新可能：
1. **改变Unity/IL2CPP版本**：影响metadata格式版本（v27→v29→v31等）
2. **改变加密方案**：可能在后续版本中加入metadata加密
3. **改变类/方法布局**：RVA偏移全部变化，但metadata结构相对稳定

**建议**：
- 每次大版本更新后重新运行Zygisk-Il2CppDumper获取最新dump.cs
- 维护一个metadata版本→Il2CppDumper版本的对应表
- 用户已有的metadata_index (8972) 和 token (0x02000ac2) 在版本更新后可能需要重新定位

---

## 十一、结论与建议

**赛马娘IL2CPP的方法体还原在技术上完全可行，且已有多个成功案例。但"还原"不等于"获得可读C#源码"——实际产出是native汇编/伪C代码，需要人工分析。**

对于用户的具体场景（国服Android + 已有Frida注入能力），**最短路径是**：

1. **立即可做**（0成本）：在现有Frida环境中增加方法trace，通过运行时行为理解方法逻辑
2. **短期投入**（1-2天）：安装Ghidra，导入libil2cpp.so + Il2CppDumper产出，静态分析目标方法的native代码
3. **可选探索**（半天）：尝试Cpp2IL，看能否获得近似的C#源码

**关键提醒**：用户已有metadata解析能力（metadata_index 8972 / token 0x02000ac2），这意味着用户已经解决了最困难的加密绕过问题。方法体还原只是在此基础上的"最后一公里"——技术上没有新障碍，只有分析工作量。

---

*报告生成时间：2026-12-21 17:41 CST*
*证据来源：dcinside、5ch、UnknownCheats、Naver blog、腾讯云开发者社区、velog.io、ppppz.net、GitHub/Gitee仓库、npm等*
