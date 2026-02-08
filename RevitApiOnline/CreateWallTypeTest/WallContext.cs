using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RevitApiOnline.CreateWallTypeTest
{
    public class WallContext
    {
        public WallVM WallName {  get; set; }   
        public WallTypeVM WallType { get; set; }
        public double Height { get; set; }  

    }
}
