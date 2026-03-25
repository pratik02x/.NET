//using System;
//using System.Threading.Tasks;

//class Program
//{
//    static async Task Main(string[] args)
//    {
//        Console.WriteLine("Start");

//        await Task.Delay(3000); 

//        Console.WriteLine("End");
//    }
//}

using System;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("Start");

        await DoWork();

        Console.WriteLine("End");
    }

    static async Task DoWork()
    {
        Console.WriteLine("Working...");
        await Task.Delay(2000);
        Console.WriteLine("Work Done");
    }
}