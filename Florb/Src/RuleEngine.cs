using System.Reflection;
using System.Reflection.Emit;

static class RuleEngine
{
    private static Word[] words;

    public static void Initialize()
    {
        var wordClasses = Assembly.
            GetExecutingAssembly().
            GetTypes().
            Where(t => t.IsSubclassOf(typeof(Word))).ToArray();

        words = new Word[wordClasses.Length];
        for (int i = 0; i < wordClasses.Length; i++)
        {
            words[i] = (Word)Activator.CreateInstance(wordClasses[i]);
        }
    }

    public static Word[] Validate(string word)
    {
        return words.Where(w => w.IsWord(word)).ToArray();
    }
}

