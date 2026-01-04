namespace Interface_Test
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Task.Run(Run);
            var temp = Console.ReadLine();
        }
        static async void Run()
        {
            for (int i = 0; i < 10; i++)
            {
                var test = new Test();
                test.i = i;
            }
            await Task.Delay(10000);
            Console.WriteLine("Hi");
        }
    }


    public class Test
    {
        public int i;
        ~Test()
        {
            Console.WriteLine(i);
        }
    }
}
