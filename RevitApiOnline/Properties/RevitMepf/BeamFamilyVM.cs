using Autodesk.Revit.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RevitApiOnline.Properties.RevitMepf
{
    public class DataGridItemsSource
    {
        //Family
        public List<BeamFamilyVM> BeamFamilies { get; set; }
        public BeamFamilyVM SelectedFamily { get; set; }
        //Family ComBoBox
        public List<FamilySymbolVM> FamilySymbols { get; set; }
        public FamilySymbolVM SelectedSymBol { get; set; }
        //Parameter ComBoBox
        public List<ParameterVm> ParameterVms { get; set; }
        public ParameterVm SelectedParameter { get; set; }
    }
    public class BeamFamilyVM
    {
        public string FamilyName { get; set; }
        public ElementId FamilyId { get; set; }

    }
    public class FamilySymbolVM
    {
        public string TypeName { get; set; }
        public ElementId TypeId { get; set; }

    }
    public class ParameterVm
    {
        public string ParameterName { get; set; }
        public ElementId ParameterId { get; set; }

    }

}
