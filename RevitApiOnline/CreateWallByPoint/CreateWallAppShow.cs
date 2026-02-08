using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.RightsManagement;
using System.Text;
using System.Threading.Tasks;

namespace RevitApiOnline.CreateWallByPoint
{
    public static class CreateWallAppShow
    {
        public static CreateWallWpf FormCreateWall;
        public static XYZ StarPoint;
        public static XYZ EndPoint;
        public static void ShowForm()
        {
            StartPointClickHandler startPointClickHandler = new StartPointClickHandler();
            ExternalEvent starPointClickEvent = ExternalEvent.Create(startPointClickHandler);

            EndPointClickHandler endPointClickHandler = new EndPointClickHandler();
            ExternalEvent endPointClickEvent = ExternalEvent.Create(endPointClickHandler);

            DrawPointClickHandler drawPointClickHandler = new DrawPointClickHandler();
            ExternalEvent drawPointClickEvent = ExternalEvent.Create(drawPointClickHandler);
              FormCreateWall = new CreateWallWpf(starPointClickEvent, endPointClickEvent, drawPointClickEvent);
            FormCreateWall.Show();

        }

    }
}
