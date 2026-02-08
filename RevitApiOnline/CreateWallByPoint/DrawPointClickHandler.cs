using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RevitApiOnline.CreateWallByPoint
{
    internal class DrawPointClickHandler : IExternalEventHandler
    {
        public void Execute(UIApplication app)
        {
            Document doc = app.ActiveUIDocument.Document;
            
            CreateWallDataContext createWallDataContext = CreateWallAppShow.FormCreateWall.DataContext as CreateWallDataContext;
            WallTypeVM wallTypeVm = createWallDataContext.WallType;
            double height = createWallDataContext.Height;
            XYZ startPoint = CreateWallAppShow.StarPoint;
            XYZ endPoint = CreateWallAppShow.EndPoint;
            Line line=Line.CreateUnbound(startPoint, endPoint); 
            double heightFeeet=UnitUtils.ConvertFromInternalUnits(height,UnitTypeId.Millimeters);
        

        using(Transaction t=new Transaction(doc,"CreateWall"))
    {
                t.Start();
                Wall.Create(doc, line, wallTypeVm.Id, doc.ActiveView.GenLevel.Id, heightFeeet, 0, false, false);
                t.Commit();
    }
}

        public string GetName()
        {
            return "DrawPointClickHandler";
        }
    }
}
