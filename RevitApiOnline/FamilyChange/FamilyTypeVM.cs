using Autodesk.Revit.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RevitApiOnline.FamilyChange
{
    public class FamilyTypeVM
    {
        public string TypeName { get; set; }    
        public ElementId TypeId { get; set; }    
    }
}
