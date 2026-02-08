using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace RevitApiOnline.ChangeFamily
{
    public class FamilyOrigin : INotifyPropertyChanged
    {
        private List<FamilyVM> familes;
        public List<FamilyVM> Families
        {
            get { return familes; }
            set { familes = value; OnPropertyChanged(nameof(Families)); }
        }

        private FamilyVM family;
        public FamilyVM Family
        {
            get { return family; }
            set { family = value; OnPropertyChanged(nameof(Family)); }
        }
        private List<FamilyTypeVM> listFamilyType;
        public List<FamilyTypeVM> ListFamilyType
        {
            get { return listFamilyType; }
            set { listFamilyType = value; OnPropertyChanged(nameof(ListFamilyType)); }
        }
        private FamilyTypeVM familyType;
        public FamilyTypeVM FamilyType
        {
            get { return familyType; }
            set { familyType = value; OnPropertyChanged(nameof(FamilyType)); }
        }
        private FamilyTypeVM typeOrigin;
        public FamilyTypeVM TypeOrigin
        {
            get { return typeOrigin; }
            set { typeOrigin = value; OnPropertyChanged(nameof(TypeOrigin)); }
        }
        private FamilyTypeVM typeTarget;
        public FamilyTypeVM TypeTarget
        {
            get { return typeTarget; }
            set { typeTarget = value; OnPropertyChanged(nameof(TypeTarget)); }
        }
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] String propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
