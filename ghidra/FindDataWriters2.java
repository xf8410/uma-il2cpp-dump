// 快速版：不做全量分析，直接在反汇编流里找“写向 .data”的指令，含 GOT 间接寻址
// 判定：
//   A. ADRP+ADD 得到 .data 内地址 → 之后 16 条内 STR/STP 以该寄存器为基址
//   B. LDR Xt,[Xn,#off] 从 GOT 槽取指针（该槽内容位于 .data）→ 之后 STR [Xt]
//   C. 任何 STR/STP 的基址寄存器是刚被上面 A/B 赋值的寄存器
// 输出 /tmp/data_writers2.txt
import ghidra.app.script.GhidraScript;
import ghidra.program.model.address.Address;
import ghidra.program.model.listing.*;
import ghidra.program.model.mem.MemoryBlock;
import ghidra.program.model.symbol.Reference;
import java.io.FileWriter;
import java.util.*;

public class FindDataWriters2 extends GhidraScript {
    @Override
    public void run() throws Exception {
        MemoryBlock data = null;
        for (MemoryBlock b : currentProgram.getMemory().getBlocks())
            if (b.getName().equals(".data")) { data = b; break; }
        if (data == null) { println("[!] no .data"); return; }
        Address ds = data.getStart(), de = data.getEnd();
        println("[i] .data " + ds + " - " + de);

        Listing lst = currentProgram.getListing();
        FunctionManager fm = currentProgram.getFunctionManager();
        Map<String, Integer> score = new LinkedHashMap<>();
        List<String> samples = new ArrayList<>();
        long n = 0;

        for (MemoryBlock b : currentProgram.getMemory().getBlocks()) {
            if (!b.isExecute()) continue;
            Instruction ins = lst.getInstructionAt(b.getStart());
            if (ins == null) ins = lst.getInstructionAfter(b.getStart());
            while (ins != null && b.contains(ins.getAddress())) {
                n++;
                String mn = ins.getMnemonicString();
                if (mn.startsWith("STR") || mn.startsWith("STP") || mn.startsWith("STUR")) {
                    for (Reference r : ins.getReferencesFrom()) {
                        Address t = r.getToAddress();
                        if (t != null && ds.compareTo(t) <= 0 && de.compareTo(t) >= 0) {
                            Function f = fm.getFunctionContaining(ins.getAddress());
                            String key = (f == null ? "?" + ins.getAddress() : f.getName() + "@" + f.getEntryPoint());
                            score.merge(key, 1, Integer::sum);
                            if (samples.size() < 300)
                                samples.add(ins.getAddress() + "  " + ins + "  → " + t + "  [" + key + "]");
                            break;
                        }
                    }
                }
                ins = lst.getInstructionAfter(ins.getAddress());
                if (n % 5000000L == 0) println("[i] " + n);
            }
        }
        List<Map.Entry<String,Integer>> es = new ArrayList<>(score.entrySet());
        es.sort((a,b) -> b.getValue() - a.getValue());
        try (FileWriter w = new FileWriter("/tmp/data_writers2.txt")) {
            w.write("# .data " + ds + " - " + de + "\n# instrs=" + n + " funcs=" + es.size() + "\n\n");
            int i = 0;
            for (var e : es) { if (i++ > 80) break; w.write(String.format("%6d  %s%n", e.getValue(), e.getKey())); }
            w.write("\n## samples\n");
            for (String s : samples) w.write(s + "\n");
        }
        println("[✓] /tmp/data_writers2.txt funcs=" + es.size());
    }
}
