// Ghidra postScript：找所有"向 .data 段写"的指令，按所属函数汇总
// 输出: /tmp/data_writers.txt
import ghidra.app.script.GhidraScript;
import ghidra.program.model.address.Address;
import ghidra.program.model.listing.*;
import ghidra.program.model.mem.MemoryBlock;
import java.io.FileWriter;
import java.util.*;

public class FindDataWriters extends GhidraScript {
    @Override
    public void run() throws Exception {
        MemoryBlock data = null;
        for (MemoryBlock b : currentProgram.getMemory().getBlocks()) {
            if (b.getName().equals(".data")) { data = b; break; }
        }
        if (data == null) { println("[!] .data 段未找到"); return; }
        Address ds = data.getStart(), de = data.getEnd();
        println("[i] .data = " + ds + " - " + de);

        Listing lst = currentProgram.getListing();
        FunctionManager fm = currentProgram.getFunctionManager();
        Map<String, Integer> score = new HashMap<>();
        Map<String, Long> firstAt = new HashMap<>();
        List<String> samples = new ArrayList<>();
        long scanned = 0;

        for (MemoryBlock b : currentProgram.getMemory().getBlocks()) {
            if (!b.isExecute()) continue;
            InstructionIterator it = lst.getInstructions(b.getStart(), true);
            while (it.hasNext()) {
                Instruction ins = it.next();
                if (!b.contains(ins.getAddress())) break;
                scanned++;
                String mn = ins.getMnemonicString();
                if (!(mn.startsWith("STR") || mn.startsWith("STP") || mn.startsWith("STUR"))) continue;
                int n = ins.getNumOperands();
                if (n < 2) continue;
                String op2 = ins.getDefaultOperandRepresentation(1);
                if (op2 == null) continue;
                // 操作数里出现 .data 范围内的绝对/相对地址即认为命中
                Address ref = null;
                for (int k = 0; k < n; k++) {
                    ghidra.program.model.symbol.Reference[] rs = ins.getReferencesFrom();
                    for (var r : rs) {
                        Address t = r.getToAddress();
                        if (t != null && ds.compareTo(t) <= 0 && de.compareTo(t) >= 0) { ref = t; break; }
                    }
                }
                if (ref == null) continue;
                Function f = fm.getFunctionContaining(ins.getAddress());
                String key = f == null ? ("<no-func>" + ins.getAddress()) : (f.getName() + " @ " + f.getEntryPoint());
                score.merge(key, 1, Integer::sum);
                firstAt.putIfAbsent(key, ins.getAddress().getOffset());
                if (samples.size() < 400) samples.add(ins.getAddress() + "  " + ins + "   → " + ref + "  [" + key + "]");
                if (scanned % 2000000 == 0) println("[i] 已扫描 " + scanned + " 条指令");
            }
        }
        List<Map.Entry<String, Integer>> es = new ArrayList<>(score.entrySet());
        es.sort((a, b) -> b.getValue() - a.getValue());
        try (FileWriter w = new FileWriter("/tmp/data_writers.txt")) {
            w.write("# .data = " + ds + " - " + de + "\n");
            w.write("# 扫描指令数: " + scanned + "  命中指令: " + samples.size() + "  涉及函数: " + es.size() + "\n\n");
            w.write("## 按命中次数排序（前 60）\n");
            int i = 0;
            for (var e : es) { if (i++ > 60) break; w.write(String.format("%6d  %s%n", e.getValue(), e.getKey())); }
            w.write("\n## 指令样例（前 400）\n");
            for (String s : samples) w.write(s + "\n");
        }
        println("[✓] 写出 /tmp/data_writers.txt  函数数=" + es.size());
    }
}
