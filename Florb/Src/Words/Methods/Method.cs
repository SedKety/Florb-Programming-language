
using System.Reflection;
using System.Reflection.Emit;

abstract class Method : Word
{
    public override bool IsWord(string word)
    {
        return word == "fn";
    }
}

