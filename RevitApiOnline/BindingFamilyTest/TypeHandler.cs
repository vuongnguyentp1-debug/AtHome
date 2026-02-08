using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace RevitApiOnline.BindingFamilyTest
{
    public class TypeHandler : IExternalEventHandler
    {
        public void Execute(UIApplication app)
        {

            Document doc = app.ActiveUIDocument.Document;
            DataConText dataContext = AppShow.formCreateWpf.DataContext as DataConText;
            FamilyVM selectedFam = dataContext.FamilySelected;
            Family selectedFamily = doc.GetElement(selectedFam.Id) as Family;
            List<FamilyType> listFamilyType = new List<FamilyType>();
            FamilySymbol familySymbol1=doc.GetElement(selectedFam.Id) as FamilySymbol;
            foreach (ElementId id in selectedFamily.GetFamilySymbolIds())
            {
                FamilySymbol familySymbol = doc.GetElement(id) as FamilySymbol;
                FamilyType familyType = new FamilyType();
                familyType.FamilyTypeName = familySymbol.Name;
                familyType.Id = familySymbol.Id;
                listFamilyType.Add(familyType);
            }
            dataContext.ListFamilyType = listFamilyType;
        }
        public string GetName()
        {
            return "TypeHandler";
        }
    }
}
