using SAPbouiCOM.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FIL_Addon
{
    public class GlobalFunction
    {

        public void ShowError(string ErrorMessage)
        {
            Application.SBO_Application.StatusBar.SetText(ErrorMessage, SAPbouiCOM.BoMessageTime.bmt_Short, SAPbouiCOM.BoStatusBarMessageType.smt_Error);
        }
        public void ShowSuccess(string ErrorMessage)
        {
            Application.SBO_Application.StatusBar.SetText(ErrorMessage, SAPbouiCOM.BoMessageTime.bmt_Short, SAPbouiCOM.BoStatusBarMessageType.smt_Success);
        }

        public void ShowWarning(string ErrorMessage)
        {
            Application.SBO_Application.StatusBar.SetText(ErrorMessage, SAPbouiCOM.BoMessageTime.bmt_Short, SAPbouiCOM.BoStatusBarMessageType.smt_Warning);
        }

        public bool LoadComboBoxSeries(SAPbouiCOM.ComboBox oComboBox, string UDOID)  // tow generate a series in document type UDO.- paarmeter will be combobox and the UDO ID.
        {
            bool flag;
            try
            {
                oComboBox.ExpandType = SAPbouiCOM.BoExpandType.et_DescriptionOnly;
                oComboBox.ValidValues.LoadSeries(UDOID, SAPbouiCOM.BoSeriesMode.sf_Add);  // ONLY TO LOAD A COMBOBOX
                oComboBox.Select(0, SAPbouiCOM.BoSearchKey.psk_Index);
                oComboBox.Item.DisplayDesc = true;
                flag = true;
            }
            catch (Exception)
            {
                Application.SBO_Application.SetStatusBarMessage("error");
                flag = false;

            }
            return flag;
        }
    }

}
