using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;

using System.Text;
using System.Threading.Tasks;
using Autodesk.Revit.DB;
using RevitApiOnline.FamilyChange;


namespace RevitApiOnline.ChangeFamily
{
    public class FamilyCategoryHandler : IExternalEventHandler
    {
        public void Execute(UIApplication app)
        {
            Document doc=app.ActiveUIDocument.Document;
            var form=ShowFormVM.formAppShow;
            var dataContext=form.DataContext as GridDataContext;
            dart
        }
        public string GetName()
        {
            return "FamilyCategory";
        }
    }
}
