using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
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

namespace RevitApiOnline.BindingFamilyTest
{
    /// <summary>
    /// Interaction logic for CreateWPF.xaml
    /// </summary>
    public partial class CreateWPF : Window
    {
        private ExternalEvent _externalEvent;
        private ExternalEvent _externalType;
        public CreateWPF( ExternalEvent externalPut, ExternalEvent externalType)
        {
            InitializeComponent();
            _externalEvent = externalPut;   
            _externalType = externalType;   
        }

        private void btnPutTeminal(object sender, RoutedEventArgs e)
        {
            _externalEvent.Raise();
        }

        private void comboboxFamilyChanged(object sender, SelectionChangedEventArgs e)
        {
            _externalType.Raise();
        }
    }
}
