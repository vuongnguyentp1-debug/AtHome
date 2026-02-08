using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Autodesk.Revit.UI;


namespace RevitApiOnline.BindingFamilyTest
{
    public static class AppShow
    {
        public static CreateWPF formCreateWpf;
        public static void ShowFormm()
        {
            PutHandler putAirTerminal = new PutHandler();
            ExternalEvent externalPut = ExternalEvent.Create(putAirTerminal);
            TypeHandler typeHandler = new TypeHandler();
            ExternalEvent externalType = ExternalEvent.Create(typeHandler);
            formCreateWpf = new CreateWPF(externalPut, externalType);
            formCreateWpf.Show();
        }
    }
}
