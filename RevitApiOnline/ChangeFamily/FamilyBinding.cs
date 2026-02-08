using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;

namespace RevitApiOnline.ChangeFamily
{
    [Transaction(TransactionMode.Manual)]
    public class FamilyBinding : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            Document doc = commandData.Application.ActiveUIDocument.Document;
            GridDataContext dataContext = new GridDataContext();
            dataContext.ObservableFamilyOrigin = new ObservableCollection<FamilyOrigin>();
            Categories category = doc.Settings.Categories;
            List<FamilyCategoryVM> listFamilyCategory = new List<FamilyCategoryVM>();
            foreach (Category categoryVM in category)
            {
                if (categoryVM.Id.Value == (long)BuiltInCategory.OST_PipeAccessory ||
                categoryVM.Id.Value == (long)BuiltInCategory.OST_MechanicalEquipment ||
                categoryVM.Id.Value == (long)BuiltInCategory.OST_PipeFitting)
                {
                    FamilyCategoryVM familyCategoryVM = new FamilyCategoryVM();
                    familyCategoryVM.CategoryId = categoryVM.Id;
                    familyCategoryVM.CategoryName = categoryVM.Name;
                    listFamilyCategory.Add(familyCategoryVM);
                }

                ShowFormVM.formAppShow.comboboxFamilyCategory.ItemsSource = listFamilyCategory;
                ShowFormVM.formAppShow.DataContext = dataContext;       
            }
            return Result.Succeeded;
        }
    }
}
