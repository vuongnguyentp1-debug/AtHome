
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RevitApiOnline.PutAirterminal
{
    public static class AirterminalAppShow
    {
        public static PutAirWpf formPutAir;
        public static void ShowForm()
        {

            ChangeTypeHandler changeTypeHandler = new ChangeTypeHandler();
            ExternalEvent changeTypeEvent = ExternalEvent.Create(changeTypeHandler);
            PutAirHandler putAirHandler = new PutAirHandler();
            ExternalEvent putAirEvent = ExternalEvent.Create(putAirHandler);
            formPutAir = new PutAirWpf(putAirEvent,changeTypeEvent);
            formPutAir.Show();
        }
    }
}
