using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace RevitApiOnline.FamilyChange
{
    public class GetFamilyTypeHandler : IExternalEventHandler
    {
        public static int IndexRowChanged = -1;

        public void Execute(UIApplication app)
        {
            Document doc = app.ActiveUIDocument.Document;
            var form = ChangeFamilyShowForm.formChangeFamilyType;
            var dataContext = form.DataContext as GridDataContext;
            FamilyOriginTarget rowSelected = form.dataGridChangeType.SelectedItem as FamilyOriginTarget;
            FamilyVM familySelected = rowSelected.Family;
            Family family = doc.GetElement(familySelected.Id) as Family;
            List<FamilyTypeVM> listTypeVm = new List<FamilyTypeVM>();
            foreach (ElementId typeId in family.GetFamilySymbolIds())
            {
                FamilySymbol symbol = doc.GetElement(typeId) as FamilySymbol;
                FamilyTypeVM typeVM = new FamilyTypeVM();
                typeVM.TypeName = symbol.Name;
                typeVM.TypeId = symbol.Id;
                listTypeVm.Add(typeVM);

            }

            rowSelected.ListFamilyType = listTypeVm;
        }







        public string GetName()
        {
            return "GetFamilyTypeHandler";
        }
    }
}
