using Autodesk.Revit.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RevitApiOnline.CreateWallByPoint
{
    public class WallTypeVM
    {
        public string TypeName {  get; set; }       
        public ElementId Id { get; set; } 

    }
}
