using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

using Xbim.Ifc;
using Xbim.Ifc4.Interfaces;

namespace Domain
{
    public class IFCElement
    {
        public string? Name { get; set; }
        public string? GlobalId { get; set; }
        public string? ParentName { get; set; }
        public string? ParentGlobalId { get; set; }
    }

    public class IfcReader
    {
        // Read IFC and return a list of IFCElement objects
        public List<IFCElement> ReadIfc(string path)
        {
            var elements = new List<IFCElement>();

            using (var model = IfcStore.Open(path))
            {
                var objects = model.Instances.OfType<IIfcObject>();
                foreach (var obj in objects)
                {
                    string? parentName = null;
                    string? parentId = null;

                    try
                    {
                        var rels = obj.IsDecomposedBy?.FirstOrDefault();
                        var parent = rels?.RelatingObject;
                        parentName = parent?.Name;
                        parentId = parent?.GlobalId;
                    }
                    catch { }

                    elements.Add(new IFCElement
                    {
                        Name = obj.Name,
                        GlobalId = obj.GlobalId,
                        ParentName = parentName,
                        ParentGlobalId = parentId
                    });
                }
            }

            return elements;
        }

        // Save list as JSON to disk
        public void SaveJson(List<IFCElement> elements, string outPath)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(elements, options);
            File.WriteAllText(outPath, json);
        }
    }
}
