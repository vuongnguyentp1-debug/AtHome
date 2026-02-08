using Autodesk.Revit.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RevitApiOnline.ChangeFamily
{
    public class FamilyCategoryVM
    {
        public string CategoryName { set; get; }
        public ElementId CategoryId { set; get; }
    }
}