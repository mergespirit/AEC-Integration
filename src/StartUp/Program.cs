using System;
using System.Threading.Tasks;
using Business;

namespace StartUp
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var ifcPath = args.Length > 0 ? args[0] : "Sample.ifc";
            Console.WriteLine($"Processing IFC: {ifcPath}");

            var processor = new IFCProcessor();
            await processor.Process(ifcPath);
        }
    }
}
