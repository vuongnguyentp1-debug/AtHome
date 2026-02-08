using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RevitApiOnline.ChangeFamily
{
    public class ChangeTypeHandler : IExternalEventHandler
    {
        public void Execute(UIApplication app)
        {
           
        }

        public string GetName()
        {
            return "ChangeTypeHandler";

        }
    }
}
