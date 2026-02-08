using Autodesk.Revit.DB;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace RevitApiOnline.BindingFamilyTest
{
    public class DataConText : INotifyPropertyChanged
    {
        public FamilyVM FamilySelected { get; set; }
        public FamilyType FamilyTypeSelected { get; set; }
        public Level LevelSelected { get; set; }
        public double Offset { get; set; }

        private List<FamilyType> listFamilyType;
        public List<FamilyType> ListFamilyType
        {
            get { return listFamilyType; }
            set { listFamilyType = value; OnPropertyChanged(nameof(ListFamilyType)); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string propertyName ="")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
        
