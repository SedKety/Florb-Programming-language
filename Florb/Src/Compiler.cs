using Lokad.ILPack;
using System.Reflection;
using System.Reflection.Emit;

static class Compiler
{
    private static AssemblyName name = new AssemblyName
    {
        Name = "Florb"
    };
    private static AssemblyBuilder _assemblybuilder = 
        AssemblyBuilder.DefineDynamicAssembly(name, AssemblyBuilderAccess.Run);

    private static ModuleBuilder _moduleBuilder = 
        _assemblybuilder.DefineDynamicModule("FlorbLib");

    private static TypeBuilder _typeBuilder = 
        _moduleBuilder.DefineType("FlorbProgram", TypeAttributes.Abstract | TypeAttributes.Sealed);

    private static MethodBuilder _printMethod;
    private static readonly HashSet<string> _definedMethods = new();


    private static List<string> _translatedScript = new List<string>();

    private static int _wordIndex = 0;
    public static void Compile(string codePath, string outputPath)
    {
        InjectPrint();
        Translate(codePath);

        for (_wordIndex = 0; _wordIndex < _translatedScript.Count; _wordIndex++)
        {
            if(_translatedScript[_wordIndex] == "fn")
            {
                CreateMethod(_translatedScript[++_wordIndex]);
            }
        }

        //Type = class(or struct, in our case a class)
        var type = _typeBuilder.CreateType();

        var assembly = Assembly.GetAssembly(type);

        var generator = new AssemblyGenerator();
        generator.GenerateAssembly(assembly, "./FlorbLib.dll");
        Log();
    }

    private static void Translate(string codePath)
    {
        StreamReader sr = new StreamReader(codePath);
        var script = sr.ReadToEnd();
        script += " ";

        var curWord = "";

        foreach (char curChar in script)
        {
            if (char.IsWhiteSpace(curChar))
            {
                if (string.IsNullOrWhiteSpace(curWord)) continue;
                _translatedScript.Add(curWord);
                curWord = string.Empty;
                continue;
            }
            curWord += curChar;
        }
    }



    public static void CreateMethod(string methodName)
    {
        if (!_definedMethods.Add(methodName))
        {
            Console.WriteLine("Double initialized a method.");
            return;
        }

        var methodBuilder = _typeBuilder.DefineMethod(
            methodName,
            MethodAttributes.Public | MethodAttributes.Static,
            typeof(void),
            Type.EmptyTypes
        );

        var il = methodBuilder.GetILGenerator();

        while (_wordIndex < _translatedScript.Count)
        {
            var curWord = _translatedScript[_wordIndex++];

            if (curWord == "}")
                break;

            
            if (curWord.StartsWith("print"))
            {
                il.Emit(OpCodes.Ldstr, _translatedScript[_wordIndex++]);
                il.Emit(OpCodes.Call, _printMethod);
            }

            
            else if (curWord == "int")
            {
                var varName = _translatedScript[_wordIndex++]; 
                _wordIndex++; //skips '='
                var value = int.Parse(_translatedScript[_wordIndex++]);

                var local = il.DeclareLocal(typeof(int));

                il.Emit(OpCodes.Ldc_I4, value);
                il.Emit(OpCodes.Stloc, local);      
            }

            
        }


        il.Emit(OpCodes.Ret);
    }



    private static void InjectPrint()
    {
        _printMethod = _typeBuilder.DefineMethod(
            "Print",
            MethodAttributes.Public | MethodAttributes.Static,
            typeof(void),
            new[] { typeof(string) }
        );

        var il = _printMethod.GetILGenerator();
        il.Emit(OpCodes.Ldarg_0);

        var writeLine = typeof(Console).GetMethod(
            nameof(Console.WriteLine),
            new[] { typeof(string) }
        )!;

        il.Emit(OpCodes.Call, writeLine);
        il.Emit(OpCodes.Ret);


        _printMethod.DefineParameter(
            1,                       
            ParameterAttributes.None,
            "input"                
        );

    }


    private static void Log()
    {
        foreach (string word in _translatedScript)
        {
            Console.WriteLine($"Input: {word}");
        }

        foreach (var method in _definedMethods)
        {
            Console.WriteLine($"Method: {method}");
        }
    }
}

