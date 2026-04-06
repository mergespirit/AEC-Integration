using System;
using System.IO;
using System.Threading.Tasks;
using Domain;

namespace Business
{
    public class IFCProcessor
    {
        public Task Process(string ifcPath)
        {
            if (!File.Exists(ifcPath))
                throw new FileNotFoundException("IFC file not found", ifcPath);

            var reader = new IfcReader();
            var elements = reader.ReadIfc(ifcPath);
            var outPath = Path.ChangeExtension(ifcPath, ".json");
            reader.SaveJson(elements, outPath);
            Console.WriteLine($"Saved JSON to {outPath}");
            return Task.CompletedTask;
        }
    }
}
