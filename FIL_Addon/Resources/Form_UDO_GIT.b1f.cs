using SAPbouiCOM.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FIL_Addon.Resources
{
    [FormAttribute("FIL_Addon.Resources.Form_UDO_GIT", "Resources/Form_UDO_GIT.b1f")]
    class Form_UDO_GIT : UserFormBase
    {

        private SAPbouiCOM.StaticText STFRGTFWDN, STETD, STFRGTFWDR, STCONT20HC, STCONT40HC, STCONTNUM, STPORTOFLD, 
                                      STPORTODDS, STTRNSMODE, STSHIPTYPE, STBOLNO, STCNFAGENT, STCNFAGENN, STDCLRNTCD, STSTAT,
                                      STETA, STSHIPDATE, STBOEDATE, STBRTHDATE, STBOLDT, STDUTYDATE, STRELSDATE, STDELDATE, STBENTRYNO;

        private SAPbouiCOM.EditText ETFRGTFWDN, ETETD, ETFRGTFWDR, ETCONT20HC, ETCONT40HC, ETCONTNUM, ETPORTOFLD, ETCURRENCY,
                                    ETPORTODDS, ETBOLNO, ETCNFAGENT, ETCNFAGENN, ETDCLRNTCD, ETCARDCODE, ETCARDNAME, ETLCNUM,
                                    ETETA, ETSHIPDATE, ETBOEDATE, ETBRTHDATE, ETBOLDT, ETDUTYDATE, ETRELSDATE, ETDELDATE, ETBENTRYNO, ETDOCENTRY;
        private SAPbouiCOM.ComboBox CBSHIPTYPE, CBTRNSMODE, CBSTATUS;
        private SAPbouiCOM.Matrix MTX01, MTX02, MTX03;
        private SAPbouiCOM.Button BTCOPY;
        private SAPbouiCOM.Folder PN_03;

        public Form_UDO_GIT()
        {
        }

        public override void OnInitializeFormEvents()
        {
            this.DataLoadAfter += new DataLoadAfterHandler(this.Form_DataLoadAfter);

        }

        public override void OnInitializeComponent()
        {
            this.MTX01 = ((SAPbouiCOM.Matrix)(this.GetItem("MTX01").Specific));
            this.MTX01.ValidateBefore += new SAPbouiCOM._IMatrixEvents_ValidateBeforeEventHandler(this.MTX01_ValidateBefore);
            this.MTX02 = ((SAPbouiCOM.Matrix)(this.GetItem("MTX02").Specific));
            this.MTX02.ChooseFromListBefore += new SAPbouiCOM._IMatrixEvents_ChooseFromListBeforeEventHandler(this.MTX02_ChooseFromListBefore);
            this.MTX02.ChooseFromListAfter += new SAPbouiCOM._IMatrixEvents_ChooseFromListAfterEventHandler(this.MTX02_ChooseFromListAfter);
            this.MTX03 = ((SAPbouiCOM.Matrix)(this.GetItem("MTX03").Specific));
            this.STFRGTFWDN = ((SAPbouiCOM.StaticText)(this.GetItem("STFRGTFWDN").Specific));
            this.STETD = ((SAPbouiCOM.StaticText)(this.GetItem("STETD").Specific));
            this.STFRGTFWDR = ((SAPbouiCOM.StaticText)(this.GetItem("STFRGTFWDR").Specific));
            this.STCONT20HC = ((SAPbouiCOM.StaticText)(this.GetItem("STCONT20HC").Specific));
            this.STCONT40HC = ((SAPbouiCOM.StaticText)(this.GetItem("STCONT40HC").Specific));
            this.STCONTNUM = ((SAPbouiCOM.StaticText)(this.GetItem("STCONTNUM").Specific));
            this.STPORTOFLD = ((SAPbouiCOM.StaticText)(this.GetItem("STPORTOFLD").Specific));
            this.STPORTODDS = ((SAPbouiCOM.StaticText)(this.GetItem("STPORTODDS").Specific));
            this.STTRNSMODE = ((SAPbouiCOM.StaticText)(this.GetItem("STTRNSMODE").Specific));
            this.STSHIPTYPE = ((SAPbouiCOM.StaticText)(this.GetItem("STSHIPTYPE").Specific));
            this.STBOLNO = ((SAPbouiCOM.StaticText)(this.GetItem("STBOLNO").Specific));
            this.STCNFAGENT = ((SAPbouiCOM.StaticText)(this.GetItem("STCNFAGENT").Specific));
            this.STCNFAGENN = ((SAPbouiCOM.StaticText)(this.GetItem("STCNFAGENN").Specific));
            this.STDCLRNTCD = ((SAPbouiCOM.StaticText)(this.GetItem("STDCLRNTCD").Specific));
            this.STETA = ((SAPbouiCOM.StaticText)(this.GetItem("STETA").Specific));
            this.STSHIPDATE = ((SAPbouiCOM.StaticText)(this.GetItem("STSHIPDATE").Specific));
            this.STBRTHDATE = ((SAPbouiCOM.StaticText)(this.GetItem("STBRTHDATE").Specific));
            this.STBOEDATE = ((SAPbouiCOM.StaticText)(this.GetItem("STBOEDATE").Specific));
            this.STBOLDT = ((SAPbouiCOM.StaticText)(this.GetItem("STBOLDT").Specific));
            this.STDUTYDATE = ((SAPbouiCOM.StaticText)(this.GetItem("STDUTYDATE").Specific));
            this.STRELSDATE = ((SAPbouiCOM.StaticText)(this.GetItem("STRELSDATE").Specific));
            this.STDELDATE = ((SAPbouiCOM.StaticText)(this.GetItem("STDELDATE").Specific));
            this.ETFRGTFWDR = ((SAPbouiCOM.EditText)(this.GetItem("ETFRGTFWDR").Specific));
            this.ETFRGTFWDN = ((SAPbouiCOM.EditText)(this.GetItem("ETFRGTFWDN").Specific));
            this.ETCONT20HC = ((SAPbouiCOM.EditText)(this.GetItem("ETCONT20HC").Specific));
            this.ETCONT40HC = ((SAPbouiCOM.EditText)(this.GetItem("ETCONT40HC").Specific));
            this.ETCONTNUM = ((SAPbouiCOM.EditText)(this.GetItem("ETCONTNUM").Specific));
            this.ETCARDCODE = ((SAPbouiCOM.EditText)(this.GetItem("ETCARDCODE").Specific));
            this.ETCARDCODE.ChooseFromListBefore += new SAPbouiCOM._IEditTextEvents_ChooseFromListBeforeEventHandler(this.ETCARDCODE_ChooseFromListBefore);
            this.ETCARDNAME = ((SAPbouiCOM.EditText)(this.GetItem("ETCARDNAME").Specific));
            this.ETLCNUM = ((SAPbouiCOM.EditText)(this.GetItem("ETLCNUM").Specific));
            this.ETLCNUM.ChooseFromListAfter += new SAPbouiCOM._IEditTextEvents_ChooseFromListAfterEventHandler(this.ETLCNUM_ChooseFromListAfter);
            this.ETCURRENCY = ((SAPbouiCOM.EditText)(this.GetItem("ETCURRENCY").Specific));
            this.ETCURRENCY.ChooseFromListAfter += new SAPbouiCOM._IEditTextEvents_ChooseFromListAfterEventHandler(this.ETCURRENCY_ChooseFromListAfter);
            this.ETCARDCODE.ChooseFromListAfter += new SAPbouiCOM._IEditTextEvents_ChooseFromListAfterEventHandler(this.ETCARDCODE_ChooseFromListAfter);
            this.ETPORTOFLD = ((SAPbouiCOM.EditText)(this.GetItem("ETPORTOFLD").Specific));
            this.ETPORTODDS = ((SAPbouiCOM.EditText)(this.GetItem("ETPORTODDS").Specific));
            this.CBTRNSMODE = ((SAPbouiCOM.ComboBox)(this.GetItem("CBTRNSMODE").Specific));
            this.ETBOLNO = ((SAPbouiCOM.EditText)(this.GetItem("ETBOLNO").Specific));
            this.CBSTATUS = ((SAPbouiCOM.ComboBox)(this.GetItem("CBSTATUS").Specific));
            this.STSTAT = ((SAPbouiCOM.StaticText)(this.GetItem("STSTAT").Specific));
            this.ETCNFAGENT = ((SAPbouiCOM.EditText)(this.GetItem("ETCNFAGENT").Specific));
            this.ETCNFAGENN = ((SAPbouiCOM.EditText)(this.GetItem("ETCNFAGENN").Specific));
            this.ETDCLRNTCD = ((SAPbouiCOM.EditText)(this.GetItem("ETDCLRNTCD").Specific));
            this.STBENTRYNO = ((SAPbouiCOM.StaticText)(this.GetItem("STBENTRYNO").Specific));
            this.ETBENTRYNO = ((SAPbouiCOM.EditText)(this.GetItem("ETBENTRYNO").Specific));
            this.ETDELDATE = ((SAPbouiCOM.EditText)(this.GetItem("ETDELDATE").Specific));
            this.ETDOCENTRY = ((SAPbouiCOM.EditText)(this.GetItem("ETDOCENTRY").Specific));
            this.ETETA = ((SAPbouiCOM.EditText)(this.GetItem("ETETA").Specific));
            this.ETSHIPDATE = ((SAPbouiCOM.EditText)(this.GetItem("ETSHIPDATE").Specific));
            this.ETBRTHDATE = ((SAPbouiCOM.EditText)(this.GetItem("ETBRTHDATE").Specific));
            this.ETBOEDATE = ((SAPbouiCOM.EditText)(this.GetItem("ETBOEDATE").Specific));
            this.ETBOLDT = ((SAPbouiCOM.EditText)(this.GetItem("ETBOLDT").Specific));
            this.ETDUTYDATE = ((SAPbouiCOM.EditText)(this.GetItem("ETDUTYDATE").Specific));
            this.ETRELSDATE = ((SAPbouiCOM.EditText)(this.GetItem("ETRELSDATE").Specific));
            this.ETETD = ((SAPbouiCOM.EditText)(this.GetItem("ETETD").Specific));
            this.CBSHIPTYPE = ((SAPbouiCOM.ComboBox)(this.GetItem("CBSHIPTYPE").Specific));
            this.BTCOPY = ((SAPbouiCOM.Button)(this.GetItem("BTCOPY").Specific));
            this.BTCOPY.ChooseFromListBefore += new SAPbouiCOM._IButtonEvents_ChooseFromListBeforeEventHandler(this.BTCOPY_ChooseFromListBefore);
            this.BTCOPY.ChooseFromListAfter += new SAPbouiCOM._IButtonEvents_ChooseFromListAfterEventHandler(this.BTCOPY_ChooseFromListAfter);
            this.PN_03 = ((SAPbouiCOM.Folder)(this.GetItem("PN_03").Specific));
            this.PN_03.ClickAfter += new SAPbouiCOM._IFolderEvents_ClickAfterEventHandler(this.PN_03_ClickAfter);
            this.OnCustomInitialize();

        }

        private void PN_03_ClickAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item("FIL_FRM_UDO_GIT");
            SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("MTX02").Specific;
            SAPbobsCOM.Recordset oRS = (SAPbobsCOM.Recordset)Global.oComp.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            SAPbouiCOM.DBDataSource oDTs = oForm.DataSources.DBDataSources.Item("@FIL_DR_LNDCTST");
            try
            {
                oForm.Freeze(true);
                int row = 0;
                if (oMatrix.RowCount == 0 || oDTs.Size == 1)
                {
                    oDTs.Clear();
                    oMatrix.Clear();
                    string qStr = @"SELECT ""AlcCode"", ""AlcName"" FROM ""OALC"" ORDER BY ""AlcCode""";
                    oRS.DoQuery(qStr);
                }
                else if (ETDOCENTRY.Value != "")
                {
                    string AlcCode = "";

                    for (int i = 0; i < oDTs.Size; i++)
                    {
                        if (!string.IsNullOrEmpty(AlcCode))
                            AlcCode += ",";
                        AlcCode += oDTs.GetValue("U_AlcCode", i).ToString();
                    }

                    if (!string.IsNullOrEmpty(AlcCode))
                    { 
                        string qStr = @"SELECT ""AlcCode"", ""AlcName"" FROM ""OALC"" WHERE ""AlcCode"" NOT IN ({0}) ORDER BY ""AlcCode""";
                        qStr = string.Format(qStr, AlcCode);
                        oRS.DoQuery(qStr);
                        row = oDTs.Size;
                    }
                }

                while (!oRS.EoF)
                {
                    row++;
                    oMatrix.AddRow();
                    oMatrix.SetCellWithoutValidation(row, "CLCODE", oRS.Fields.Item("AlcCode").Value.ToString());
                    oMatrix.SetCellWithoutValidation(row, "CLNAME", oRS.Fields.Item("AlcName").Value.ToString());
                    oRS.MoveNext();
                }

                oMatrix.AutoResizeColumns();
            }
            finally
            {
                oForm.Freeze(false);
            }
        }

        private static void InitFormAddMode(ref SAPbouiCOM.Form pForm, ref bool BubbleEvent)
        {
            try
            {
                if (pForm.Mode == SAPbouiCOM.BoFormMode.fm_ADD_MODE)
                {
                    //SAPbouiCOM.ComboBox ocmb = (SAPbouiCOM.ComboBox)pForm.Items.Item("CBSERIES").Specific;                                                                         //1 step do generate series:
                    //Global.GFunc.LoadComboBoxSeries(ocmb, "FIL_D_INSPDECN");
                    //string oComValue = ocmb.Selected.Value;
                    //long DocNo = pForm.BusinessObject.GetNextSerialNumber(oComValue, "FIL_D_INSPDECN");

                    //pForm.DataSources.DBDataSources.Item("@FIL_DH_INSPDECN").SetValue("DocNum", 0, DocNo.ToString());
                }

                //Current Date
                SAPbouiCOM.EditText oedt = (SAPbouiCOM.EditText)pForm.Items.Item("ETDOCDATE").Specific; //assign / define a edittext
                oedt.Active = true;
                oedt.String = "W";
            }

            catch (Exception)
            {

            }
        }

        private void OnCustomInitialize()
        {

        }

        private void Form_DataLoadAfter(ref SAPbouiCOM.BusinessObjectInfo pVal)
        {
            SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);
            try
            {
                oForm.Freeze(true);
                //If Form Is Canceled
                SAPbouiCOM.DBDataSource oDBH = (SAPbouiCOM.DBDataSource)oForm.DataSources.DBDataSources.Item("@FIL_DH_GIT");   //DEFINE  DATASOURCES.
                if (oDBH.Size > 0)
                {
                    string canceled = oDBH.GetValue("CANCELED", 0).Trim();

                    if (canceled == "Y")
                    {
                        oForm.Title = "Goods In Transit (Canceled)";
                    }
                    else 
                    {
                        oForm.Title ="Goods In Transit";
                    }
                }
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

        private void BTCOPY_ChooseFromListBefore(object sboObject, SAPbouiCOM.SBOItemEventArg pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;
            SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);
            oForm.Freeze(true);

            // Get the ChooseFromList object for the button clicked
            SAPbouiCOM.ChooseFromList oCfl = oForm.ChooseFromLists.Item(((SAPbouiCOM.Button)oForm.Items.Item(pVal.ItemUID).Specific).ChooseFromListUID);

            // Create conditions for filtering the CFL
            SAPbouiCOM.Conditions oCons = new SAPbouiCOM.Conditions();
            SAPbouiCOM.Condition oCon;

            oCon = oCons.Add();
            oCon.Alias = "DocStatus";
            oCon.Operation = SAPbouiCOM.BoConditionOperation.co_EQUAL;
            oCon.CondVal = "O";

            oCfl.SetConditions(oCons);

            oForm.Freeze(false);

        }

        private void BTCOPY_ChooseFromListAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            try
            {
                SAPbouiCOM.Form oform = Application.SBO_Application.Forms.Item(pVal.FormUID);
                SAPbouiCOM.ISBOChooseFromListEventArg cflEvent = (SAPbouiCOM.ISBOChooseFromListEventArg)pVal;
                string Uid = cflEvent.ChooseFromListUID;

                SAPbouiCOM.DataTable oDataTable = cflEvent.SelectedObjects;

                if (oDataTable != null)
                {
                    string strDocEntry = "";
                    for (int i = 0; i < oDataTable.Rows.Count; i++)
                    {
                        if (strDocEntry != "")
                            strDocEntry = strDocEntry + "," + oDataTable.GetValue("DocEntry", i).ToString();
                        else
                            strDocEntry = oDataTable.GetValue("DocEntry", i).ToString();
                    }
                    Form_No_POList SoList = new Form_No_POList();
                    SoList.Show();
                    SAPbouiCOM.Form cForm = Application.SBO_Application.Forms.Item("FIL_FRM_NO_POLIST");

                    Form_No_POList.LoadPOList(ref cForm, strDocEntry);
                }
            }
            catch (Exception ex) { }

        }

        private void ETCARDCODE_ChooseFromListBefore(object sboObject, SAPbouiCOM.SBOItemEventArg pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;
            SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);
            oForm.Freeze(true);

            // Get the ChooseFromList object for the button clicked
            SAPbouiCOM.ChooseFromList oCfl = oForm.ChooseFromLists.Item(((SAPbouiCOM.EditText)oForm.Items.Item(pVal.ItemUID).Specific).ChooseFromListUID);

            // Create conditions for filtering the CFL
            SAPbouiCOM.Conditions oCons = new SAPbouiCOM.Conditions();
            SAPbouiCOM.Condition oCon;

            oCon = oCons.Add();
            oCon.Alias = "CardType";
            oCon.Operation = SAPbouiCOM.BoConditionOperation.co_EQUAL;
            oCon.CondVal = "S";

            oCfl.SetConditions(oCons);

            oForm.Freeze(false);
        }

        private void ETCARDCODE_ChooseFromListAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            SAPbouiCOM.ISBOChooseFromListEventArg cflArg = (SAPbouiCOM.ISBOChooseFromListEventArg)pVal;
            SAPbouiCOM.DataTable dt = cflArg.SelectedObjects;
            if (dt == null || dt.Rows.Count == 0)
                return;

            string Code = dt.GetValue("CardCode", 0).ToString().Trim();
            string Name = dt.GetValue("CardName", 0).ToString().Trim();

            ETCARDCODE.Value = Code;
            ETCARDNAME.Value = Name;
        }

        private void ETLCNUM_ChooseFromListAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            SAPbouiCOM.ISBOChooseFromListEventArg cflArg = (SAPbouiCOM.ISBOChooseFromListEventArg)pVal;
            SAPbouiCOM.DataTable dt = cflArg.SelectedObjects;
            if (dt == null || dt.Rows.Count == 0)
                return;

            string Code = dt.GetValue("Code", 0).ToString().Trim();

            ETLCNUM.Value = Code;
        }

        private void MTX02_ChooseFromListAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            SAPbouiCOM.ISBOChooseFromListEventArg cflArg = (SAPbouiCOM.ISBOChooseFromListEventArg)pVal;

            if (cflArg.SelectedObjects == null || cflArg.SelectedObjects.Rows.Count == 0)
                return;
            {
                SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);
                SAPbouiCOM.DataTable dt = cflArg.SelectedObjects;

                if (cflArg.SelectedObjects.UniqueID == "CFL_OCRD3")
                {
                    SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("MTX02").Specific;
                    string Code = dt.GetValue("CardCode", 0).ToString().Trim();

                    //oMatrix.SetCellWithoutValidation(pVal.Row, "CLCARDCODE", Code);

                    SAPbouiCOM.EditText CLCARDCODE = (SAPbouiCOM.EditText)oMatrix.Columns.Item("CLCARDCODE").Cells.Item(pVal.Row).Specific;
                    CLCARDCODE.Value = Code;
                }
            }
        }

        private void ETCURRENCY_ChooseFromListAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            SAPbouiCOM.ISBOChooseFromListEventArg cflArg = (SAPbouiCOM.ISBOChooseFromListEventArg)pVal;
            SAPbouiCOM.DataTable dt = cflArg.SelectedObjects;
            if (dt == null || dt.Rows.Count == 0)
                return;

            string Code = dt.GetValue("CurrCode", 0).ToString().Trim();

            ETCURRENCY.Value = Code;
        }

        private void MTX02_ChooseFromListBefore(object sboObject, SAPbouiCOM.SBOItemEventArg pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;
            if (pVal.ColUID == "CLCARDCODE")
            {
                SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);
                try
                {
                    oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);
                    oForm.Freeze(true);

                    SAPbouiCOM.Matrix oMtx = (SAPbouiCOM.Matrix)oForm.Items.Item("MTX02").Specific;
                    string cflUid = oMtx.Columns.Item("CLCARDCODE").ChooseFromListUID;
                    SAPbouiCOM.ChooseFromList oCfl = oForm.ChooseFromLists.Item(cflUid);

                    oCfl.SetConditions(null);

                    SAPbouiCOM.Conditions oCons = (SAPbouiCOM.Conditions)Application.SBO_Application.CreateObject(SAPbouiCOM.BoCreatableObjectType.cot_Conditions);
                    SAPbouiCOM.Condition oCon = oCons.Add();
                    oCon.Alias = "CardType";
                    oCon.Operation = SAPbouiCOM.BoConditionOperation.co_EQUAL;
                    oCon.CondVal = "S";

                    oCfl.SetConditions(oCons);
                }
                catch (Exception ex)
                {
                    Application.SBO_Application.SetStatusBarMessage("CFL filter error: " + ex.Message,
                        SAPbouiCOM.BoMessageTime.bmt_Short, true);
                }
                finally
                {
                    if (oForm != null) oForm.Freeze(false);
                }
            }

        }

        private void MTX01_ValidateBefore(object sboObject, SAPbouiCOM.SBOItemEventArg pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;
            if (pVal.ColUID == "CLQUANTITY")
            {
                SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item(pVal.FormUID);
                try
                {
                    oForm.Freeze(true);
                    SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("MTX01").Specific;
                    SAPbobsCOM.Recordset oRS = (SAPbobsCOM.Recordset)Global.oComp.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                    int row = pVal.Row;

                    if (row <= 0) return;
                    string GetAValue = "";
                    SAPbouiCOM.EditText Qty = (SAPbouiCOM.EditText)oMatrix.Columns.Item("CLQUANTITY").Cells.Item(row).Specific;
                    SAPbouiCOM.EditText Price = (SAPbouiCOM.EditText)oMatrix.Columns.Item("CLUNTPRICE").Cells.Item(row).Specific;

                    if (!string.IsNullOrEmpty(ETDOCENTRY.Value))
                    {
                        string DocENtry_sql = ETDOCENTRY.Value;
                        SAPbouiCOM.EditText BaseEntry = (SAPbouiCOM.EditText)oMatrix.Columns.Item("CLBASENTRY").Cells.Item(row).Specific;
                        SAPbouiCOM.EditText Item = (SAPbouiCOM.EditText)oMatrix.Columns.Item("CLITEMCODE").Cells.Item(row).Specific;

                        string qStr = $@"
                                        SELECT
                                            T1.""DocEntry""  AS ""POEntry"",
                                            T1.""LineNum""   AS ""BaseLine"",
                                            T1.""ItemCode""  AS ""ItemCode"",
                                            T1.""OpenQty"" - IFNULL(G.""IssuedQty"", 0) AS ""OpenQuantity""
                                        FROM ""OPOR"" T0
                                        INNER JOIN ""POR1"" T1
                                            ON T0.""DocEntry"" = T1.""DocEntry""
                                        LEFT OUTER JOIN
                                        (
                                            SELECT
                                                ""U_BASENTRY"",
                                                ""U_BASELINE"",
                                                ""U_ITEMCODE"",
                                                IFNULL(SUM(""U_QUANTITY""), 0) AS ""IssuedQty""
                                            FROM ""@FIL_DR_GIT""
                                            WHERE ""DocEntry"" <> {DocENtry_sql}
                                            GROUP BY
                                                ""U_BASENTRY"",
                                                ""U_BASELINE"",
                                                ""U_ITEMCODE""
                                        ) G
                                            ON  G.""U_BASENTRY"" = T1.""DocEntry""
                                            AND G.""U_BASELINE"" = T1.""LineNum""
                                            AND G.""U_ITEMCODE"" = T1.""ItemCode""
                                        WHERE
                                            T0.""CANCELED"" = 'N'
                                            AND T0.""DocEntry"" = {BaseEntry.Value}
                                            AND T1.""ItemCode"" = {Item.Value}
                                        ORDER BY
                                            T0.""DocNum"",
                                            T1.""LineNum""";


                        oRS.DoQuery(qStr);

                        SAPbouiCOM.EditText QtyChk = (SAPbouiCOM.EditText)oMatrix.Columns.Item("CLPREAQTY").Cells.Item(row).Specific;
                        QtyChk.Value = oRS.Fields.Item("OpenQuantity").Value.ToString();
                        GetAValue = QtyChk.Value;
                    }
                    else
                    {
                        SAPbouiCOM.EditText QtyChk = (SAPbouiCOM.EditText)oMatrix.Columns.Item("CLPREAQTY").Cells.Item(row).Specific;
                        GetAValue = QtyChk.Value.ToString();
                    }

                    double qty = 0;
                    double qtyChk = 0;

                    double.TryParse(Qty.Value, out qty);
                    double.TryParse(GetAValue, out qtyChk);

                    if (qty > qtyChk)
                    {
                        Qty.Value = GetAValue;
                        qty = qtyChk;
                        Application.SBO_Application.StatusBar.SetText("Row No " + row + ".Available Quantity is : " + qtyChk + "",
                                            SAPbouiCOM.BoMessageTime.bmt_Short, SAPbouiCOM.BoStatusBarMessageType.smt_Error);
                    }

                    double price = 0;
                    double.TryParse(Price.Value, out price);

                    double lineTotal = qty * price;
                    oMatrix.SetCellWithoutValidation(row, "CLLNETOTAL", lineTotal.ToString());

                    //Header Total 
                    decimal total = 0;
                    int rowCount = oMatrix.RowCount;
                    for (int i = 1; i <= rowCount; i++)
                    {
                        SAPbouiCOM.EditText etTotal = (SAPbouiCOM.EditText)oMatrix.Columns.Item("CLLNETOTAL").Cells.Item(i).Specific;
                        if (!string.IsNullOrEmpty(etTotal.Value))
                        {
                            total += decimal.Parse(etTotal.Value);
                        }
                    }

                    SAPbouiCOM.EditText ETTotal = (SAPbouiCOM.EditText)oForm.Items.Item("ETTVALUE").Specific;
                    ETTotal.Value = total.ToString();
                }

                catch (Exception ex)
                {
                    Application.SBO_Application.StatusBar.SetText(ex.ToString(),
                                                               SAPbouiCOM.BoMessageTime.bmt_Short, SAPbouiCOM.BoStatusBarMessageType.smt_Error);
                }
                finally
                {
                    oForm.Freeze(false);
                }

            }
            //Header Total 

        }

        internal static void ItemList(List<(string DocEntry, string BaseType, int BaseLine, string PONumber, string ItemCode,
                                 string ItemDescription, double OpenQuantity, double UnitPrice, double TotalPrice, double GRPOQuantity)> data)
        {
            SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item("FIL_FRM_UDO_GIT");
            SAPbouiCOM.Matrix MTX01 = (SAPbouiCOM.Matrix)oForm.Items.Item("MTX01").Specific;
            SAPbouiCOM.DBDataSource ODataSource = oForm.DataSources.DBDataSources.Item("@FIL_DR_GIT");

            oForm.Freeze(true);

            try
            {
                ODataSource.Clear();

                HashSet<string> uniqueDocNums = new HashSet<string>();

                for (int i = 0; i < data.Count; i++)
                {
                    ODataSource.InsertRecord(ODataSource.Size);
                    ODataSource.SetValue("LineId",      ODataSource.Size - 1, (i + 1).ToString());
                    ODataSource.SetValue("U_BASENTRY",  ODataSource.Size - 1, data[i].DocEntry.ToString());
                    ODataSource.SetValue("U_BASETYPE",  ODataSource.Size - 1, data[i].BaseType.ToString());
                    ODataSource.SetValue("U_BASEREF",   ODataSource.Size - 1, data[i].PONumber.ToString());
                    ODataSource.SetValue("U_BASELINE",  ODataSource.Size - 1, data[i].BaseLine.ToString());
                    ODataSource.SetValue("U_ITEMCODE",  ODataSource.Size - 1, data[i].ItemCode);
                    ODataSource.SetValue("U_ITEMNAME",  ODataSource.Size - 1, data[i].ItemDescription);
                    ODataSource.SetValue("U_QUANTITY",  ODataSource.Size - 1, data[i].OpenQuantity.ToString());
                    ODataSource.SetValue("U_GRPOQTY",   ODataSource.Size - 1, data[i].GRPOQuantity.ToString());
                    ODataSource.SetValue("U_UNTPRICE",  ODataSource.Size - 1, data[i].UnitPrice.ToString());
                    ODataSource.SetValue("U_LINETOTAL", ODataSource.Size - 1, data[i].TotalPrice.ToString());
                    ODataSource.SetValue("U_PREAQTY",   ODataSource.Size - 1, data[i].OpenQuantity.ToString());
                }

                //string concatenatedBaseRef = $"{Comments}  Based on Sales Order {string.Join(",", uniqueDocNums)}";

                MTX01.LoadFromDataSource();
                MTX01.AutoResizeColumns();
            }
            catch (Exception)
            {

            }
            finally
            {
                oForm.Freeze(false);
            }
        }
    }
}
