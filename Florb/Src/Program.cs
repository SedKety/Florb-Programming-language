using Lokad.ILPack;
using System.Reflection;
using System.Reflection.Emit;
class Program
{
    static void Main(string[] args)
    {
        var path = @"C:\\Users\\nobem\\Documents\\Github\\Florb-Programming-language\\Florb\\Src\\Test.florb";
        Compiler.Compile(path, "nuh");
    }
}
