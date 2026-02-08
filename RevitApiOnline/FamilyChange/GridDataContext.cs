using Microsoft.Office.Interop.Excel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace RevitApiOnline.FamilyChange
{


    public class GridDataContext : INotifyPropertyChanged
    {
        public string Name { get; set; }
        public int SelectedSize { get; set; }
        

        public void Reset()
        {
            Name = string.Empty;
            SelectedSize = -1;
            ObservableFamilyOriginTargets.Clear();
                   }
                   

        private FamilyCategoryVM familyCategory;
        public FamilyCategoryVM FamilyCategory
        {
            get { return familyCategory; }
            set { familyCategory = value; OnPropertyChanged(nameof(FamilyCategory)); }
        }
        private ObservableCollection<FamilyOriginTarget> observableFamilyOriginTargets;
        public ObservableCollection<FamilyOriginTarget> ObservableFamilyOriginTargets
        {
            get { return observableFamilyOriginTargets; }
            set { observableFamilyOriginTargets = value; OnPropertyChanged(nameof(ObservableFamilyOriginTargets)); }

        }
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}













