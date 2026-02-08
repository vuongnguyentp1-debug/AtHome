using Autodesk.Revit.DB;
using RevitApiOnline.CreateWallTypeTest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RevitApiOnline.DataGridLearn
{
    public  class DataGrid
    { }
        public static class DataGridAppShow
        {
            public static DataGridWPF formChangetype;
            public static List<Family> ListFamilyBeam = new List<Family>();
            public static void ShowForm()
            {
                formChangetype = new DataGridWPF();
                formChangetype.Show();
            }
        



}
}
