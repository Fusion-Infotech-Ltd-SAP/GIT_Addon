using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SAPbouiCOM.Framework;


namespace FIL_Addon.Resources
{
    public class SAPLandedCost
    {
        public SAPLandedCost()
        {
            Application.SBO_Application.ItemEvent += new SAPbouiCOM._IApplicationEvents_ItemEventEventHandler(SBO_Application_ItemEvent);
        }

        private void SBO_Application_ItemEvent(string FormUID, ref SAPbouiCOM.ItemEvent pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;

            if (pVal.FormTypeEx == "992" && pVal.EventType != SAPbouiCOM.BoEventTypes.et_FORM_UNLOAD)
            {
                SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.GetFormByTypeAndCount(pVal.FormType, pVal.FormTypeCount);
                try
                {
                    oForm.Freeze(true);

                    if (pVal.EventType == SAPbouiCOM.BoEventTypes.et_FORM_LOAD && pVal.BeforeAction == true)
                    {

                    }
                }
                catch (Exception ex)
                {
                    Application.SBO_Application.SetStatusBarMessage("Error - " + ex.ToString(), SAPbouiCOM.BoMessageTime.bmt_Medium, true);
                }
                finally
                {
                    oForm.Freeze(false);
                }
            }
        }
    }
}
