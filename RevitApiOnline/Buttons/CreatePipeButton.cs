using Autodesk.Revit.UI;
using RevitApiOnline.ChangeFamily;
using RevitApiOnline.DataGridLearn;
using RevitApiOnline.FamilyChange;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media.Imaging;
using UIFramework;
using adwindow = Autodesk.Windows;
namespace RevitApiOnline.Buttons
{
    public class CreatePipeButton
    {
        public void CreatePipe(UIControlledApplication app)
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
            string buttonId1 = $"CreateWall{new Random().Next(1, 9000).ToString()}";
            PushButtonData pushButtonData = new PushButtonData(buttonId1, "CreateWall",
                Assembly.GetExecutingAssembly().Location, typeof(FamilyChangeBinding.FullName);
            pushButtonData.LongDescription = "Long Description";
            pushButtonData.Image = new BitmapImage(new Uri("/RevitApiOnline;component/Images/icons8crop24.png", UriKind.RelativeOrAbsolute));
            pushButtonData.LargeImage = new BitmapImage(new Uri("/RevitApiOnline;component/Images/icons8crop24.png", UriKind.RelativeOrAbsolute));
            PushButton pushButton = ribbonPanel.AddItem(pushButtonData) as PushButton;
            pushButton.Enabled = true;
        }
    }
}

