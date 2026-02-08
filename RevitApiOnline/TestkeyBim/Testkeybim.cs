using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Mechanical;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows;


namespace RevitApiOnline.TestkeyBim
{
    [Transaction(TransactionMode.Manual)] // CAI NAY DE MOI KHI DATABASE TRONG REVIT NAY MINH SE DONG MO MANUAL
    public class Testkeybim : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uiDoc = commandData.Application.ActiveUIDocument;
            Document doc = uiDoc.Document;
            View view = doc.ActiveView;
            Level level = view.GenLevel;
            MessageBox.Show("Vuong"






            return Result.Succeeded;
        }
        public static L
    }

}


