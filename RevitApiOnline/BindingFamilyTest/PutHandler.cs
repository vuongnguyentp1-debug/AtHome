using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Autodesk.Revit.DB;

namespace RevitApiOnline.BindingFamilyTest
{
    public class PutHandler : IExternalEventHandler
    {
        public void Execute(UIApplication app)
        {
            UIDocument uiDoc = app.ActiveUIDocument;
            Document doc = app.ActiveUIDocument.Document;
            DataConText dataContext = AppShow.formCreateWpf.DataContext as DataConText;
            Level level = dataContext.LevelSelected;
            FamilySymbol familySymbol = doc.GetElement(dataContext.FamilyTypeSelected.Id) as FamilySymbol;
            double offSet = UnitUtils.ConvertToInternalUnits(dataContext.Offset, UnitTypeId.Millimeters);
            while (true)
            {
                XYZ point = null;
                try
                {
                    point = uiDoc.Selection.PickPoint("Pick a point");
                    FamilyInstance instance = null;
                    using (Transaction t = new Transaction(doc, "PutTerminal"))
                    {
                        t.Start();
                        if (!familySymbol.IsActive) familySymbol.Activate();
                        instance = doc.Create.NewFamilyInstance(point, familySymbol, level, Autodesk.Revit.DB.Structure.StructuralType.NonStructural);
                        t.Commit();
                    }
                    using (Transaction t2 = new Transaction(doc, "SetOffset"))
                    {
                        t2.Start();
                        Parameter offsetPara = instance.get_Parameter(BuiltInParameter.INSTANCE_ELEVATION_PARAM);
                        offsetPara.Set(offSet);
                        t2.Commit();
                    }
                }
                catch
                {
                    break;
                }
            }
        }


        public string GetName()
        {
            return "PutHandler";


        }
    }
}
