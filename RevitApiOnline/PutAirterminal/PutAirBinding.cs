using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RevitApiOnline.PutAirterminal
{
    [Transaction(TransactionMode.Manual)]
    public class PutAirBinding : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            Document doc = commandData.Application.ActiveUIDocument.Document;
                                    IEnumerable<Family> familyCollection = new FilteredElementCollector(doc).OfClass(typeof(Family)).Cast<Family>().
            Where(x => x.FamilyCategoryId.Value == (long)BuiltInCategory.OST_DuctTerminal);
            List<FamilyVM> listFamilyVM = new List<FamilyVM>();
            foreach (Family family in familyCollection)
            {
                FamilyVM familyVM = new FamilyVM();
                familyVM.FamilyName = family.Name;
                familyVM.Id = family.Id;
                listFamilyVM.Add(familyVM);
            }
            IEnumerable<Level> levelCollection = new FilteredElementCollector(doc).OfClass(typeof(Level)).Cast<Level>();
            AirterminalAppShow.ShowForm();
            AirterminalAppShow.formPutAir.comboboxFamily.ItemsSource = listFamilyVM;
            AirterminalAppShow.formPutAir.comboboxLevel.ItemsSource = levelCollection;
            AirDataContext dataContext = new AirDataContext();
            dataContext.Offset=0;
            AirterminalAppShow.formPutAir.DataContext = dataContext;



           return Result.Succeeded;

        }
    }
}
