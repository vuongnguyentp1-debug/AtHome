using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using Autodesk.Revit.DB.Mechanical;
using Autodesk.Revit.DB.Plumbing;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using RevitApiOnline.Properties.RevitMepf;
using RevitApiOnline.Properties.Shared.Wpf;

using RevitApiOnline.WallWpf;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

using System.Windows;
using System.Windows.Media;
using System.Windows.Resources;
using System.Xml.Linq;




namespace RevitApiOnline
{
    [Transaction(TransactionMode.Manual)] // CAI NAY DE MOI KHI DATABASE TRONG REVIT NAY MINH SE DONG MO MANUAL
    public class Command : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {

            UIDocument uiDoc = commandData.Application.ActiveUIDocument;
            Document doc = uiDoc.Document;
            View view = doc.ActiveView;
            Level level = view.GenLevel;
            try
            {
                Reference reference = uiDoc.Selection.PickObject(ObjectType.Element, "Pick Wall");
                Element element = doc.GetElement(reference);

                ElementId id = element.GetTypeId();
                Element ele = doc.GetElement(id);

                Parameter parameter = ele.get_Parameter(BuiltInParameter.ALL_MODEL_TYPE_COMMENTS);
                string para = parameter.AsString();
                TaskDialog.Show("Comment", para);
                using (Transaction t = new Transaction(doc, "Set Parameter"))
                {
                    t.Start();
                    parameter.Set("Vuong");
                    t.Commit();
                }



            }
            catch (Exception ex)
            {
                TaskDialog.Show("loi", ex.ToString());
            }
            MessageBox.Show("chàoVuong", "notifficarion", MessageBoxButton.YesNoCancel,);


            
           new FilteredElementCollector(doc,view.Id).OfCategory(BuiltInCategory.OST_AbutmentPileTags).OfClass(typeof(Pipe)) 
            //IEnumerable<Reference> listWalls = uiDoc.Selection.PickObjects(ObjectType.Element, new WallSelectionFilter(), "Pick Object");
            //List<Wall> listWall = new List<Wall>();

            //foreach (Reference wall in listWalls)
            //{
            //    Wall element = doc.GetElement(wall) as Wall;
            //    if (element != null)
            //    {
            //        listWall.Add(element);
            //    }
            //}
            //using (Transaction t = new Transaction(doc, "Pick Wall"))
            //{
            //    t.Start();
            //    foreach (Wall wall in listWall)
            //    {

            //        Parameter parameter = wall.get_Parameter(BuiltInParameter.WALL_BASE_OFFSET);
            //        if (!parameter.IsReadOnly)
            //        {
            //            double offstet = 200;
            //            double offsetmili = UnitUtils.ConvertFromInternalUnits(offstet, UnitTypeId.Millimeters);
            //            parameter.Set(offsetmili);
            //        }
            //    }
            //    t.Commit();
            //}


            //View activeView = doc.ActiveView;
            //ReferenceArray referenceArray = new ReferenceArray();
            //foreach (Wall wall in listWall)
            //{
            //    Reference refExternal = HostObjectUtils.GetSideFaces(wall,ShellLayerType.Exterior).First(); 
            //    Reference refInter= HostObjectUtils.GetSideFaces(wall, ShellLayerType.Interior).First()   ;
            //    referenceArray.Append(refExternal);
            //    referenceArray.Append(refInter);      
            //}
            //Reference reference= referenceArray.get_Item(0);
            //Element element=doc.GetElement(reference);
            //Face face=element.GetGeometryObjectFromReference(reference) as Face;
            //PlanarFace planerFace=face as PlanarFace;
            //XYZ plance= planerFace.Origin;
            //XYZ planNomail= planerFace.FaceNormal.Normalize();

            //uiDoc.Selection.PickPoint("pick point");
            //XYZ pickpoint = uiDoc.Selection.PickPoint("Pick Point");
            //Line lineputDim=Line.CreateUnbound(pickpoint, planNomail);
            //new FilteredElementCollector(doc).OfClass









            //List<WallInfo> wallInfos = new List<WallInfo>();
            //foreach (Wall wallInfo in listWall)
            //{
            //    WallInfo wallInfo1 = new WallInfo();
            //    wallInfo1.NameWall = wallInfo.Name;
            //    wallInfo1.Id = wallInfo.Id;
            //    wallInfo1.LevelId = wallInfo.LevelId;
            //    wallInfo1.LevelName = doc.GetElement(wallInfo.LevelId).Name;
            //    wallInfos.Add(wallInfo1);

            //}

            //var oderWall = wallInfos.OrderBy(x => x.NameWall).ToList();
            //WallVM dataContext = new WallVM();
            //WallInforWpf form = new WallInforWpf();
            //form.DataContext = oderWall;






            // List<Element> wallType=new FilteredElementCollector(doc).OfCategory(BuiltInCategory.OST_Walls).WhereElementIsElementType().ToElements().ToList();
            // string name = "S6 EW1 #";
            //List<Element>elementWall =wallType.Where(x => x.Name == name).ToList();

            // foreach(Element reff in wallType)
            // {
            //     if (reff.Name == name)
            //     {
            //         elementWall.Add(reff);
            //         MessageBox.Show(wallType.Count().ToString());

            // }

            // //Create Filter Parameter 
            //List<ElementId> listId= new List<ElementId>();
            // listId.Add(new ElementId(BuiltInCategory.OST_Walls));

            // FilteredElementCollector listStruct = new FilteredElementCollector(doc, view.Id).OfCategory(BuiltInCategory.OST_StructuralColumns)
            //     .WhereElementIsNotElementType();
            // double offSet = 1500;
            // double offSetMili = UnitUtils.ConvertToInternalUnits(offSet, UnitTypeId.Millimeters);

            // ElementId elementId = new ElementId((long)BuiltInParameter.SCHEDULE_BASE_LEVEL_OFFSET_PARAM);
            // FilterRule parameterFilterRuleFactory = ParameterFilterRuleFactory.CreateEqualsRule(elementId, offSetMili, 0.0001);
            // ElementParameterFilter volumeFilter = new ElementParameterFilter(parameterFilterRuleFactory);

            // ElementId typeFam = new ElementId((long)BuiltInParameter.ALL_MODEL_TYPE_NAME);
            // FilterRule filterRule = ParameterFilterRuleFactory.CreateContainsRule(typeFam, "305x305");
            // ElementParameterFilter elementPara = new ElementParameterFilter(filterRule);

            // double volume = 0.1;
            // double convertVolume = UnitUtils.ConvertToInternalUnits(volume, UnitTypeId.CubicMeters);
            // ElementId paraElementId = new ElementId((long)BuiltInParameter.HOST_VOLUME_COMPUTED);
            // FilterRule paraVolume = ParameterFilterRuleFactory.CreateGreaterRule(paraElementId, convertVolume, 0.0001);
            // ElementParameterFilter eleVolume = new ElementParameterFilter(paraVolume);


            // LogicalAndFilter andFilter = new LogicalAndFilter(new List<ElementFilter> { volumeFilter, elementPara });
            // LogicalOrFilter orFilter = new LogicalOrFilter(new List<ElementFilter> { andFilter, eleVolume });

            // Category getColum = doc.Settings.Categories.get_Item(BuiltInCategory.OST_StructuralColumns);
            // List<ElementId> listE = new List<ElementId> { getColum.Id };
            // using (Transaction t = new Transaction(doc, "Create Wall"))
            // {
            //     t.Start();

            //     ParameterFilterElement filter = ParameterFilterElement.Create(doc, "Filter Colum", listE);
            //     filter.SetElementFilter(orFilter);
            //     view.SetFilterVisibility(filter.Id, false);

            //     t.Commit();
            // }
            // FillPatternElement setParrten = new FilteredElementCollector(doc).OfClass(typeof(FillPatternElement)).
            //     Cast<FillPatternElement>().FirstOrDefault(x => x.GetFillPattern().Target == FillPatternTarget.Drafting && x.GetFillPattern().IsSolidFill);
            // OverrideGraphicSettings over = new OverrideGraphicSettings();
            // over.SetSurfaceBackgroundPatternColor(new Autodesk.Revit.DB.Color(0, 255, 0));
            // over.SetSurfaceBackgroundPatternColor(new Autodesk.Revit.DB.Color(0, 255, 0));
            // over.SetSurfaceBackgroundPatternId(setParrten.Id);
            // over.SetSurfaceForegroundPatternId(setParrten.Id);
            // using (Transaction t = new Transaction(doc, "SetFilte2r"))
            // {
            //     t.Start();
            //     view.SetFilterOverrides(setParrten.Id, over);
            //     t.Commit();
            // }

            //ParameterFilterElement.Create

            //Filter Wall
            //using (Transaction tx = new Transaction(doc, "Create Wall 200 Filter"))
            //    {
            //        tx.Start();

            //        // B1: Lấy Category Walls
            //        ICollection<ElementId> categories = new List<ElementId>()
            //{
            //    new ElementId(BuiltInCategory.OST_Walls)
            //};

            //        // B2: Lấy tham số Type Name
            //        ElementId typeNameParamId = new ElementId(BuiltInParameter.ALL_MODEL_TYPE_NAME);

            //        // B3: Tạo FilterRule: Type Name == "Wall 200"
            //        FilterRule rule = ParameterFilterRuleFactory.CreateEqualsRule(typeNameParamId, "Wall 200", true);

            //        // B4: Gói rule vào ElementParameterFilter
            //        ElementParameterFilter elemFilter = new ElementParameterFilter(rule);


            //        // B5: Tạo ParameterFilterElement
            //        ParameterFilterElement filterElem = ParameterFilterElement.Create(
            //            doc,
            //            "Wall 200 Filter",
            //            categories,
            //            elemFilter

            //        );
            //    filterElem.SetElementFilter(elemFilter);

            //        tx.Commit();
            //    }








            //List<Element> listBeam = listStruct.Where(x=>
            //{
            //    Parameter parameter = x.get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_OFFSET_PARAM);
            //    double para = parameter.AsDouble();
            //    return Math.Abs(para - offSetMili) < 0.0001;

            //}).ToList();
            //List<ElementId>elementIds= listBeam.Select(x => x.Id).ToList();
            //uiDoc.Selection.SetElementIds(elementIds);

            // Reference reference= uiDoc.Selection.PickObject(ObjectType.Face);
            // Element element=doc.GetElement(reference);
            //Face face=element.GetGeometryObjectFromReference(reference) as Face;
            // MessageBox.Show(face.ToString());
            //List<Element>listWall= new FilteredElementCollector(doc).OfCategory(BuiltInCategory.OST_Walls).WhereElementIsElementType().ToElements().ToList();
            // string typeName = "Exterior - Block on Mtl. Stud";
            // List<Element>typeWall=listWall.Where(x => x.Name == typeName).ToList();
            // foreach(Element item in listWall)
            // {
            //     if (item.Name == typeName)
            //     {
            //         typeWall.Add(item); 
            //         MessageBox.Show(typeWall.Count.ToString());
            //     }
            // }

            //IList<Reference> listRef = uiDoc.Selection.PickObjects(ObjectType.Element, new WallSelectionFilter(), "Selction Wall");
            //List<Wall> listWall = new List<Wall>();
            //foreach (Reference refItem in listRef)
            //{
            //    Wall wall = doc.GetElement(refItem) as Wall;
            //    if (refItem != null)
            //    {
            //        listWall.Add(wall);
            //    }
            //}
            //using (Transaction t = new Transaction(doc, "Wall Modify"))
            //{
            //    t.Start();
            //    foreach (Wall listWall2 in listWall)
            //    {
            //        Parameter parameter = listWall2.get_Parameter(BuiltInParameter.WALL_BASE_OFFSET);
            //        double itemValue = parameter.AsDouble();
            //        double itemValueMili = 1000;

            //        double unitConvert = UnitUtils.ConvertToInternalUnits(itemValueMili, UnitTypeId.Millimeters);
            //        parameter?.Set(unitConvert);

            //    }
            //    t.Commit();
            //}
            //ICollection<ElementId> listId = uiDoc.Selection.GetElementIds();
            //List<Curve> listCurve = new List<Curve>();
            //foreach (ElementId elementId in listId)
            //{
            //    Element element = doc.GetElement(elementId);
            //    bool detailLine = element is DetailCurve;
            //    if (detailLine)
            //    {
            //        DetailCurve detail = element as DetailCurve;
            //        Curve curve = detail.GeometryCurve;
            //        listCurve.Add(curve);   
            //    }
            //}
            //XYZ p1 = uiDoc.Selection.PickPoint("Select Ponit 1");
            //XYZ p2 = uiDoc.Selection.PickPoint("Select Ponit 2");
            //using (Transaction t = new Transaction(doc, "Create Wall"))
            //{
            //    t.Start();
            //    PipeType pipeType = new FilteredElementCollector(doc)
            //    .OfClass(typeof(PipeType))
            //    .Cast<PipeType>()
            //    .FirstOrDefault();

            //    PipingSystemType sysType = new FilteredElementCollector(doc)
            //        .OfClass(typeof(PipingSystemType))
            //        .Cast<PipingSystemType>()
            //        .FirstOrDefault();
            //    Pipe.Create(doc, sysType.Id, pipeType.Id, level.Id, p1, p2);


            //    t.Commit();
            //}




























            //Parameter parameter = view.get_Parameter(BuiltInParameter.PLAN_VIEW_LEVEL);
            //String levelName = parameter.AsString();
            //ICollection<ElementId> listId = uiDoc.Selection.GetElementIds();

            //List<Curve> curves = new List<Curve>();
            //foreach (ElementId elementId in listId)
            //{
            //    Element detailCurve = doc.GetElement(elementId);
            //    bool isDetail = detailCurve is DetailCurve;
            //    if (isDetail)
            //    {
            //        DetailCurve isDetail2 = detailCurve as DetailCurve;
            //        Curve curve = isDetail2.GeometryCurve;
            //        curves.Add(curve);
            //    }
            //}
            //using (Transaction t = new Transaction(doc, "Crate Wall"))
            //{
            //    t.Start();
            //    foreach (Curve curve2 in curves)
            //    {
            //        Wall.Create(doc, curve2, level.Id, false);
            //    }
            //    Pipe.Create

            //    t.Commit();

            //}


            //if (family != null)
            //{
            //    using (Transaction t = new Transaction(doc, "Pick Family"))
            //    {
            //        t.Start("Create new Type");
            //        ElementType s1 = family.Duplicate("VuongNguyen12");
            //        s1.LookupParameter("Voltage Comments")?.Set("Vuong");
            //        s1.LookupParameter("Wattage Comments")?.Set("Vuong");



            //        t.Commit();

            //    }
            //}

            //foreach(Reference listW in listWall)
            //{

            //}
            //Element element = doc.GetElement(listWall);
            //GeometryObject geoObject = element.GetGeometryObjectFromReference(refPick);
            //Face face = geoObject as Face;






            //Parameter parameter = view.get_Parameter(BuiltInParameter.PLAN_VIEW_LEVEL);
            //string levelName = parameter.ToString();


            //List<Curve> listCurve = new List<Curve>();
            //string pipetype1 = "Default";
            //PipeType pipeType = new FilteredElementCollector(doc).OfClass(typeof(PipeType)).Cast<PipeType>().FirstOrDefault(x => x.Name == pipetype1);


            //foreach (ElementId id in ids)
            //{
            //    Element detailCurve = doc.GetElement(id);
            //    bool isDetail = detailCurve is DetailCurve;
            //    if (isDetail)
            //    {
            //        DetailCurve isDetailCurve = detailCurve as DetailCurve;
            //        Curve curve = isDetailCurve.GeometryCurve;
            //        listCurve.Add(curve);

            //    }
            //}
            //string systemName = "Hydronic Supply";
            //MEPSystem mepSystem = new FilteredElementCollector(doc).OfClass(typeof(MEPSystem)).Cast<MEPSystem>().FirstOrDefault(x => x.Name == systemName);

            //using (Transaction t = new Transaction(doc, "Create Pipe from Detail line")
            //{
            //    t.Start();
            //    forech(Curve curve in listCurve)
            // ICollection<ElementId>ids2=uiDoc.Selection.GetElementIds(); 
            //List<Curve> curves = new List<Curve>(); 
            //foreach (ElementId id in ids)
            //{ 
            //    Element element=doc.GetElement(id);
            //    bool detail= element is DetailCurve;
            //    if (detail)
            //    {
            //        DetailCurve detailCurve=element as DetailCurve;
            //        Curve isCUrve=detailCurve.GeometryCurve ;
            //        curves.Add(isCUrve);
            //        Parameter createPara = element.LookupParameter("Sytem");
            //        FamilyInstance familyInstance = null;
            //        ElementId elementid=familyInstance.GetTypeId(); 
            //        FamilySymbol familySymbol=doc.GetElement(elementid) as FamilySymbol;
            //        Parameter parameter = familySymbol.get_Parameter(BuiltInParameter.BUILDINGPAD_HEIGHTABOVELEVEL_PARAM);
            //        string asPara=parameter.AsString(); 

            //        FamilySymbol type = doc.GetElement(element.GetTypeId()) as FamilySymbol;
            //        Parameter typeParam = type.LookupParameter("Tên Parameter");



            //}











            //UIDocument uiDoc = commandData.Application.ActiveUIDocument;
            //Document doc = uiDoc.Document;
            //View activeview = doc.ActiveView;
            //Level level = activeview.GenLevel;

            return Result.Succeeded;
        }
    }
}





////Window1 form = new Window1();
//Reference pickElement = uiDoc.Selection.PickObject(ObjectType.Element, "Pick a Wall");
//Wall wall = doc.GetElement(pickElement) as Wall;
//WallType wallType = wall.WallType;
//Parameter heighPara = wall.get_Parameter(BuiltInParameter.WALL_USER_HEIGHT_PARAM);
//double wallHeight = Math.Round(UnitUtils.ConvertFromInternalUnits(heighPara.AsDouble(), UnitTypeId.Millimeters));
//RevitApiOnline.WallWpf.WallInforVM wallInforVM = new RevitApiOnline.WallWpf.WallInforVM(wallType.Name, wallType.Id, wallHeight, wall.Id);
//ParameterSet listParaSetVm = wall.Parameters;
//List<ParameterVm> listParameterVm = new List<ParameterVm>();
//foreach (Parameter param in wall.Parameters)
//{
//    ParameterVm parameterVm = new ParameterVm(param.Id, param.Definition.Name);
//    listParameterVm.Add(parameterVm);
//}

//wallInforVM.ListPara = listParameterVm;

//WallInforWpf form = new WallInforWpf();



//IEnumerable<Element> walls = new FilteredElementCollector(doc).OfCategory(BuiltInCategory.OST_Walls).
//    WhereElementIsNotElementType();
//IEnumerable<Element> wallType2 = new FilteredElementCollector(doc).OfCategory(BuiltInCategory.OST_Walls).WhereElementIsElementType();
//IEnumerable<Element> wall = new FilteredElementCollector(doc).OfClass(typeof(Wall)).WhereElementIsNotElementType();
//IEnumerable<Element> typeWall = new FilteredElementCollector(doc).OfClass(typeof(WallType)).WhereElementIsElementType();
//String typeWall300 = " Generic - 300mm";
//List<Element>typeWall3003= wall.Where(x=>x.Name==typeWall300).ToList();






//form.DataContext = wallInforVM;
//bool? formResult = form.ShowDialog();














//var pickElement = uiDoc.Selection.PickObject(ObjectType.Element, "Pick a Wall");
//Wall wall=doc.GetElement(pickElement) as Wall;
//WallType wallType = wall.WallType;
//Parameter heightPara = wall.get_Parameter(BuiltInParameter.WALL_USER_HEIGHT_PARAM);
//double wallHeight = heightPara.AsDouble();

//WallInforVM wallInforVM = new WallInforVM();


//form.Show();//Show co the tuong tac duoc Revit
//form.ShowDialog();// Show khong tuong tac duoc
//string valueTextBox = form.textBoxDemo.Text;





//Filter
//double offSetBeam = -1500;
//double offsetInch = UnitUtils.ConvertToInternalUnits(offSetBeam, UnitTypeId.Millimeters);
//FilteredElementCollector beamCollecttion = new FilteredElementCollector(doc, doc.ActiveView.Id).
//    OfCategory(BuiltInCategory.OST_StructuralColumns).
//    WhereElementIsNotElementType();
//List<Element> listBeam1500 = beamCollecttion.Where(x =>
//{
//    Parameter parameter = x.get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_OFFSET_PARAM);

//    double offSetBeam = parameter.AsDouble();
//    Parameter paraStyle = x.get_Parameter(BuiltInParameter.SLANTED_COLUMN_TYPE_PARAM);
//    int style = paraStyle.AsInteger();
//    return Math.Abs(offSetBeam - offsetInch) < 0.00001 && style == 0;
//}).ToList();
////Filter base offset


//ElementId paraOffSet = new ElementId((long)BuiltInParameter.SCHEDULE_BASE_LEVEL_OFFSET_PARAM);
//FilterRule doubeFilter = ParameterFilterRuleFactory.CreateEqualsRule(paraOffSet, offsetInch, 0.0001);//(Filter theo cai nafo, gias tri bnhiu, do sai so)
//ElementParameterFilter baseOffsetFilter = new ElementParameterFilter(doubeFilter);
//double valueVolum = 0.1;
//double valueVolumeInch = UnitUtils.ConvertToInternalUnits(valueVolum, UnitTypeId.CubicMeters);
//ElementId paraVolumeId = new ElementId((long)BuiltInParameter.HOST_VOLUME_COMPUTED);
//FilterRule filterRuleVol = ParameterFilterRuleFactory.CreateGreaterRule(paraVolumeId, valueVolumeInch, 0.0001);
//ElementParameterFilter volumeFilter = new ElementParameterFilter(filterRuleVol);


//ElementId parameterStyleId = new ElementId((long)BuiltInParameter.ALL_MODEL_TYPE_NAME);
//FilterRule filterRulteStyle = ParameterFilterRuleFactory.CreateEqualsRule(parameterStyleId, "305x305");
//ElementParameterFilter styleFilter = new ElementParameterFilter(filterRulteStyle);







//ElementId materialParaId = new ElementId((long)BuiltInParameter.STRUCTURAL_MATERIAL_PARAM);
//FilterRule filterRulMat = ParameterFilterRuleFactory.CreateEqualsRule(materialParaId, new ElementId((long)302649));
//ElementParameterFilter filterMaterial = new ElementParameterFilter(filterRulMat);

//List<ElementFilter> listAndFilter = new List<ElementFilter> { baseOffsetFilter, styleFilter };
//LogicalOrFilter logicalOrFilter = new LogicalOrFilter(listAndFilter);
//LogicalAndFilter logicalAndFilter = new LogicalAndFilter(listAndFilter);


//List<ElementFilter> listOrFilter = new List<ElementFilter> { logicalAndFilter, volumeFilter };
//LogicalOrFilter logicalFilter = new LogicalOrFilter(listOrFilter);
//Category columCategory = doc.Settings.Categories.get_Item(BuiltInCategory.OST_StructuralColumns);
//List<ElementId> listCategory = new List<ElementId> { columCategory.Id };
//IEnumerable<Element> lisstBeamOff = beamCollecttion.WherePasses(logicalFilter).ToElements();


//using (Transaction t = new Transaction(doc, "CreateFiller"))
//{
//    t.Start();
//    ParameterFilterElement filter = ParameterFilterElement.Create(doc, "Test12", listCategory);
//    filter.SetElementFilter(logicalOrFilter);
//    doc.ActiveView.SetFilterVisibility(filter.Id, false);
//    t.Commit();

//}
//IEnumerable<Element> listBeamOff = beamCollecttion.WherePasses(logicalOrFilter).ToElements();
//IEnumerable<ElementId> selecetdId = listBeamOff.Select(x => x.Id);




















//View activeView = doc.ActiveView;
//Filter
//ienumerable<element> typewall = new filteredelementcollector(doc).ofcategory(builtincategory.ost_walls).
//    whereelementiselementtype();
//ienumerable<element> wall = new filteredelementcollector(doc).ofcategory(builtincategory.ost_walls).
//    whereelementisnot elementtype();
//ienumerable<element> walls = new filteredelementcollector(doc, doc.activeview.id).ofcategory(builtincategory.ost_walls). 
//    whereelementiselementtype().toelements().tolist();
//ienumerable<element> typewalls = new filteredelementcollector(doc, doc.activeview.id).ofcategory(builtincategory.ost_walls).
//    whereelementisnotelementtype().toelements().tolist();
//ienumerable<element> typewall2=new filteredelementcollector(doc) .ofclass(typeof(walltype));
//ienumerable<element> walls2=new filteredelementcollector(doc) .ofclass(typeof(wall));
//list<element> typewalls22 = new filteredelementcollector(doc).ofcategory(builtincategory.ost_walls).
//   whereelementiselementtype().toelements().tolist();
//list<element> walls = new filteredelementcollector(doc, doc.activeview.id).ofcategory(builtincategory.ost_walls).
//   whereelementisnotelementtype().toelements().tolist();
//string typename = "generic - 300mm";
//long id = 302670;
//ElementId newid = new ElementId(id);
//List<Element> wallType300 = walls.Where(x => x.Name == typeName && x.Id.Value == id).ToList();
//var groupTypeName = walls.GroupBy(x => x.Name);
//List<String> listWallName = walls.Select(x => x.Name).ToList();
//Element findFirst = walls.First(x => x.Name == typeName);// TÌM CÓ THÌ KH SAO NẾU KHÔNG ĐƯỢC THÌ SẼ BÁO LỖI
//List<(string, List<Element>)> tuppleList = new List<(string, List<Element>)>();
//List<Element> list1 = new List<Element>();
//list1.Add(walls[0]);
//list1.Add(walls[1]);
//tuppleList.Add((("1111", list1));
//tuppleList.Add((("1111", list1));
//foreach (var item in list1)
//{
//    string itemWall = item
//List<Element> elements1 = item.
//List<(string TypeName,List<Element> ListTypes)>tuppeListt2=new List<(string TypeName, List<Element> ListTypes)>();
//foreach(var item in tuppeListt2)
//{
//    string itemWall1=item.TypeName;
//    List<Element> element2=item.ListTypes;

//}


//}
//Filter






//List<Element> wallsTpe300 = new List<Element>();
//foreach (var item in wallsTpe300)
//{
//    if (item.Name == typeWall)
//    { 
//     wallsTpe300.Append(item);
//    }
//}
////List<Element> typeWall2=from el in Walls






//IEnumerable<Element> typeWalls = new FilteredElementCollector(doc).OfClass(typeof(WallType));












//IEnumerable < ElementId > selectionId = uiDoc.Selection.GetElementIds();
//IList<Reference> pickWall=uiDoc.Selection.PickObjects(ObjectType.Element, new WallSelectionFilter(), "Pick Objects");
//List<Wall> listWall = new List<Wall>();
//foreach(Reference refItem in pickWall)
//{
//    Wall wall = doc.GetElement(refItem) as Wall;
//    if (wall != null)
//    {
//        listWall.Add(wall);

//    }
//    using (Transaction t = new Transaction(doc, "Wall Modify"))
//    {
//       t.Start();
//        foreach (Wall item in listWall)
//        {
//            Parameter baseOffset = item.get_Parameter(BuiltInParameter.WALL_BASE_OFFSET);
//            if (baseOffset != null && !baseOffset.IsReadOnly )
//        { 
//            double offsetMili = 100;
//            double convertMili=UnitUtils.ConvertToInternalUnits(offsetMili,UnitTypeId.Millimeters);
//            baseOffset.Set(convertMili);
//        }
//    t.Commit();
//    }


//}


//XYZ pickPoint1 = uiDoc.Selection.PickPoint("Pick a Point");
//XYZ pickPoint2 = uiDoc.Selection.PickPoint("Pick a Point");
//PIck Face
//Reference faceRef = uiDoc.Selection.PickObject(Autodesk.Revit.UI.Selection.ObjectType.Element, "Pick a face");
////Pick Obect
//uiDoc.Selection.PickObject(Autodesk.Revit.UI.Selection.ObjectType.Element, "Select is a Eleemen");
//// Pick Object Filter
//IList<Reference> objectRef = uiDoc.Selection.PickObjects(ObjectType.Element, new WallSelectionFilter(), "Pick element Wall");
//List<Wall> listWall = new List<Wall>();
//foreach (Reference refItem in objectRef)
//{
//    Wall wallItem = doc.GetElement(refItem) as Wall;
//    if (wallItem != null)
//    {
//        listWall.Add(wallItem);
//    }
//}
////pick rectange
//IList<Element>pickRectage= uiDoc.Selection.PickElementsByRectangle(new WallSelectionFilter(), "Pick Rectage Walls");
//PickedBox pickBox=uiDoc.Selection.PickBox(PickBoxStyle.Directional, "Pick Box");
//XYZ min=pickBox.Min;
//XYZ max=pickBox.Max;
//piCk Face
//Reference faceRef = uiDoc.Selection.PickObject(ObjectType.Face, "Pick Face");
//Element element = doc.GetElement(faceRef);
//Face face = element.GetGeometryObjectFromReference(faceRef) as Face;
//create line for dimmensions

//{
//    Reference refExternal = HostObjectUtils.GetSideFaces(wall, ShellLayerType.Exterior).First();
//    Reference refInternal = HostObjectUtils.GetSideFaces(wall, ShellLayerType.Interior).First();
//    referenceArray.Append(refExternal);
//    referenceArray.Append(refInternal);

//}
//Reference refFist = referenceArray.get_Item(0);
//Element element = doc.GetElement(refFist);
//Face face = element.GetGeometryObjectFromReference(refFist) as Face;
//PlanarFace planarFace = face as PlanarFace;
//XYZ originFace = planarFace.Origin;
//XYZ nomalFace = planarFace.FaceNormal.Normalize();
////tạo line đặt dim
//XYZ pickPoint = uiDoc.Selection.PickPoint("Pick a Point to put dim");
//Line linePickDim = Line.CreateUnbound(pickPoint, nomalFace);
///note
//tich co huong ban tay trai
// Cos anpha dương 2 vector hướng về 1 phía
// Cos anpha âm 2 vector tách về 2 phía
//XYZ vectorA=null;
//XYZ vectorB=null;
//double dotProduct=vectorA.Normalize().DotProduct(vectorB.Normalize());
//if(Math.Abs(dotProduct-1)<0.001)

//Lấy điểm đặt cộng 
//Plane plane = null;
//XYZ pointPlane = plane.Origin;
//XYZ nomalPlane = plane.Normal.Normalize();





//using (Transaction t = new Transaction(doc, "Pick Modify"))
//{
//    t.Start();

//    //doc.Create.NewDimension( linePickDim, referenceArray);

//    doc.Create.NewDimension(activeview, linePickDim, referenceArray);

//    t.Commit();

//}







////doc.Create.NewDimension()
//View activeView = doc.ActiveView;
//ReferenceArray referenceArray2 = new ReferenceArray();
//foreach (Wall wall in listWall)
//{
//    Reference refExternal = HostObjectUtils.GetSideFaces(wall, ShellLayerType.Exterior).First();
//    Reference refInternal = HostObjectUtils.GetSideFaces(wall, ShellLayerType.Interior).First();
//    referenceArray2.Append(refExternal);
//    referenceArray2.Append(refInternal);

//}












// PickObjects se trả vè các reference


public class WallSelectionFilter : ISelectionFilter
{
    public bool AllowElement(Element elem)
    {
        if (elem != null && elem is Wall)
        {
            return true;
        }
        return false;
    }
    public bool AllowReference(Reference reference, XYZ position)
    {
        return true;

    }
}




