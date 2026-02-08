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
using Autodesk.Revit.UI;

namespace RevitApiOnline.CreateWallTypeTest
{
    /// <summary>
    /// Interaction logic for WallWpf.xaml
    /// </summary>
    public partial class WallWpf : Window
    {
        private readonly ExternalEvent _startPointClick;
        private readonly ExternalEvent _endPointClick;
        private readonly ExternalEvent _drawPointClick;

        public WallWpf(ExternalEvent startPointClick, ExternalEvent endPointClick, ExternalEvent drawPointClick)
        {
            InitializeComponent();
            _startPointClick = startPointClick;
            _endPointClick = endPointClick;
            _drawPointClick = drawPointClick;

        }

        private void btnOk(object sender, RoutedEventArgs e)
        {
            _drawPointClick.Raise();
        }

        private void btnStart(object sender, RoutedEventArgs e)
        {
            _startPointClick.Raise();
        }

        private void btnEnd(object sender, RoutedEventArgs e)
        {
            _endPointClick.Raise();
        }
    }
}
