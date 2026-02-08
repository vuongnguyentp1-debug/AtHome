using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;


namespace RevitApiOnline.ReadFileData
{
    //public class ReadExcelBinding : IExternalCommand
    //{
        //public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        //{
        //    OpenFileDialog dialog = new OpenFileDialog();
        //    dialog.Filter = "Excel files (*.txt)|*.txt|All files (*.*)|*.*";
        //    dialog.RestoreDirectory = true;
        //    var dialogResult = dialog.ShowDialog();
        //    if (dialogResult == DialogResult.OK)
        //    {
        //        string filePath = dialog.FileName;
        //        Excel.Application application = new Excel.Application();
        //        Excel.Workbook excelWordBook = application.Workbooks.Open(filePath);
        //        Excel._Worksheet excelWordsheet = excelWordBook.Worksheets["Family Type"];
        //        var usedRange = excelWordsheet.UsedRange;
        //        int totalRow = usedRange.Row;
        //        int totalCol = usedRange.Count;
        //        List<ExcelData> listDataExcel = new List<ExcelData>();
        //        for (int row = 2; row < totalRow; row++)
        //        {
        //            ExcelData dataExcel = new ExcelData();
        //            for (int col = 1; col <= totalCol; col++)
        //            {


        //            }
        //        }





        //    }
        //}
        //public static void DropdownExcel(ref Excel.Range cell, string currentValue)
        //{

        //}



        //    return Result.Succeeded;

        }
    public class ExcelData
    {
        public string Type { get; set; }
        public string Family { get; set; }
        public double Width { get; set; }
    }

