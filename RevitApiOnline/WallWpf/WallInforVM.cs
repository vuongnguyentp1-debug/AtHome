using Autodesk.Revit.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace RevitApiOnline.WallWpf
{
    public class WallInforVM
    {
        public WallInforVM()
        {

        }
        public WallInforVM(string wallTypeName, ElementId wallTypeId, double wallHeight, ElementId wallId)
        {
            (WallTypeName, wallTypeId, wallHeight, wallId) = (wallTypeName, wallTypeId, wallHeight, wallId);
        }
        public string WallTypeName { set; get; }
        public ElementId WallTypeId { set; get; }
        public string WallHeight { set; get; }
        public ElementId WallId { set; get; }
        public List<ParameterVm> ListPara { set; get; }
        public ParameterVm SelectedParameter { set; get; }
    }
    public class ParameterVm
    {
        public ParameterVm()
        {
        }
        public ParameterVm(ElementId parameterId, string parameterName)
        {
            (ParameterId, ParameterName)=(parameterId,parameterName);
        }
        public ElementId ParameterId { set; get; }
        public string ParameterName { set; get; }
    }
}

