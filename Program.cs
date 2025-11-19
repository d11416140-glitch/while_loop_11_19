namespace _1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool continueloop = false;
            do {
                Console.WriteLine("請輸入true繼續，輸入false結束");
                continueloop=Convert.ToBoolean(Console.ReadLine());
            }while (continueloop);
                
        }
    }
}
