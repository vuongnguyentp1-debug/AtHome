using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using RevitApiOnline.DataGridLearn;
using RevitApiOnline.Properties.RevitMepf;
using System.Collections.Generic;
using System.Linq;
using static System.Net.WebRequestMethods;

namespace RevitApiOnline.DataGridLearn
{
    [Transaction(TransactionMode.Manual)]
    public class BeamBinding : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uiDoc = commandData.Application.ActiveUIDocument;
            Document doc = uiDoc.Document;
            View view = doc.ActiveView;
            Level level = view.GenLevel;
            //DataGridAppShow.ListFamilyBeam = familyCollection;
            DataContextGrid dataContextGrid = new DataContextGrid();    
            var familyCollection = new FilteredElementCollector(doc).OfClass(typeof(Family)).Cast<Family>().
                 Where(x => x.FamilyCategoryId.Value == (long)BuiltInCategory.OST_StructuralFraming).
                 ToList();
            //DataGridAppShow.ListFamilyBeam = familyCollection;
            List<DataContextGrid> listDataGrid = new List<DataContextGrid>();
            List<FamilyBeam> listBeamFamily = new List<FamilyBeam>();
            foreach (Family family in familyCollection)
            {
                FamilyBeam familyBeam = new FamilyBeam();
                familyBeam.FamilyName = family.Name;
                familyBeam.FamilyId = family.Id;
                listBeamFamily.Add(familyBeam);
                
            }
            foreach (Family family in familyCollection)
            {
                DataContextGrid dataGrid = new DataContextGrid();
                dataGrid.BeamFamily = listBeamFamily;
                listDataGrid.Add(dataGrid);

            }
            var form = new DataGridWPF();
            form.dataGridItem.ItemsSource = listDataGrid;   
            form.ShowDialog();  










            return Result.Succeeded;
        }
    }
}
