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

namespace RevitApiOnline.ChangeFamily
{
    /// <summary>
    /// Interaction logic for FamilyChangeWpf.xaml
    /// </summary>
    public partial class FamilyChangeWpf : Window
    {
        private ExternalEvent _familyCategoryEvent;
        private ExternalEvent _changeTypeEvent;
        private ExternalEvent _getTypeHandler;
        public FamilyChangeWpf(ExternalEvent familyCategoryEvent, ExternalEvent changeTypeEvent, ExternalEvent getTypeHandler)
        {
            InitializeComponent();
            _familyCategoryEvent = familyCategoryEvent;
            _changeTypeEvent = changeTypeEvent;
            _getTypeHandler = getTypeHandler;
        
        }

        private void familyCategory(object sender, SelectionChangedEventArgs e)
        {
            _familyCategoryEvent.Raise();
        }
    }
}
