using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Autodesk.Revit.DB;
using System.Windows.Forms;


namespace RevitApiOnline.PutAirterminal
{
    public class ChangeTypeHandler : IExternalEventHandler
    {
        public void Execute(UIApplication app)
        {
            Document doc = app.ActiveUIDocument.Document;
            AirDataContext dataContext = AirterminalAppShow.formPutAir.DataContext as AirDataContext;
            FamilyVM familySelect = dataContext.FamilySelected;
            Family family = doc.GetElement(familySelect.Id) as Family;
            List<FamilyTypeVM> listTypeVM = new List<FamilyTypeVM>();
            foreach (ElementId id in family.GetFamilySymbolIds())
            {
                FamilySymbol familySymbol = doc.GetElement(id) as FamilySymbol;
                FamilyTypeVM familyTypeVM = new FamilyTypeVM();
                familyTypeVM.TypeName = familySymbol.Name;
                familyTypeVM.Id = familySymbol.Id;
                listTypeVM.Add(familyTypeVM);
            }
            dataContext.ListFamilyTypeVm = listTypeVM;
        }
        public string GetName()
        {
            return "ChangeType";

        }
    }
}
