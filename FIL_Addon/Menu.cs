using FIL_Addon.Resources;
using SAPbouiCOM.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace FIL_Addon
{
    public class Menu
    {
        public void BasicStart()
        {
            CompanyConnection();
            CreateMainMenu("43520", "FIL_DH_GIT", "Import Tracking", 15, 2, false);//parent 2 step
            CreateMainMenu("FIL_DH_GIT", "FIL_GIT", "Good In Transit", 0, 1, false);
        }

        public void SBO_Application_MenuEvent(ref SAPbouiCOM.MenuEvent pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;
            if (pVal.BeforeAction && pVal.MenuUID == "FIL_GIT")
            {
                string formUID = "FIL_FRM_UDO_GIT";

                if (IsFormOpen(formUID))
                {
                    Global.G_UI_Application.Forms.Item(formUID).Select();
                    Global.G_UI_Application.StatusBar.SetText("Form is already open.",
                        SAPbouiCOM.BoMessageTime.bmt_Short, SAPbouiCOM.BoStatusBarMessageType.smt_Warning);
                    return;
                }
                Form_UDO_GIT activeForm = new Form_UDO_GIT();
                activeForm.Show();

                InitGit(formUID);
            }
            //------------------------------------------------------------------------------------------------------------------------------------------
            //Add Form Mode Menu
            else if (!pVal.BeforeAction && pVal.MenuUID == "1282")
            {
                SAPbouiCOM.Form oForm = (SAPbouiCOM.Form)Application.SBO_Application.Forms.ActiveForm;
                string formtype = oForm.UniqueID.ToString();
                switch (formtype)
                {
                    case "FIL_FRM_UDO_GIT":
                        {
                            oForm.Title = "Goods In Transit";
                            InitGit(oForm.UniqueID);
                            break;
                        }
                }
            }
            //Find Mode
            else if (!pVal.BeforeAction && pVal.MenuUID == "1281")
            {
                SAPbouiCOM.Form oForm = (SAPbouiCOM.Form)Application.SBO_Application.Forms.ActiveForm;
                string formtype = oForm.UniqueID.ToString();
                switch (formtype)
                {
                    case "FIL_FRM_UDO_GIT":
                        {
                            oForm.Title = "Goods In Transit";
                            break;
                        }
                }
            }
            //First
            else if (!pVal.BeforeAction && pVal.MenuUID == "1288")
            {
                SAPbouiCOM.Form oForm = (SAPbouiCOM.Form)Application.SBO_Application.Forms.ActiveForm;
                string formtype = oForm.UniqueID.ToString();
                switch (formtype)
                {
                    case "FIL_FRM_UDO_GIT":
                        {
                            //UniversalGit(oForm);
                            break;
                        }
                }
            }
            //Previous
            else if (!pVal.BeforeAction && pVal.MenuUID == "1289")
            {
                SAPbouiCOM.Form oForm = (SAPbouiCOM.Form)Application.SBO_Application.Forms.ActiveForm;
                string formtype = oForm.UniqueID.ToString();
                switch (formtype)
                {
                    case "FIL_FRM_UDO_GIT":
                        {
                            //UniversalGit(oForm);
                            break;
                        }
                }
            }
            //Next
            else if (!pVal.BeforeAction && pVal.MenuUID == "1290")
            {
                SAPbouiCOM.Form oForm = (SAPbouiCOM.Form)Application.SBO_Application.Forms.ActiveForm;
                string formtype = oForm.UniqueID.ToString();
                switch (formtype)
                {
                    case "FIL_FRM_UDO_GIT":
                        {
                            //UniversalGit(oForm);
                            break;
                        }
                }
            }
            //Last
            else if (!pVal.BeforeAction && pVal.MenuUID == "1291")
            {
                SAPbouiCOM.Form oForm = (SAPbouiCOM.Form)Application.SBO_Application.Forms.ActiveForm;
                string formtype = oForm.UniqueID.ToString();
                switch (formtype)
                {
                    case "FIL_FRM_UDO_GIT":
                        {
                            //UniversalGit(oForm);
                            break;
                        }
                }
            }
            //Restore
            else if (!pVal.BeforeAction && pVal.MenuUID == "1285")
            {
                SAPbouiCOM.Form oForm = (SAPbouiCOM.Form)Application.SBO_Application.Forms.ActiveForm;
                string formtype = oForm.UniqueID.ToString();
                switch (formtype)
                {
                    case "FIL_FRM_UDO_GIT":
                        {
                            oForm.Title = "Goods In Transit";
                            break;
                        }
                }
            }
            //duplicate
            else if (!pVal.BeforeAction && pVal.MenuUID == "1287")
            {
                SAPbouiCOM.Form oForm = (SAPbouiCOM.Form)Application.SBO_Application.Forms.ActiveForm;
                string formtype = oForm.UniqueID.ToString();
                switch (formtype)
                {
                    case "FIL_FRM_UDO_GIT":
                        {
                            break;
                        }
                }
            }
        }

        public bool IsFormOpen(string formUID)
        {
            try
            {
                foreach (SAPbouiCOM.Form form in Application.SBO_Application.Forms)
                {
                    if (form.UniqueID == formUID)
                    {
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Global.G_UI_Application.StatusBar.SetText("Error checking form: " + ex.Message,
                SAPbouiCOM.BoMessageTime.bmt_Short, SAPbouiCOM.BoStatusBarMessageType.smt_Error);
            }
            return false; // Form is not open
        }
        private void CompanyConnection()
        {

            try
            {
                string cookie;
                string connStr;
                Global.oComp = new SAPbobsCOM.Company();
                cookie = Global.oComp.GetContextCookie();

                connStr = Application.SBO_Application.Company.GetConnectionContext(cookie);
                Global.oComp.SetSboLoginContext(connStr);

                Global.G_UI_Application = Application.SBO_Application;
                Global.oComp = (SAPbobsCOM.Company)Application.SBO_Application.Company.GetDICompany();

                Application.SBO_Application.StatusBar.SetText("Good In Transit Addon Connected Successfully", SAPbouiCOM.BoMessageTime.bmt_Short, SAPbouiCOM.BoStatusBarMessageType.smt_Success);
            }
            catch
            {
                Application.SBO_Application.MessageBox(Global.oComp.GetLastErrorDescription().ToString(), 1, "OK", "", "");
            }
        }
        public void CreateMainMenu(string ParentMenuID, string MenuID, string MenuName, int Position, int imenutype, bool flgimg) // POP UP- PARENT
        {
            try
            {
                SAPbouiCOM.Menus oMenus = null;
                SAPbouiCOM.MenuItem oMenuItem = null;

                oMenus = Application.SBO_Application.Menus;
                SAPbouiCOM.MenuCreationParams oCreationPackage = null;
                oCreationPackage = ((SAPbouiCOM.MenuCreationParams)(Application.SBO_Application.CreateObject(SAPbouiCOM.BoCreatableObjectType.cot_MenuCreationParams)));
                oMenuItem = Application.SBO_Application.Menus.Item(ParentMenuID);


                switch (imenutype)
                {
                    case 2:
                        {
                            oCreationPackage.Type = SAPbouiCOM.BoMenuType.mt_POPUP;
                            break;
                        }
                    case 1:
                        {
                            oCreationPackage.Type = SAPbouiCOM.BoMenuType.mt_STRING;
                            break;
                        }
                    case 3:
                        {
                            oCreationPackage.Type = SAPbouiCOM.BoMenuType.mt_SEPERATOR;
                            break;
                        }
                }

                oCreationPackage.UniqueID = MenuID;
                oCreationPackage.String = MenuName;
                oCreationPackage.Enabled = true;
                oCreationPackage.Position = Position;

                string path = System.IO.Path.GetDirectoryName(System.Windows.Forms.Application.ExecutablePath).ToString();

                //if (flgimg == true)
                //{
                //    if (MenuID == "FIL_MN_QC")
                //    {
                //        string Bank = string.Concat(path, @"\OJ91D303.JPG");
                //        oCreationPackage.Image = Bank;
                //    }

                //}
                oMenus = oMenuItem.SubMenus;

                try
                {
                    oMenus.AddEx(oCreationPackage);
                }
                catch (Exception)
                {

                }
            }
            catch
            {

            }
        }

        public void InitGit(string formUID)
        {
            SAPbouiCOM.Form oForm = (SAPbouiCOM.Form)Application.SBO_Application.Forms.Item(formUID);
            try
            {
                oForm.Freeze(true);
                //Series Initialization
                SAPbouiCOM.DBDataSource oDBH = (SAPbouiCOM.DBDataSource)oForm.DataSources.DBDataSources.Item("@FIL_DH_GIT");   //DEFINE  DATASOURCES.
                if (oForm.Mode == SAPbouiCOM.BoFormMode.fm_ADD_MODE)
                {
                    SAPbouiCOM.ComboBox ocmb = (SAPbouiCOM.ComboBox)oForm.Items.Item("CBSERIES").Specific; //assign/define a combo box                                                                              //1 step do generate series:
                    Global.GFunc.LoadComboBoxSeries(ocmb, "FIL_D_GIT");  //Object Type
                    string ocmbvalue = ocmb.Selected.Value;
                    long docNo = oForm.BusinessObject.GetNextSerialNumber(ocmbvalue, "FIL_D_GIT"); // TO GENERATE A VALUE OF DOCNUM BASED ON SERIES
                                                                                                   //SET THE VALUE TO DOCNUM FIELD
                    oDBH.SetValue("DocNum", 0, docNo.ToString()); // only set the value in string.
                }
                // Series Initialization

                SAPbouiCOM.Folder oTab = (SAPbouiCOM.Folder)oForm.Items.Item("PN_01").Specific;
                oTab.Select();
            }
            catch (Exception e)
            {
                Application.SBO_Application.MessageBox("Error Found : " + e.Message);
            }
            finally
            {
                oForm.Freeze(false);
            }
        }

        //public void UniversalGit(SAPbouiCOM.Form oForm)
        //{
            //try
            //{
            //    oForm.Freeze(true);
            //}
            //catch (Exception e)
            //{
            //    Application.SBO_Application.MessageBox("Error Found : " + e.Message);
            //}
            //finally
            //{
            //    oForm.Freeze(false);
            //}
        //}
    }
}
