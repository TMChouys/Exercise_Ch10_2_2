namespace Exercise_Ch10_2_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string userInput;
            Console.Write("請輸入業務編號=>");
            userInput = Console.ReadLine() ?? "0";
            int id = Convert.ToInt16(userInput);
            Console.Write("請輸入姓名=>");
            string name = Console.ReadLine() ?? "";
            Console.Write("請輸入業績=>");
            userInput = Console.ReadLine() ?? "0";
            int sales = Convert.ToInt16(userInput);
            Console.WriteLine("----------------");
            Salesperson s = new Salesperson(id, name, sales);
            Console.WriteLine(s.Info());
            Console.WriteLine(s.GetName());
            Console.WriteLine(s.GetSalesName());
            Console.Read();
        }
    }
}
