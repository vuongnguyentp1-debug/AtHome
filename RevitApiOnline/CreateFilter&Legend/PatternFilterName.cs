using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RevitApiOnline.CreateFilter_Legend
{
    
    public class PatternFilterName
    {
        
        public const string UnderLine = "_";
        public static string GetPatternFloor(Document doc, CategoryFilter categoryFilter, TypeFilter typeFilter, Floor floor)
        {
            string namePattern = categoryFilter.ToString();
            switch (typeFilter)
            {
                case TypeFilter.Type:
                    namePattern += UnderLine + floor.Name;
                    break;
                    case TypeFilter.Elevation:
                    {
                        Level level=doc.GetElement(floor.Id) as Level;
                        double offsetLevel=floor.get_Parameter(BuiltInParameter.FLOOR_HEIGHTABOVELEVEL_PARAM).AsDouble();
                        offsetLevel = Math.Round(offsetLevel * 304.8, 1);
                        string nameLevel =level.Name;
                        nameLevel += (UnderLine + nameLevel + UnderLine + offsetLevel);
                        break;
                    }
                    case TypeFilter.TypeElevation:
                    {
                        namePattern += UnderLine + floor.FloorType.Name;
                        Level level=doc.GetElement(floor.Id) as Level;
                        double offsetLevel=floor.get_Parameter(BuiltInParameter.FLOOR_HEIGHTABOVELEVEL_PARAM).AsDouble();
                        offsetLevel = Math.Round(offsetLevel * 304.8, 1);
                        string nameLevel =level.Name;
                        nameLevel += (UnderLine + nameLevel + UnderLine + offsetLevel);
                        break;
                    }

            }
            return namePattern;
        }

    }
}
