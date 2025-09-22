namespace CoreProjectForJenkins
{
    internal class Program
    {
        public void Add()
        {
            int a = 10;
            int b = 20;
            int c = a + b;
            Console.WriteLine("Add=" + c);
        }
        static void Main(string[] args)
        {
            Program p = new Program();
            p.Add();
        }
    }
}
