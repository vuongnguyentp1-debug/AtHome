using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;


namespace RevitApiOnline.BindingFamilyTest
{
    [Transaction(TransactionMode.Manual)]
    public class BindingFamily : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uiDoc = commandData.Application.ActiveUIDocument;
            Document doc = uiDoc.Document;
            List<Family> listFamilyCollection = new FilteredElementCollector(doc)
               .OfClass(typeof(Family)).
               Cast<Family>().Where(x => x.FamilyCategoryId.Value == (long)BuiltInCategory.OST_DuctTerminal).ToList();
            //IEnumerable<FamilySymbol> listFamilyCollection=new FilteredElementCollector(doc).OfCategory(BuiltInCategory.OST_DuctTerminal).OfClass(typeof(FamilySymbol)).Cast<FamilySymbol>().ToList();
            List<FamilyVM> listFamilyVM = new List<FamilyVM>();
            var familyVM1 = listFamilyCollection.Select(x => new FamilyVM { FamilyName = x.Name, Id = x.Id });
            IEnumerable<Level> levelName = new FilteredElementCollector(doc).OfClass(typeof(Level)).Cast<Level>();
            //foreach (Family familyCollec in listFamilyCollection)
            //{
            //    FamilyVM familyVM = new FamilyVM(); 
            //    familyVM.FamilyName = familyCollec.Name;
            //    familyVM.Id = familyCollec.Id;  
            //    listFamilyVM.Add(familyVM); 
            //}
            AppShow.ShowFormm();
            AppShow.formCreateWpf.comboboxFamily.ItemsSource = familyVM1;
            AppShow.formCreateWpf.comboboxLevel.ItemsSource = levelName;
            DataConText dataConText = new DataConText();
            dataConText.Offset = 0;
            AppShow.formCreateWpf.DataContext = dataConText;
            return Result.Succeeded;

        }
    }
}
