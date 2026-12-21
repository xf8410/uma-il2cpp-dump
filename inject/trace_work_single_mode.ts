/**
 * 赛马娘 Frida 方法体trace脚本骨架
 * 
 * 前置条件：
 *   - Root设备 + frida-server运行中
 *   - 已安装frida-il2cpp-bridge (npm i frida-il2cpp-bridge)
 *   - 赛马娘客户端已安装
 *   - ZygiskFrida或手动attach方式可用
 * 
 * 编译：
 *   npx frida-compile -o trace_work_single_mode.js trace_work_single_mode.ts
 * 
 * 运行：
 *   frida -U -l trace_work_single_mode.js -f jp.co.cygames.umamusume
 *   或通过ZygiskFrida自动注入后用：frida -U -l trace_work_single_mode.js -n Gadget
 * 
 * 注意：这是骨架脚本，方法名和类名需要根据当前版本的dump.cs确认
 */

import "frida-il2cpp-bridge";

// 目标类和方法列表（需根据实际dump.cs确认）
const TARGET_CLASS = "Gallop.WorkSingleModeData";
const TRACE_METHODS = [
    // 育成相关核心方法（方法名需确认）
    // "CalculateParam",
    // "GetTrainingEffect", 
    // "UpdateStatus",
    // "DecideAction",
    // 实际方法名需要从用户的dump.cs中获取
];

function logIl2CppObject(name: string, objPtr: NativePointer) {
    if (objPtr.isNull()) {
        console.log(`   ${name}: null`);
        return;
    }
    try {
        const obj = new Il2Cpp.Object(objPtr);
        console.log(`   ${name}: ${obj.class.name} @ ${objPtr}`);
        // 打印所有字段
        for (const field of obj.class.fields) {
            try {
                const value = field.value;
                if (field.type.name === "System.String" || field.type.name === "System.Int32" || 
                    field.type.name === "System.Single" || field.type.name === "System.Boolean") {
                    console.log(`     ${field.name} (${field.type.name}): ${value}`);
                }
            } catch (e) {
                // 跳过无法读取的字段
            }
        }
    } catch (e) {
        console.log(`   ${name}: <无法读取> ${e}`);
    }
}

function logIl2CppString(name: string, strPtr: NativePointer) {
    if (strPtr.isNull()) {
        console.log(`   ${name}: null`);
        return;
    }
    try {
        const str = new Il2Cpp.String(strPtr);
        console.log(`   ${name}: "${str.content}"`);
    } catch (e) {
        console.log(`   ${name}: <error> ${e}`);
    }
}

Il2Cpp.perform(() => {
    console.log("[*] IL2CPP runtime initialized");
    
    const baseAddr = Il2Cpp.module.base;
    console.log(`[*] Module base: ${baseAddr}`);
    
    let assembly;
    try {
        assembly = Il2Cpp.domain.assembly("umamusume").image;
        console.log("[+] Assembly 'umamusume' loaded");
    } catch (e) {
        // 尝试其他assembly名
        try {
            assembly = Il2Cpp.domain.assembly("Assembly-CSharp").image;
            console.log("[+] Assembly 'Assembly-CSharp' loaded");
        } catch (e2) {
            console.log("[-] Could not find assembly. Available assemblies:");
            for (const asm of Il2Cpp.domain.assemblies) {
                console.log(`    - ${asm}`);
            }
            return;
        }
    }
    
    try {
        const klass = assembly.class(TARGET_CLASS);
        console.log(`[+] Found class: ${TARGET_CLASS}`);
        console.log(`    Methods: ${klass.methods.length}`);
        console.log(`    Fields: ${klass.fields.length}`);
        
        // 列出所有方法
        console.log("\n[*] All methods in class:");
        for (const method of klass.methods) {
            console.log(`    ${method.name} (${method.parameterCount} params)`);
        }
        
        // Trace指定方法
        if (TRACE_METHODS.length > 0) {
            for (const methodName of TRACE_METHODS) {
                try {
                    const method = klass.method(methodName);
                    console.log(`\n[+] Hooking: ${methodName}`);
                    
                    method.intercept({
                        onEnter(args) {
                            console.log(`\n>>> ENTER ${TARGET_CLASS}.${methodName}`);
                            console.log(`    this: ${args[0]}`);
                            // 可根据参数数量逐打印
                        },
                        onLeave(retval) {
                            console.log(`<<< LEAVE ${methodName} → ${retval}`);
                        }
                    });
                } catch (e) {
                    console.log(`[-] Method ${methodName} not found: ${e}`);
                }
            }
        }
        
        // 全类trace（可选，输出量大）
        // klass.trace();
        
    } catch (e) {
        console.log(`[-] Class ${TARGET_CLASS} not found: ${e}`);
    }
    
    // Hook加密相关方法（用于理解通信协议）
    try {
        const AES256Crypt = assembly.class("Gallop.AES256Crypt");
        AES256Crypt.method("Encrypt", 2).intercept({
            onEnter(args) {
                console.log("\n[AES.Encrypt]");
                logIl2CppString("  message", args[2] as NativePointer);
                logIl2CppString("  iv", args[3] as NativePointer);
            },
            onLeave(retval) {
                logIl2CppString("  result", retval as NativePointer);
            }
        });
        
        AES256Crypt.method("Decrypt", 2).intercept({
            onEnter(args) {
                console.log("\n[AES.Decrypt]");
                logIl2CppString("  message", args[2] as NativePointer);
                logIl2CppString("  iv", args[3] as NativePointer);
            },
            onLeave(retval) {
                logIl2CppString("  result", retval as NativePointer);
            }
        });
        console.log("[+] AES256Crypt hooks installed");
    } catch (e) {
        console.log("[-] AES256Crypt not found:", e);
    }
    
    console.log("\n[*] Setup complete. Waiting for method calls...");
});
