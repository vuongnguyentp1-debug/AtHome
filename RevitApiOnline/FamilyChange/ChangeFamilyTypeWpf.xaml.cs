using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace RevitApiOnline.FamilyChange
{
    /// <summary>
    /// Interaction logic for ChangeFamilyTypeWpf.xaml
    /// </summary>
    public partial class ChangeFamilyTypeWpf : Window
    {
        private Document _doc;

        public ChangeFamilyTypeWpf(Document doc)
        {
            InitializeComponent();
            _doc = doc;
        }
        private ExternalEvent _changeTypeEvent;
        private ExternalEvent _familyCategoryEvent;
        private ExternalEvent _getTypeEvent;
        public ChangeFamilyTypeWpf(ExternalEvent familyCategoryEvent,
                             ExternalEvent changeTypeEvent,
                             ExternalEvent getTypeEvent)
        {
            InitializeComponent();
            _familyCategoryEvent = familyCategoryEvent;
            _changeTypeEvent = changeTypeEvent;
            _getTypeEvent = getTypeEvent;
        }


        public ChangeFamilyTypeWpf()
        {
            InitializeComponent();
        }

        private void familySelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _familyCategoryEvent.Raise();
        }


        private void comboboxFamily(object sender, SelectionChangedEventArgs e)
        {
            _getTypeEvent.Raise();
        }
        private void btnAdd(object sender, RoutedEventArgs e)
        {
            var dataContext = this.DataContext as GridDataContext;
            FamilyOriginTarget familyOriginTarget = new FamilyOriginTarget();
            familyOriginTarget.Families = ChangeFamilyShowForm.listFamilys;
            dataContext.ObservableFamilyOriginTargets.Add(familyOriginTarget);
        }

        private void btnClear(object sender, RoutedEventArgs e)
        {
            if (this.DataContext is GridDataContext vm)
            {
                vm.Reset();
            }
        }

        private void btnOK(object sender, RoutedEventArgs e)
        {
            _changeTypeEvent.Raise();
        }   
    }
    }

