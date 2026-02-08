using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Electrical;
using Autodesk.Revit.DB.Mechanical;
using Autodesk.Revit.UI;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Collections.ObjectModel;
using System.Security.Cryptography.X509Certificates;

namespace RevitApiOnline.FamilyChange
{
    [Transaction(TransactionMode.Manual)]
    public class FamilyChangeBinding : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uiDoc = commandData.Application.ActiveUIDocument;
            Document doc = uiDoc.Document;
            GridDataContext dataGridContext = new GridDataContext();
            dataGridContext.ObservableFamilyOriginTargets = new ObservableCollection<FamilyOriginTarget>();
            Categories categories = doc.Settings.Categories;
            List<FamilyCategoryVM> listFamilyCategory = new List<FamilyCategoryVM>();
            foreach (Category category in categories)
            {
                if (category.Id.Value == (long)BuiltInCategory.OST_StructuralColumns ||
                     category.Id.Value == (long)BuiltInCategory.OST_MechanicalEquipment ||
                     category.Id.Value == (long)BuiltInCategory.OST_PipeAccessory ||
                     category.Id.Value == (long)BuiltInCategory.OST_PipingSystem ||
                     category.Id.Value == (long)BuiltInCategory.OST_PipeFitting)
                {
                    FamilyCategoryVM familyCategoryVM = new FamilyCategoryVM();
                    familyCategoryVM.FamilyCategoryId = category.Id;
                    familyCategoryVM.FamilyCategoryName = category.Name;
                    listFamilyCategory.Add(familyCategoryVM);
                }
            }
            ChangeFamilyShowForm.ShowForm();
            ChangeFamilyShowForm.formChangeFamilyType.comboboxCategoryChange.ItemsSource = listFamilyCategory;
            ChangeFamilyShowForm.formChangeFamilyType.DataContext = dataGridContext;
            
            
  


            return Result.Succeeded;

        }
    }
}
