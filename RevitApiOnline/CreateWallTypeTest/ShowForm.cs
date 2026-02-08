using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RevitApiOnline.CreateWallTypeTest
{
    public static class ShowForm
    {
        public static WallWpf FormCreateWall;
        public static void ShowForm1()
           
        {
            
            StartPointHandler startPointHandler = new StartPointHandler();
            ExternalEvent startPointClick = ExternalEvent.Create(startPointHandler);

            EndPointHandler endPointHandler = new EndPointHandler();
            ExternalEvent endPointClick = ExternalEvent.Create(endPointHandler);

            DrawPointHandler drawPointHandler = new DrawPointHandler();
            ExternalEvent drawPointClick = ExternalEvent.Create(drawPointHandler);


            FormCreateWall = new WallWpf(startPointClick,endPointClick,drawPointClick);

            FormCreateWall.Show();

        }
    }
}
