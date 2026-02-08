using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UIFramework;


namespace RevitApiOnline.PutAirterminal
{
    public class PutAirHandler : IExternalEventHandler
    {
        public void Execute(UIApplication app)
        {
            UIDocument uiDoc = app.ActiveUIDocument;
            Document doc = uiDoc.Document;
            AirDataContext dataContext =
            AirterminalAppShow.formPutAir.DataContext as AirDataContext;

            if (dataContext == null)
            {
                TaskDialog.Show("Error", "DataContext is null");
                return;
            }

            if (dataContext.FamilySelected == null)
            {
                TaskDialog.Show("Warning", "Please select Family");
                return;
            }

            if (dataContext.TypeSelected == null)
            {
                TaskDialog.Show("Warning", "Please select Type");
                return;
            }

            if (dataContext.LevelSelected == null)
            {
                TaskDialog.Show("Warning", "Please select Level");
                return;
            }
            FamilySymbol symbol = doc.GetElement(dataContext.TypeSelected.Id) as FamilySymbol;
            Level level = dataContext.LevelSelected;
            double offset = UnitUtils.ConvertToInternalUnits(dataContext.Offset, UnitTypeId.Millimeters);
            while (true)
            {
                XYZ point = null;
                try
                {
                    // 1. Người dùng pick 1 điểm trên màn hình Revit
                    point = uiDoc.Selection.PickPoint("Pick a point");
                    FamilyInstance instance = null;

                    // 2. Transaction tạo FamilyInstance
                    using (Transaction t = new Transaction(doc, "PutTerminal"))
                    {
                        t.Start();
                        // Kích hoạt FamilySymbol nếu chưa active
                        if (!symbol.IsActive)
                            symbol.Activate();

                        // Tạo Family tại point, level, loại NonStructural
                        instance = doc.Create.NewFamilyInstance(
                            point,
                            symbol,
                            level,
                            Autodesk.Revit.DB.Structure.StructuralType.NonStructural
                        );

                        t.Commit();
                    }

                    // 3. Transaction set Offset cho instance vừa tạo
                    using (Transaction t2 = new Transaction(doc, "SetOffset"))
                    {
                        t2.Start();

                        // Lấy parameter Offset / Elevation của instance
                        Parameter offsetPara =
                            instance.get_Parameter(BuiltInParameter.INSTANCE_ELEVATION_PARAM);

                        // Set giá trị offset (đã convert sang feet)
                        offsetPara.Set(offset);

                        t2.Commit();
                    }
                }

                catch
                {
                    // 4. Khi user nhấn ESC hoặc cancel PickPoint → thoát vòng while
                    break;
                }
            }


        }

        public string GetName()
        {
            return "PutAir";

        }
    }
}
