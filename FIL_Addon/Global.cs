using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FIL_Addon
{
    public class Global
    {
        public static SAPbouiCOM.Application G_UI_Application;
        public static SAPbobsCOM.Company oComp;
        public static GlobalFunction GFunc = new GlobalFunction();
    }

}
