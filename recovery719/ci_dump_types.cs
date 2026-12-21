using System;
using System.IO;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;

class P
{
    static void Main(string[] a)
    {
        using var fs = File.OpenRead(a[0]);
        using var pe = new PEReader(fs);
        var md = pe.GetMetadataReader();
        int row = 0;
        foreach (var h in md.TypeDefinitions)
        {
            row++;
            var td = md.GetTypeDefinition(h);
            var name = md.GetString(td.Name);
            var ns = md.GetString(td.Namespace);
            bool nested = !td.GetDeclaringType().IsNil;
            string disp = nested ? name : (string.IsNullOrEmpty(ns) ? name : ns + "." + name);
            Console.WriteLine("umamusume\t" + row + "\t" + disp);
        }
        Console.Error.WriteLine("typedef rows: " + row);
    }
}
