using Autodesk.Revit.DB;
using RevitApiOnline.FamilyChange;
using RevitApiOnline.Properties.RevitMepf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace RevitApiOnline.DataGridLearn
{
    public class DataContextGrid : INotifyPropertyChanged
    {
        //Combobox Family
        public List<FamilyBeam> BeamFamily { get; set; }
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] String propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        private FamilyBeam familyBeamSelected;
        public FamilyBeam FamilyBeamSelected
        {
            get { return familyBeamSelected; }
            set { familyBeamSelected = value; OnPropertyChanged(nameof(FamilyBeamSelected)); }
        }
        //Combobox FamilyType
        public List<FamilySymbol> BeamSymbol { get; set; }
        public FamilySymbol BeamSymbolSelected { get; set; }
        //Combobox Parameter
        public List<Parameter> BeamParameters { get; set; }
        public Parameter BeamParametersSelected { get; set; }
    }
    //Dung Class public
    public class FamilyBeam
    {
        public string FamilyName { get; set; }
        public ElementId FamilyId { get; set; }
    }
    public class FamilySymbol
    {
        public string TypeName { get; set; }
        public ElementId TypeId { get; set; }
    }
    public class Parameter
    {
        public string ParameterName { get; set; }
        public ElementId ParameterId { get; set; }


    }
}






