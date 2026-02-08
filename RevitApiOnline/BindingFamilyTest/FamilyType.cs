using Autodesk.Revit.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RevitApiOnline.BindingFamilyTest
{
    public class FamilyType
    {
        public string FamilyTypeName {  get; set; }     
        public ElementId Id { get; set; }   
    }
}
