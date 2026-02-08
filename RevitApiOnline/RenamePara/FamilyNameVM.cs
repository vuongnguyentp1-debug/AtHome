using Autodesk.Revit.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RevitApiOnline
{
    public class FamilyNameVM
    {
        public string Name { set; get; }
        public ElementId FamilyId { set; get; }
    }
}
