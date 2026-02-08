using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RevitApiOnline.ChangeFamily
{
    public static class ShowFormVM
    {
        public static FamilyChangeWpf formAppShow; 
        public static void Form()
        {
            FamilyCategoryHandler familyCategoryHandler = new FamilyCategoryHandler();
            ExternalEvent familyCategoryEvent=ExternalEvent.Create(familyCategoryHandler);      

            ChangeTypeHandler changeTypeHandler = new ChangeTypeHandler();
            ExternalEvent changeTypeEvent=ExternalEvent.Create(changeTypeHandler);      

            GetTypeHandler getTypeHandler = new GetTypeHandler();
            ExternalEvent getTypeEvent=ExternalEvent.Create(getTypeHandler);      
            formAppShow = new FamilyChangeWpf(familyCategoryEvent, changeTypeEvent, getTypeEvent);
            formAppShow.Show(); 



        }



    }
}
