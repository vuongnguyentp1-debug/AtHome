using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RevitApiOnline.CreateWallByPoint
{
    [Transaction(TransactionMode.Manual)]
    public class CreateWallBinding : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {

            UIDocument uiDoc = commandData.Application.ActiveUIDocument;
            Document doc = uiDoc.Document;
            IEnumerable<WallType> wallTypeCollection = new FilteredElementCollector(doc).OfClass(typeof(WallType)).Cast<WallType>();
            List<WallTypeVM> listWallTypeVM = new List<WallTypeVM>();
            foreach (WallType wallType in wallTypeCollection)
            {
                WallTypeVM wallTypeVM = new WallTypeVM();
                wallTypeVM.TypeName = wallType.Name;
                wallTypeVM.Id = wallType.Id;
                listWallTypeVM.Add(wallTypeVM);
            }
            CreateWallAppShow.ShowForm();
            CreateWallAppShow.FormCreateWall.comboboxWallType.ItemsSource = listWallTypeVM;
            CreateWallDataContext createWallDataContext = new CreateWallDataContext();
            createWallDataContext.Height = 3000;
            return Result.Succeeded;
        }
    }
}
