using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RevitApiOnline.LístBox
{
    public class WallListBoxVM
    {
        public  string NameWall { set; get; }   
        public ElementId WallId { set; get; }       
        public string LevelName { set; get; }       
        public ElementId LevelId { set; get; }  
    }
    
}
