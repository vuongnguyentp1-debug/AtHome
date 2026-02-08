using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RevitApiOnline.Properties.RevitLearn
{
    public class RevitLearnApi
    {
        public void Learn(UIDocument uiDoc, Document doc)
        {
            ICollection<ElementId> ids = uiDoc.Selection.GetElementIds();
            List<Curve> listCurveWall = new List<Curve>();
            foreach (ElementId id in ids)
            {
                Element element = doc.GetElement(id);//lay cac element trong project
                bool isDetail = element is DetailCurve;//check DetailCurve return true va nguoc lai false
                if (isDetail)
                {
                    DetailCurve detailCurve = element as DetailCurve; //ep kieu du lieu ve DetailCurve
                    Curve curve = detailCurve.GeometryCurve;
                    listCurveWall.Add(curve);
                }
            }
            View view = doc.ActiveView;
            Level level = view.GenLevel;
            Parameter levelPara = view.get_Parameter(BuiltInParameter.PLAN_VIEW_LEVEL);
            string levelName = levelPara.AsString();
            using (Transaction t = new Transaction(doc, "CreateWall"))
            {
                t.Start();
                foreach (Curve curve in listCurveWall)
                {
                    Wall wall = Wall.Create(doc, curve, null, false);
                    t.Commit();
                    IEnumerable<ElementId> selectedids = uiDoc.Selection.GetElementIds();//lấy ra các ID đã select trong Project
                    ElementId id = null;//có ID của đối tượng
                    Element element = doc.GetElement(id);// co ID truy cap nguoc lai doi tuong
                    Wall wall1 = element as Wall;
                    //Family place Project là FamilyIntance
                    FamilyInstance familyInstance = null;
                    //Family for type is FamilySymbol
                    FamilySymbol familySymbol = null;
                    ElementType elementType = null;
                    FamilySymbol familySymbol2 = elementType as FamilySymbol;
                    Category category = doc.Settings.Categories.get_Item(BuiltInCategory.OST_Curves);
                    // lấy Parameter mình tạo và Autodesk tự tạo (nó sẽ lưu vào BuiltInParameter)
                    //Enum để lấy Category của từng loại BuiltInCategory, Revit lưu vào trong này,\n 
                    //nó sẽ truyền vào cú pháp nhu sau doc.Setting.Categories.get_Item(BuiltInParameter.OST_StructuralFraming)
                    // Lấy Type từ đối tượng Project trả về type->> ElementId
                    //Parameter mình tạo lấy bằng cách
                    //RevitLookup ->> Parameter->>Work Plane(Para can selection)
                    Family family1 = null; // family minh tao
                    FamilyInstance familyIntance = null;    // family dat trong Project
                    FamilySymbol beamSelected = null;// Lấy type Family
                    ElementId idTypeBeam = beamSelected.GetTypeId();// revit sẽ lưu trữ các id trong revit, mỗi object sẽ có id riêng khi ta pick hay select thì nó sẽ lấy lại các id đó 
                    FamilySymbol omini = doc.GetElement(idTypeBeam) as FamilySymbol;//truy cap nguoc lai la doc.GetElement();
                    Parameter ominiPara = omini.get_Parameter(BuiltInParameter.OMNICLASS_CODE);
                    FamilyInstance typeBeam = null; // Lay từ family Project
                    Parameter workPlanParameter = typeBeam.get_Parameter(BuiltInParameter.SKETCH_PLANE_PARAM);
                    string workPlanName = workPlanParameter.AsString();
                    Parameter family = typeBeam.get_Parameter(BuiltInParameter.ELEM_FAMILY_PARAM);
                    ElementId family2 = family.AsElementId();
                    Parameter create = beamSelected.LookupParameter("s");
                    double valueB = create.AsDouble();
                    // Convert don vi
                    //doi tu don vi code(inch) sang don vi minh mong muon
                    double valueMili = UnitUtils.ConvertFromInternalUnits(valueB, UnitTypeId.Millimeters);
                    double hMili = 8000;//mm
                    //doi tu don vi hien thi sang don vi code
                    double hInch = UnitUtils.ConvertToInternalUnits(hMili, UnitTypeId.Millimeters);
                    // ham GetType() va GetTypeId()





                    //Pick Point
                    ////chon truoc
                    IEnumerable<ElementId> slectedIds = uiDoc.Selection.GetElementIds(); //lấy ra các ID đã select trong Project
                                                                                         ////Pick point
                                                                                         //XYZ point = uiDoc.Selection.PickPoint("Pick a Point");
                                                                                         //FamilyInstance ductType= null;
                                                                                         //Parameter sizeDuct = ductType.get_Parameter(BuiltInParameter.RBS_ADDITIONAL_FLOW);
                                                                                         //double ductSize=sizeDuct.AsDouble();
                                                                                         // có iD lấy ngược lại đối tượng doc.GetElement()
                    FamilyInstance wShape = null;
                    ElementId elementId = wShape.GetTypeId();
                    FamilySymbol paraWShape = doc.GetElement(elementId) as FamilySymbol;  // Doc.GetElemet thường trả về database là Element  
                    Parameter paraWShapeType = paraWShape.get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_NAME_KEY);
                    string wShapeType = paraWShapeType.AsString();
                    IEnumerable<ElementId> selectedId = uiDoc.Selection.GetElementIds();
                    
                    Element element2 = doc.GetElement(id);
                    Wall selected = element2 as Wall;
                    IEnumerable<ElementId> elementIds = uiDoc.Selection.GetElementIds();
                    FamilySymbol familySymbo2l = null;
                    ElementId elementId1 = familySymbo2l.GetTypeId();
                    FamilySymbol familySymbol12 = doc.GetElement(elementId1) as FamilySymbol;// có ID lấy ngược lại đối tượng
                    Parameter paraTypeComment = familySymbol12.get_Parameter(BuiltInParameter.ALL_MODEL_TYPE_COMMENTS);
                    string typeComment = paraTypeComment.AsString();
                    IEnumerable<ElementId> element22 = uiDoc.Selection.GetElementIds();
                    FamilyInstance family22 = null;
                    ElementId elementId2 = family22.GetTypeId();// có đước iD
                    FamilyInstance valuePara = doc.GetElement(elementId2) as FamilyInstance;
                    Parameter baseOffset = valuePara.get_Parameter(BuiltInParameter.WALL_BASE_OFFSET);
                    Double valueOffset = baseOffset.AsDouble();
                    //lấy categoty
                    Category category1 = doc.Settings.Categories.get_Item(BuiltInCategory.OST_Curves);
                    // note: lấy Family Instance thì không cần lấy Element
                    //: FamilySymbol: là lấy FamilySymbol=null->>ElementId->FamilySymbol=doc.GetElement
                    //rồi truyền vào Parameter vào get_Parameter
                    // tương tự với parameter tự tao LookupParameter("para cần tìm")
                    // PickObjects se trả vè các reference
                    // PickObjects se trả vè các reference
                    List<Wall> listWall = new List<Wall>();
                    //List<Wall> listWall = new List<Wall>(); tạo một danh sách rỗng để lưu các đối tượng Wall sau khi chuyển đổi từ Reference.
                    //Nếu không có bước này, bạn không thể truy cập trực tiếp vào thuộc tính của tường.
                    // Lesion Picjk Wall 
                    //            IList<Wall > wallSelection=uiDoc.Selection.PickObjects(ObjectType.Element, new WallSelectionFilter(), "Pick Object Walls");
                    //            foreach (Reference refitem in wallSelection)
                    //            {
                    //                Wall wall = doc.GetElement(refitem) as Wall;
                    //                if (wall != null)
                    //                {
                    //                    listWall.Add(wall);

                    //                }
                    //            }

                    //            using (Transaction t = new Transaction(doc, "WalModify"))
                    //            {
                    //                t.Start();
                    //                Wall Selections

                    //        foreach (Wall item in listWall)
                    //                {
                    //                    Parameter parameter = item.get_Parameter(BuiltInParameter.WALL_BASE_OFFSET);
                    //                    // Don vi code la don vi inch
                    //                    double offset = -100;
                    //                    double covertUnit = UnitUtils.ConvertToInternalUnits(offset, UnitTypeId.Millimeters);
                    //                    parameter.Set(covertUnit);


                    //                }

                    //                t.Commit();
                    //            }
                    //            return Result.Succeeded;
                    //        }
                    //    }
                    //}
                    //public class WallSelectionFilter : ISelectionFilter
                    //{
                    //    public bool AllowElement(Element elem)
                    //    {
                    //        if (elem != null && elem is Wall)
                    //        {
                    //            return true;
                    //        }
                    //        return false;
                    //    }

                    //    public bool AllowReference(Reference reference, XYZ position)
                    //    {
                    //        return true;
                    //    }
                    //}
































                }

            }
        }
    }
}




