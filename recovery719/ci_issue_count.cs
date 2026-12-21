using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using System.Text.Json;

class P
{
    static void Main(string[] a)
    {
        using var fs = File.OpenRead(a[0]);
        using var pe = new PEReader(fs);
        var md = pe.GetMetadataReader();
        var prefixes = new[] { "Method not found @", "Unmanaged memory load:", "Indirect jump:", "Indirect call:", "Not implemented instruction:" };
        int total = 0, methods = 0, withBody = 0;
        var byMsg = new Dictionary<string, int>();
        var byMethod = new Dictionary<string, int>();
        foreach (var mh in md.MethodDefinitions)
        {
            var m = md.GetMethodDefinition(mh);
            methods++;
            var name = md.GetString(m.Name);
            var td = md.GetTypeDefinition(m.GetDeclaringType());
            var tn = md.GetString(td.Name);
            var ns = md.GetString(td.Namespace);
            var full = (string.IsNullOrEmpty(ns) ? "" : ns + ".") + tn + "::" + name;
            int rva = m.RelativeVirtualAddress;
            if (rva == 0) continue;
            var body = pe.GetMethodBody(rva);
            var il = body.GetILBytes();
            if (il == null || il.Length < 5) continue;
            withBody++;
            for (int i = 0; i + 4 < il.Length; i++)
            {
                if (il[i] != 0x72) continue;
                int tok = BitConverter.ToInt32(il, i + 1);
                if ((tok >> 24) != 0x70) continue;
                string s;
                try { s = md.GetUserString(MetadataTokens.UserStringHandle(tok & 0xFFFFFF)); }
                catch { continue; }
                if (!prefixes.Any(p => s.StartsWith(p))) continue;
                total++;
                byMsg[s] = byMsg.GetValueOrDefault(s) + 1;
                byMethod[full] = byMethod.GetValueOrDefault(full) + 1;
                i += 4;
            }
        }
        var outp = new
        {
            dll = Path.GetFileName(a[0]),
            methods_in_dll = methods,
            methods_with_il_body = withBody,
            issues_total = total,
            by_message = byMsg.OrderByDescending(x => x.Value).ToDictionary(x => x.Key, x => x.Value),
            by_method_top300 = byMethod.OrderByDescending(x => x.Value).Take(300).ToDictionary(x => x.Key, x => x.Value)
        };
        File.WriteAllText(a[1], JsonSerializer.Serialize(outp, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine($"methods={methods} withBody={withBody} issues={total}");
    }
}
