using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace RevitApiOnline.ChangeFamily
{
    public class GridDataContext : INotifyPropertyChanged
    {
        private FamilyCategoryVM familyCategory;
        public FamilyCategoryVM FamilyCategory
        {
            get { return familyCategory; }
            set { familyCategory = value; OnPropertyChanged(nameof(FamilyCategory)); }
        }
        private ObservableCollection<FamilyOrigin> observableFamilyOrigin;
        public ObservableCollection<FamilyOrigin> ObservableFamilyOrigin
        {
            get { return observableFamilyOrigin; }
            set { observableFamilyOrigin = value; OnPropertyChanged(nameof(ObservableFamilyOrigin)); }
        }
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] String propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
