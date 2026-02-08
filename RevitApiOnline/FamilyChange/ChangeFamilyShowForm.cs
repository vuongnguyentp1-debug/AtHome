using Autodesk.Revit.UI;
using RevitApiOnline.BindingFamilyTest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RevitApiOnline.FamilyChange
{
    public static class ChangeFamilyShowForm
    {
        public static ChangeFamilyTypeWpf formChangeFamilyType;
        public static List<FamilyVM> listFamilys = new List<FamilyVM>();
        public static void ShowForm()
        {
            
            FamilyCategoryHandler familyCategoryHandler = new FamilyCategoryHandler();
            ExternalEvent familyCategoryEvent = ExternalEvent.Create(familyCategoryHandler);

            ChangeTypeHandler changeTypeHandler = new ChangeTypeHandler();
            ExternalEvent changeTypeEvent = ExternalEvent.Create(changeTypeHandler);

            GetFamilyTypeHandler getFamilyTypeHandler = new GetFamilyTypeHandler();
            ExternalEvent getTypeEvent = ExternalEvent.Create(getFamilyTypeHandler);

            formChangeFamilyType = new ChangeFamilyTypeWpf(familyCategoryEvent, changeTypeEvent, getTypeEvent);
            formChangeFamilyType.Show();
        }

    }
}
