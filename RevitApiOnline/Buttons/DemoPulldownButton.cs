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
    public class DemoPulldownButton
    {
        public void DemoPulldown(UIControlledApplication app)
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
            string buttonId1 = $"CreatePipe4{new Random().Next(1, 9000).ToString()}";
            PushButtonData pushButtonData4 = new PushButtonData(buttonId1, "Create Piping 01",
               Assembly.GetExecutingAssembly().Location, typeof(CreateNewPipeBinding).FullName);
            pushButtonData4.LongDescription = "Long Description 1";
            pushButtonData4.Image = new BitmapImage(new Uri("/RevitApiOnline;component/Images/icons8crop24.png", UriKind.RelativeOrAbsolute));
            pushButtonData4.LargeImage = new BitmapImage(new Uri("/RevitApiOnline;component/Images/icons8crop24.png", UriKind.RelativeOrAbsolute));
            string buttonId2 = $"CreatePipe5{new Random().Next(1, 9000).ToString()}";
            PushButtonData pushButtonData5 = new PushButtonData(buttonId2, "Create Piping 02",
               Assembly.GetExecutingAssembly().Location, typeof(CreaterNewBinding).FullName);
            pushButtonData5.LongDescription = "Long Description 2";
            pushButtonData5.Image = new BitmapImage(new Uri("/RevitApiOnline;component/Images/icons8crop24.png", UriKind.RelativeOrAbsolute));
            pushButtonData5.LargeImage = new BitmapImage(new Uri("/RevitApiOnline;component/Images/icons8crop24.png", UriKind.RelativeOrAbsolute));

            string buttonId3 = $"CreatePipe6{new Random().Next(1, 9000).ToString()}";
            PushButtonData pushButtonData6 = new PushButtonData(buttonId3, "Create Piping 03",
               Assembly.GetExecutingAssembly().Location, typeof(CreateNewPipeBinding).FullName);
            pushButtonData6.LongDescription = "Long Description 3";
            pushButtonData6.Image = new BitmapImage(new Uri("/RevitApiOnline;component/Images/icons8crop24.png", UriKind.RelativeOrAbsolute));
            pushButtonData6.LargeImage = new BitmapImage(new Uri("/RevitApiOnline;component/Images/icons8crop24.png", UriKind.RelativeOrAbsolute));

            PulldownButtonData pulldownButtonData = new PulldownButtonData("PulldownButton111", "Pulldown \n Demo");
            pulldownButtonData.Image = new BitmapImage(new Uri("/RevitApiOnline;component/Images/icons8crop24.png", UriKind.RelativeOrAbsolute));
            pulldownButtonData.LargeImage = new BitmapImage(new Uri("/RevitApiOnline;component/Images/icons8crop24.png", UriKind.RelativeOrAbsolute));

            PulldownButton pulldownButton = ribbonPanel.AddItem(pulldownButtonData) as PulldownButton;
            pulldownButton.AddPushButton(pushButtonData4);
            pulldownButton.AddPushButton(pushButtonData5);
            pulldownButton.AddSeparator();
            pulldownButton.AddPushButton(pushButtonData6);
            

        }

    }
}
 