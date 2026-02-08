using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using RevitApiOnline.CreateWallByPoint;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RevitApiOnline.CreateWallTypeTest
{
    [Transaction(TransactionMode.Manual)]
    public class CreateWallBindingTest : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uiDOc = commandData.Application.ActiveUIDocument;
            Document doc = uiDOc.Document;
           
            IEnumerable<Wall> wallNameCollection = new FilteredElementCollector(doc).OfClass(typeof(Wall)).Cast<Wall>();
            IEnumerable<WallType> typeNameCollection = new FilteredElementCollector(doc).OfClass(typeof(WallType)).Cast<WallType>();
            List<WallVM> listWallName = new List<WallVM>();
            foreach (Wall wall in wallNameCollection)
            {
                WallVM wallVM = new WallVM();
                wallVM.NameWall = wall.Name;
                wallVM.id = wall.Id;
                listWallName.Add(wallVM);
            }
            List<WallTypeVM> listWallTypeName = new List<WallTypeVM>();
            foreach (WallType wallTypeName in typeNameCollection)
            {
            WallTypeVM wallTypeVM = new WallTypeVM();
                wallTypeVM.idType = wallTypeName.Id; 
                wallTypeVM.TypeName = wallTypeName.Name;    
                listWallTypeName.Add(wallTypeVM);
            }
            ShowForm.ShowForm1();
            ShowForm.FormCreateWall.comboboxWall.ItemsSource = listWallName;
            ShowForm.FormCreateWall.comboboxType.ItemsSource = listWallTypeName;
            List<Element>lists=uiDOc.Selection.GetElementIds().Select(x=>doc.GetElement(x)).ToList();
            List<Element>listEleemnet=uiDOc.Selection.GetElementIds().Select(x => doc.GetElement(x)).ToList ();
           List<Family>listFamily= new FilteredElementCollector(doc).OfClass(typeof(Family)).Cast<Family>().ToList();
           List<Element> listE=new FilteredElementCollector(doc).OfCategory(BuiltInCategory.OST_MassFloor_Obsolete_IdInWrongRange).ToList();
            ElementCategoryFilter r = new ElementCategoryFilter(BuiltInCategory.OST_IOS);
            ElementCategoryFilter ro = new ElementCategoryFilter(BuiltInCategory.OST_AbutmentWalls);
            List<ElementFilter>li=new List<ElementFilter>();
           
            
           





            return Result.Succeeded;
        }
    }
}
