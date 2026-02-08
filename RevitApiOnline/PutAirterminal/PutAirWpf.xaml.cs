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

namespace RevitApiOnline.PutAirterminal
{
    /// <summary>
    /// Interaction logic for PutAirWpf.xaml
    /// </summary>
    public partial class PutAirWpf : Window
    {
        private ExternalEvent _putAirEvent;
        private ExternalEvent _changeTypeEvent;
        public PutAirWpf(ExternalEvent putAirEvent, ExternalEvent changeTypeEvent)
        {
            InitializeComponent();
            _putAirEvent = putAirEvent;
            _changeTypeEvent = changeTypeEvent;
           
        }

     

        private void btnOk(object sender, RoutedEventArgs e)
        {
            _putAirEvent.Raise();
        }
        private void comboboxChange(object sender, SelectionChangedEventArgs e)
        {
            _changeTypeEvent.Raise();
        }
    }
}
