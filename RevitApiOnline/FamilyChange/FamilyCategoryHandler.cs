using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;
using System.Windows;


namespace RevitApiOnline.FamilyChange
{
    public class FamilyCategoryHandler : IExternalEventHandler
    {
        public void Execute(UIApplication app)
        {
            Document doc = app.ActiveUIDocument.Document;
            var form = ChangeFamilyShowForm.formChangeFamilyType;
            var dataContext = form.DataContext as GridDataContext;
            FamilyCategoryVM familyCategoryVMSelected = dataContext.FamilyCategory;
            var familes = new FilteredElementCollector(doc).OfClass(typeof(Family))
            .Cast<Family>().Where(x => x.FamilyCategory.Id == dataContext.FamilyCategory.FamilyCategoryId);
            List<FamilyVM> listFamiyVm = new List<FamilyVM>();
            
            foreach (Family family in familes)
            {
                FamilyVM familyVm = new FamilyVM();
                familyVm.Id = family.Id;
                familyVm.FamilyName = family.Name;
                listFamiyVm.Add(familyVm);
            }
            ChangeFamilyShowForm.listFamilys = listFamiyVm;
            FamilyOriginTarget item1 = new FamilyOriginTarget();
            item1.Families = listFamiyVm;
            FamilyOriginTarget item2 = new FamilyOriginTarget();
            item2.Families = listFamiyVm;
            dataContext.ObservableFamilyOriginTargets.Add(item1);
            dataContext.ObservableFamilyOriginTargets.Add(item2);
            
        }
        public string GetName()
        {
            return "FamilyCategoryHandler";
        }
    }
}
