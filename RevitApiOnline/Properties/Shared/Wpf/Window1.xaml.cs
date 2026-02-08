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
using System.Windows.Shapes;

namespace RevitApiOnline.Properties.Shared.Wpf
{
    /// <summary>
    /// Interaction logic for Window1.xaml
    /// </summary>
    public partial class Window1 : Window
    {
        public Window1()
        {
            InitializeComponent();
        }

        private void textBoxValueChange(object sender, TextChangedEventArgs e)
        {
            System.Windows.Controls.TextBox textBox=sender as System.Windows.Controls.TextBox;  
          String valueText=   textBox.Text;   
        }

        private void btnOK(object sender, RoutedEventArgs e)
        {
            string valueText = textBoxDemo.Text;
            bool isCheckAll=checkBoxAll.IsChecked==true;
            bool isCheckMale = checkBoxMale.IsChecked==true;
            bool isCheckFeMale = checkBoxFeMale.IsChecked == true;
        }
    }
}
