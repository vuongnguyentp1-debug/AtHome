using Autodesk.Revit.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RevitApiOnline.CreateWallTypeTest
{
    public class WallTypeVM
    {
        
        public string TypeName { set; get; }
        public ElementId idType { set; get; }    
    }
}
