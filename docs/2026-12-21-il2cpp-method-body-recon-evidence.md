# 赛马娘IL2CPP方法体还原与加密方式调研 - 证据块

## 证据 E01: 韩国dcinside赛马娘逆向教程（2022年8月）
Claim: 赛马娘日服Android APK可直接提取libil2cpp.so和global-metadata.dat，用Il2CppDumper成功解析生成DummyDll，配合IDA/Ghidra进行方法体反汇编。流程为：APK提取→Il2CppDumper→ida.py脚本导入IDA→函数名恢复→手动反汇编读逻辑。
Source: dcinside 우마무스메 마이너 갤러리
URL: https://m.dcinside.com/board/umamusu/667251
Date: 2022-08-29
Excerpt: "il2cppdumper 실행 후 libil2cpp.so, global-metadata.dat 순으로 선택...스크립트 실행이 끝나면 sub_5C32EAF 이런 함수 이름들이 원래 함수이름로 복구되지만 C# 코드를 cpp를 거쳐 aarch64로 컴파일한거라 함수 내부 디컴은 상당히 더러움"
Context: 帖子评论中有人问加密metadata怎么办，回复建议找LoadMetaData()分析代码或内存dump。并推荐了bitw1ze/memdump工具。
Dimension: dim_01, dim_02, dim_03, dim_05
Scope fit: IN-SCOPE
Confidence: HIGH

## 证据 E02: 日本5ch解析スレ（2021年5月起）
Claim: DMM版赛马娘需手动从内存unpack GameAssembly.dll后Il2CppDumper才能工作。Android版推荐Riru-Il2CppDumper运行时注入dump。早期日服AssetBundle无加密。
Source: 5ちゃんねる gameurawaza板
URL: https://itest.5ch.net/medaka/test/read.cgi/gameurawaza/1618040068/12-n
Date: 2021-05-10
Excerpt: "DMM版はDLLのunpackを手動でやればツールに食わせられるよ...GameAssembly.dllをメモリから引っこ抜くとIl2CppDumperでエラー無くDummyDllを生成できる...Android版はRiru-Il2CppDumperを使って実行中のアプリからコード注入で吸い出すのが推奨されている"
Context: 多人确认此流程有效。后续帖子提到dump出的DLL名为umamusume.dll而非Assembly-CSharp.dll。
Dimension: dim_01, dim_03, dim_05, dim_06
Scope fit: IN-SCOPE
Confidence: HIGH

## 证据 E03: UnknownCheats国际服网络逆向（2025年9月）
Claim: 赛马娘国际服(Global Server)使用frida-il2cpp-bridge + Zygisk-Il2CppDumper成功逆向。Il2CppDumper和Il2CppInspector即使使用内存dump的metadata和libil2cpp.so都失败。反调试通过lib__4e06__.so + data1.dat实现。用ZygiskFrida延迟4秒注入绕过。无SSL Pinning。加密使用Gallop.AES256Crypt / Gallop.CryptAES。
Source: UnknownCheats forum
URL: https://www.unknowncheats.me/forum/other-mmorpg-and-strategy/716977-umamusume-pretty-derby-global-server-network-traffic-reversal.html
Date: 2025-10-03
Excerpt: "Initially tried to dump the game using Il2CppDumper or Il2CppInspector, but even with global-metadata and libil2cpp.so from memory both tools failed. In order to save time I used Zygisk-Il2CppDumper, this generated a dump.cs with offsets for methods, structs and such."
Context: 作者成功完整逆向了通信协议，hook了Gallop.AES256Crypt.Encrypt/Decrypt、Gallop.Certification等类。使用ZygiskFrida + kernel root + ZygiskNext方案绕过反调试。
Dimension: dim_01, dim_02, dim_04, dim_05, dim_06
Scope fit: IN-SCOPE
Confidence: HIGH

## 证据 E04: Naver博客Steam版CrackProof DRM分析（2025年7月）
Claim: 赛马娘Steam版使用DNP Hypertech的CrackProof DRM保护GameAssembly.dll。特征：IAT混淆（仅KeRnEl32.dLl假导入）、.text以外所有section压缩、.bind section含初始入口点。未使用代码虚拟化。日服有内核驱动反作弊(usrdrv017864.sys)，国际服没有。
Source: Naver blog (arwasairl)
URL: https://blog.naver.com/arwasairl/223942381251
Date: 2025-07-22
Excerpt: "Uma Musume is a Unity game. However, it is using IL2CPP and the game's GameAssembly.dll is also using CrackProof, but it seems like it is not as strong or invasive as other anti-piracy measures such as Themida or Denuvo."
Context: 作者使用EfiGuard + TitanHide在VMware中绕过反调试。CrackProof检测通过FatalExit静默退出，使用ZwQuerySystemInformation和timing check检测VM。GameAssembly.dll的CrackProof保护"not as strong"。
Dimension: dim_02, dim_04, dim_06
Scope fit: IN-SCOPE
Confidence: HIGH

## 证据 E05: 中国博客赛马娘数据解包指南（2025年）
Claim: DMM版赛马娘解包流程：KsDumper/KsDumper-11运行时dump GameAssembly.dll → Il2CppDumper生成DummyDll → ILSpy/dnSpy查看结构。Trainers-Legend-G提供运行时hook框架。明确说明"仅以上步骤只能看到一些类或函数的定义，看不到具体的运行逻辑代码"，需IDA/Ghidra静态分析。
Source: notion.alphaboom.cn
URL: https://notion.alphaboom.cn/article/20230820
Date: 2025-09-16
Excerpt: "赛马娘做了防反编译，所以直接对GameAssembly.dll使用是不行的，可以通过运行时dump的方式获取原始的动态库...最后仅以上步骤只能看到一些类或函数的定义，看不到具体的运行逻辑代码"
Context: 提到KsDumper-11在最新Win11上可能无法使用，需更新KDU。Zygisk-Il2CppDumper也可尝试在Android上使用。
Dimension: dim_01, dim_03, dim_05, dim_06
Scope fit: IN-SCOPE
Confidence: HIGH

## 证据 E06: metadata加密通用解密方法
Claim: global-metadata.dat加密的通用方法：1) 内存dump（fridump/loadMetaData返回值偏移+0x40）; 2) 找LoadMetaData()函数分析解密逻辑; 3) XOR密钥暴力搜索; 4) magic number修复（0xAFB11BAF）。加密方式包括：头部偏移、XOR加密、AES加密、header成员重排。
Source: velog.io, ppppz.net, katyscode.wordpress.com
URL: https://velog.io/@koo00/10
Date: 2022-07-13
Excerpt: "LoadMetadataFile 함수의 Return Value - 0x40...해당 파일의 처음 64 바이트를 삭제하고 이름을 global-metadata.dat 로 변경해주면 끝"
Context: 韩国逆向者通过fridump内存dump后找到解密后的metadata，偏移64字节处有正确magic number AF 1B B1 FA。另一案例(ppppz.net)使用128个XOR密钥解密。
Dimension: dim_02, dim_03
Scope fit: IN-SCOPE
Confidence: HIGH

## 证据 E07: Il2CppDumper官方FAQ
Claim: Perfare/Il2CppDumper对metadata加密的处理：报错"Metadata file supplied is not valid metadata file"即表示metadata已加密，作者建议去破解论坛。对"ERROR: This file may be protected"建议使用GameGuardian从内存dump libil2cpp.so或Riru-Il2CppDumper绕过。
Source: Gitee Il2CppDumper mirror
URL: https://gitee.com/wyjstar/Il2CppDumper
Date: N/A
Excerpt: "global-metadata.dat已被加密。关于解密的问题请去相关破解论坛寻求帮助...如果你拥有一台已root的安卓手机，你可以尝试我的另一个项目Riru-Il2CppDumper，它能够无视global-metadata.dat加密"
Context: Il2CppDumper已停止更新，不支持metadata v39（Unity 6000.x）。社区fork已添加支持。
Dimension: dim_02, dim_05
Scope fit: IN-SCOPE
Confidence: HIGH

## 证据 E08: Zircon运行时IL2CPP dump工具
Claim: Zircon工具通过运行时注入读取IL2CPP embedding C API导出函数获取类型信息，完全不需要解析metadata文件。方法体地址需从MethodInfo结构推导（通过精确指针匹配name/klass/return_type确认结构位置）。区分body pointer和invoker thunk。
Source: zlogic.eu/zircon/changelog.html
URL: https://zlogic.eu/zircon/changelog.html
Date: 2026 (recent)
Excerpt: "The API answers almost everything about a method. It does not answer where the compiled body is...the body is the single most valuable thing in an IL2CPP dump. It has to come out of MethodInfo, whose layout moves."
Context: 该方法完全绕过metadata加密，因为运行时IL2CPP已经解密了所有内容。已在10款游戏中验证。
Dimension: dim_03, dim_05
Scope fit: IN-SCOPE
Confidence: MEDIUM

## 证据 E09: frida-il2cpp-bridge工具
Claim: frida-il2cpp-bridge可在运行时dump、操作和劫持任何IL2CPP应用，不需要global-metadata.dat文件。支持Il2Cpp.dump()生成dump.cs、类/方法追踪、方法替换、方法拦截。
Source: npm frida-il2cpp-bridge-my
URL: https://www.npmjs.com/package/frida-il2cpp-bridge-my
Date: 2020-12-19 (fork)
Excerpt: "Frida module to dump, manipulate and hijack any IL2CPP application at runtime with a high level of abstraction, without needing the global-metadata.dat file."
Context: 已在赛马娘国际服验证可用。支持Android。
Dimension: dim_03, dim_05
Scope fit: IN-SCOPE
Confidence: HIGH

## 证据 E10: Cpp2IL工具（SamboyCoding）
Claim: Cpp2IL尝试将IL2CPP二进制还原为C#源码，通过AST分析重建类型、方法、调用链和控制流。输出可在dnSpy中查看的DLL。但还原的C#代码是近似的，不保证完全准确，特别是优化后的代码。
Source: GitHub SamboyCoding/Cpp2IL, bilibili演示
URL: https://www.bilibili.com/video/BV1vm7W6gEjL/
Date: 2026-06-27
Excerpt: "CPP2IL 是专业的 Unity IL2CPP 逆向还原平台...内置 AST 还原链路重建类型、方法、调用链与控制流...输出接近 Unity 工程习惯的 C# 代码"
Context: 比Il2CppDumper更进一步的尝试，但方法体的逻辑还原仍有局限。UnknownCheats社区评价："you can use either [C# or C++]...C++ is more complicated but can be used more discretely"
Dimension: dim_03, dim_05
Scope fit: IN-SCOPE
Confidence: MEDIUM

## 证据 E11: Trainers-Legend-G赛马娘本地化插件
Claim: Trainers-Legend-G是赛马娘DMM版的本地化/hook插件，提供运行时hook能力。开源在GitHub/Gitee，基于umamusume-localify框架。证明了DMM版赛马娘的hook可行性。
Source: Gitee ckh123456/Trainers-Legend-G2
URL: https://gitee.com/ckh123456/trainers-legend-g2
Date: ~2022
Excerpt: "赛马娘 Pretty Derby（DMM版）本地化插件...提供文本汉化、帧率与分辨率限制解锁、替换图片资源与字体、Live自由镜头等多种拓展功能"
Context: 该项目证明了可以通过DLL注入方式hook赛马娘的IL2CPP方法。
Dimension: dim_01, dim_04, dim_05
Scope fit: IN-SCOPE
Confidence: HIGH

## 证据 E12: 方法体RVA→代码地址还原方法
Claim: Il2CppDumper输出的dump.cs包含每个方法的RVA偏移。方法体在GameAssembly.dll/libil2cpp.so中的位置 = base_address + RVA。使用IDA/Ghidra加载后跳到该地址即可看到方法的native代码。IDA的ghidra.py/ida.py脚本自动重命名函数。
Source: 多个教程综合（腾讯云、dcinside、jf.id.au）
URL: https://cloud.tencent.com/developer/article/2162842
Date: 2022-11-15
Excerpt: "地图告诉我们它在 0xAAE690，ida里面去到 0xAAE690，然后Create Function，再F5以下，代码就出来了"
Context: C#→C++→native编译后代码高度混乱，变量名丢失，需手动恢复。Ghidra免费可用但分析速度慢。
Dimension: dim_03
Scope fit: IN-SCOPE
Confidence: HIGH

## 证据 E13: Il2CppDumper metadata v39支持
Claim: Il2CppDumper官方已停止更新，不支持metadata v39（Unity 6000.x）。社区用户c01ns维护了fork版本添加实验性支持。支持从内存dump的libil2cpp.so绕过保护。
Source: forum.sbenny.com
URL: https://forum.sbenny.com/thread/updated-il2cppdumper-with-metadata-version-39-support-download.194934/
Date: 2026-05-20
Excerpt: "the official developement of il2cppdumper has stopped since last year...c01ns which is the user who managed to update il2cppdumper with experimental support to metadata version 39"
Context: 如果赛马娘使用Unity 6000.x则需要此fork版本。
Dimension: dim_05, dim_06
Scope fit: IN-SCOPE
Confidence: MEDIUM

## 证据 E14: Zygisk-Il2CppDumper工作原理
Claim: Zygisk-Il2CppDumper通过Magisk Zygisk机制注入到游戏进程，在IL2CPP初始化完成后从内存读取Il2CppCodeRegistration和Il2CppMetadataRegistration结构，输出dump.cs。绕过所有静态加密，因为运行时数据已解密。
Source: andnixsh.com, devtrends.ru
URL: https://www.andnixsh.com/2023/06/how-to-use-zygisk-il2cppdumper-to-dump.html
Date: 2025-03-21
Excerpt: "This module requires physical rooted phone with magisk...dump.cs will be generated in the /data/data/(Package name)/files/ directory"
Context: 需要实体root手机+Magisk。模拟器不支持。生成dump.cs包含方法偏移、结构体信息。
Dimension: dim_03, dim_05
Scope fit: IN-SCOPE
Confidence: HIGH

## 证据 E15: 通用metadata加密方式汇总
Claim: IL2CPP metadata常见加密方式：1) XOR加密（固定key或循环key）; 2) AES加密; 3) 头部偏移（64字节前缀）; 4) header成员重排; 5) magic number修改。检测方法：检查文件头4字节是否为AF 1B B1 FA。
Source: ppppz.net, katyscode.wordpress.com
URL: https://ppppz.net/2023/07/20/IL2CPP/
Date: 2023-07-20
Excerpt: "如果开头魔术字依然是 AF 1B B1 FA，那么一般来说是没有被混淆的"
Context: 文章展示了一个使用128个uint32 XOR密钥的完整解密案例。
Dimension: dim_02
Scope fit: IN-SCOPE
Confidence: HIGH
