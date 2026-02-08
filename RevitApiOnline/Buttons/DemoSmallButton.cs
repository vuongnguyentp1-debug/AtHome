using Autodesk.Revit.UI;
using RevitApiOnline.CreatePiping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using UIFramework;
using adwindow = Autodesk.Windows;


namespace RevitApiOnline.Buttons
{
    public class DemoSmallButton
    {
        public void DemoSmall(UIControlledApplication app)
        {


            adwindow.RibbonTab ribbonTag = null;

            adwindow.RibbonControl ribbonControl = RevitRibbonControl.RibbonControl;
            foreach (var tag in ribbonControl.Tabs)
            {
                if (tag.AutomationName == AppConstants.TabName)
                {
                    ribbonTag = tag;
                    break;
                }
            }
            if (ribbonTag == null)
            {
                app.CreateRibbonTab(AppConstants.TabName);
            }
            RibbonPanel ribbonPanel = null;
            foreach (RibbonPanel panel in app.GetRibbonPanels(AppConstants.TabName))
            {
                if (panel.Name == AppConstants.PanelName)
                {
                    ribbonPanel = panel;
                    break;
                }
            }
            if (ribbonPanel == null)
                ribbonPanel = app.CreateRibbonPanel(AppConstants.TabName, AppConstants.PanelName);
            string buttonId1 = $"CreatePipe8{new Random().Next(1, 9000).ToString()}";
            PushButtonData pushButtonData7 = new PushButtonData(buttonId1, "Create Piping 0",
               Assembly.GetExecutingAssembly().Location, typeof(CreateNewPipeBinding).FullName);
            pushButtonData7.LongDescription = "Long Description 1";
            pushButtonData7.Image = new BitmapImage(new Uri("/RevitApiOnline;component/Images/icons8crop40.png", UriKind.RelativeOrAbsolute));
            pushButtonData7.LargeImage = new BitmapImage(new Uri("/RevitApiOnline;component/Images/icons8crop40.png", UriKind.RelativeOrAbsolute));
            string buttonId2 = $"CreatePipe9{new Random().Next(1, 9000).ToString()}";
            PushButtonData pushButtonData8 = new PushButtonData(buttonId2, "Create Piping 00",
               Assembly.GetExecutingAssembly().Location, typeof(CreaterNewBinding).FullName);
            pushButtonData8.LongDescription = "Long Description 2";
            pushButtonData8.Image = new BitmapImage(new Uri("/RevitApiOnline;component/Images/icons8crop40.png", UriKind.RelativeOrAbsolute));
            pushButtonData8.LargeImage = new BitmapImage(new Uri("/RevitApiOnline;component/Images/icons8crop40.png", UriKind.RelativeOrAbsolute));

            string buttonId3 = $"CreatePipe10{new Random().Next(1, 9000).ToString()}";
            PushButtonData pushButtonData9 = new PushButtonData(buttonId3, "Create Piping 000",
               Assembly.GetExecutingAssembly().Location, typeof(CreateNewPipeBinding).FullName);
            pushButtonData9.LongDescription = "Long Description 3";
            pushButtonData9.Image = new BitmapImage(new Uri("/RevitApiOnline;component/Images/icons8crop40.png", UriKind.RelativeOrAbsolute));
            pushButtonData9.LargeImage = new BitmapImage(new Uri("/RevitApiOnline;component/Images/icons8crop40.png", UriKind.RelativeOrAbsolute));

            ribbonPanel.AddStackedItems(pushButtonData7, pushButtonData8, pushButtonData9);
            ribbonPanel.AddSeparator();

        }
    }
}
 
