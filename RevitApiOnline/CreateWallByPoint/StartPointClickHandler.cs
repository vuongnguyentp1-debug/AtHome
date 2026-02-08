using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RevitApiOnline.CreateWallByPoint
{
    internal class StartPointClickHandler : IExternalEventHandler
    {
        public void Execute(UIApplication app)
        {
            UIDocument uidoc = app.ActiveUIDocument;
            XYZ pickPoint = uidoc.Selection.PickPoint("Pick Point");
            CreateWallAppShow.StarPoint = pickPoint;

        }

        public string GetName()
        {
            return "StartPointClickHandler";
        }
    }
}
