
using System.Reflection;
using System.Reflection.Emit;

internal class Print : Method
{

    public override bool IsWord(string word)
    {
        return word == "Print";
    }

    //public override Type Finalize(ModuleBuilder moduleBuilder)
    //{
    //    var typeBuilder = moduleBuilder.DefineType("HelloWorld", TypeAttributes.Public);
    //    var methodBuilder = typeBuilder.DefineMethod("Print", MethodAttributes.Public | MethodAttributes.Static);

    //    var il = methodBuilder.GetILGenerator();
    //    il.Emit(OpCodes.Ldstr, "Hello World!");

    //    var parameterTypes = new Type[1];
    //    parameterTypes[0] = typeof(string);

    //    var consoleType = Type.GetType("System.Console, System.Console", true);
    //    var methodInfo = consoleType?.GetMethod(nameof(Console.WriteLine), parameterTypes);

    //    il.Emit(OpCodes.Call, methodInfo!);
    //    il.Emit(OpCodes.Ret);

    //    return typeBuilder.CreateType();
    //}
}

