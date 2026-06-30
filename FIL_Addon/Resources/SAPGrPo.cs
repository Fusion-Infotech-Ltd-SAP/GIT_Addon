using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SAPbouiCOM.Framework;
using FIL_Addon.Model;


namespace FIL_Addon.Resources
{
    public class SAPGrPo
    {
        public String GITNumber;
        public String GITEntry;
        public SAPGrPo()
        {
            Application.SBO_Application.ItemEvent += new SAPbouiCOM._IApplicationEvents_ItemEventEventHandler(SBO_Application_ItemEvent);
        }

        private void SBO_Application_ItemEvent(string FormUID, ref SAPbouiCOM.ItemEvent pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;

            if (pVal.FormTypeEx == "143" && pVal.EventType != SAPbouiCOM.BoEventTypes.et_FORM_UNLOAD)
            {
                SAPbouiCOM.Form oForm  = Application.SBO_Application.Forms.GetFormByTypeAndCount(pVal.FormType, pVal.FormTypeCount);
                try
                {
                    oForm.Freeze(true);

                    if (pVal.EventType == SAPbouiCOM.BoEventTypes.et_FORM_LOAD && pVal.BeforeAction == true)
                    {
                        SAPbouiCOM.ChooseFromListCollection oCFLs = oForm.ChooseFromLists;

                        try
                        {
                            oCFLs.Item("FIL_D_GIT");
                            return;
                        }
                        catch { }

                        SAPbouiCOM.ChooseFromListCreationParams oParams = (SAPbouiCOM.ChooseFromListCreationParams)Application.SBO_Application.CreateObject(
                                                                           SAPbouiCOM.BoCreatableObjectType.cot_ChooseFromListCreationParams);

                        oParams.UniqueID = "CFLGIT";
                        oParams.ObjectType = "FIL_D_GIT";
                        oParams.MultiSelection = false;
                        oCFLs.Add(oParams);

                        SAPbouiCOM.Item StGit = oForm.Items.Add("STGITNUM", SAPbouiCOM.BoFormItemTypes.it_STATIC); // we are going to create
                        SAPbouiCOM.Item STOPDN = oForm.Items.Item("230");
                        StGit.Top = STOPDN.Top + 18;
                        StGit.Height = STOPDN.Height;
                        StGit.Width = STOPDN.Width;
                        StGit.Left = STOPDN.Left;

                        SAPbouiCOM.StaticText osGit = ((SAPbouiCOM.StaticText)(StGit.Specific));
                        osGit.Caption = "GIT Number";

                        //DocEntry
                        SAPbouiCOM.Item ETOPDN = oForm.Items.Item("222");
                        SAPbouiCOM.Item ETGitENTRY = oForm.Items.Add("ETGITETRY", SAPbouiCOM.BoFormItemTypes.it_EDIT);
                        ETGitENTRY.Top = ETOPDN.Top + 18;
                        ETGitENTRY.Height = ETOPDN.Height;
                        ETGitENTRY.Width = 1;
                        ETGitENTRY.Left = ETOPDN.Left;

                        SAPbouiCOM.EditText oGitENTRY = (SAPbouiCOM.EditText)(ETGitENTRY.Specific);
                        oGitENTRY.DataBind.SetBound(true, "OPDN", "U_GITENTRY");

                        //DocNum
                        SAPbouiCOM.Item ETGit = oForm.Items.Add("ETGITNUM", SAPbouiCOM.BoFormItemTypes.it_EDIT);
                        ETGit.Top = ETOPDN.Top + 18;
                        ETGit.Height = ETOPDN.Height;
                        ETGit.Width = ETOPDN.Width;
                        ETGit.Left = ETOPDN.Left;

                        SAPbouiCOM.EditText oGit = (SAPbouiCOM.EditText)(ETGit.Specific);
                        oGit.DataBind.SetBound(true, "OPDN", "U_GITREF");

                        oGit.ChooseFromListUID = "CFLGIT";
                        oGit.ChooseFromListAlias = "DocNum";

                        //Link Button of GIT
                        SAPbouiCOM.Item LINKGIT = oForm.Items.Add("LINKGIT", SAPbouiCOM.BoFormItemTypes.it_LINKED_BUTTON);
                        LINKGIT.Top = ETOPDN.Top + 18;
                        LINKGIT.Left = STOPDN.Left + 107;
                        LINKGIT.LinkTo = "ETGITETRY";
                        SAPbouiCOM.LinkedButton oLinkedButton = (SAPbouiCOM.LinkedButton)LINKGIT.Specific;
                        oLinkedButton.LinkedObjectType = "FIL_D_GIT";

                        SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("38").Specific;
                        oMatrix.Columns.Item("U_GITENTRY").Editable = false;
                        oMatrix.Columns.Item("U_GITLINE").Editable = false;

                        oForm.Items.Item("4").Click();
                    }

                    else if (pVal.EventType == SAPbouiCOM.BoEventTypes.et_ITEM_PRESSED
                          && pVal.BeforeAction && pVal.ItemUID == "LINKGIT")
                    {
                        BubbleEvent = true;

                        SAPbouiCOM.EditText ETGITNUM = (SAPbouiCOM.EditText)oForm.Items.Item("ETGITNUM").Specific;
                        string DocNum = ETGITNUM.Value.Trim();

                        Form_UDO_GIT FormGIT = new Form_UDO_GIT();
                        FormGIT.Show();
                        SAPbouiCOM.Form cForm = Application.SBO_Application.Forms.Item("FIL_FRM_UDO_GIT");
                        try
                        {
                            cForm.Freeze(true);
                            cForm.Mode = SAPbouiCOM.BoFormMode.fm_FIND_MODE;
                            cForm.Items.Item("ETDOCNUM").Enabled = true;
                            SAPbouiCOM.EditText ETDOCNUM = (SAPbouiCOM.EditText)cForm.Items.Item("ETDOCNUM").Specific;
                            ETDOCNUM.Value = DocNum;
                            cForm.Items.Item("1").Click();
                            cForm.Items.Item("FOLSZTYP").Click();
                            cForm.Freeze(false);
                        }
                        catch (Exception ex) { }
                        finally
                        {
                            cForm.Freeze(false);
                        }
                    }

                    else if (pVal.EventType == SAPbouiCOM.BoEventTypes.et_CHOOSE_FROM_LIST
                              && pVal.BeforeAction && pVal.ItemUID == "ETGITNUM")
                    {
                        SAPbouiCOM.ChooseFromList oCfl = oForm.ChooseFromLists.Item(((SAPbouiCOM.EditText)oForm.Items.Item(pVal.ItemUID).Specific).ChooseFromListUID);

                        oCfl.SetConditions(null);
                        SAPbouiCOM.Conditions oCons = (SAPbouiCOM.Conditions)Application.SBO_Application.CreateObject(SAPbouiCOM.BoCreatableObjectType.cot_Conditions);
                        SAPbouiCOM.Condition oCon;

                        oCon = oCons.Add();
                        oCon.Alias = "Status";
                        oCon.Operation = SAPbouiCOM.BoConditionOperation.co_EQUAL;
                        oCon.CondVal = "O";
                        oCon.Relationship = SAPbouiCOM.BoConditionRelationship.cr_AND;

                        oCon = oCons.Add();
                        oCon.Alias = "U_CARDCODE";
                        oCon.Operation = SAPbouiCOM.BoConditionOperation.co_EQUAL;
                        oCon.CondVal =
                        ((SAPbouiCOM.EditText)oForm.Items.Item("4").Specific).Value;

                        oCfl.SetConditions(oCons);
                    }

                    else if (pVal.EventType == SAPbouiCOM.BoEventTypes.et_CHOOSE_FROM_LIST
                              && !pVal.BeforeAction && pVal.ItemUID == "ETGITNUM")
                    {
                        SAPbouiCOM.IChooseFromListEvent oCFL = (SAPbouiCOM.IChooseFromListEvent)pVal;
                        if (oCFL.ChooseFromListUID != "CFLGIT")
                            return;

                        SAPbouiCOM.DataTable dt = oCFL.SelectedObjects;
                        if (dt == null) return;

                        string docNum = dt.GetValue("DocNum", 0).ToString();
                        string docEntry = dt.GetValue("DocEntry", 0).ToString();

                        ((SAPbouiCOM.EditText)oForm.Items.Item("ETGITNUM").Specific).Value = docNum;
                        ((SAPbouiCOM.EditText)oForm.Items.Item("ETGITETRY").Specific).Value = docEntry;
                    }

                    else if (pVal.EventType == SAPbouiCOM.BoEventTypes.et_COMBO_SELECT
                              && !pVal.BeforeAction && pVal.ItemUID == "10000330")
                    {
                        SAPbouiCOM.Form oFormPop = Application.SBO_Application.Forms.ActiveForm;
                        SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oFormPop.Items.Item("7").Specific;
                        SAPbouiCOM.ComboBox cb = (SAPbouiCOM.ComboBox)oForm.Items.Item("10000330").Specific;
                        if (cb.Selected != null)
                        {
                            string selectedValue = cb.Selected.Description;
                            if (selectedValue == "22")
                            {
                                //Set Global Value
                                GITNumber = ((SAPbouiCOM.EditText)oForm.Items.Item("ETGITNUM").Specific).Value;
                                GITEntry = ((SAPbouiCOM.EditText)oForm.Items.Item("ETGITETRY").Specific).Value;

                                if (!string.IsNullOrEmpty(GITEntry))
                                {
                                    SAPbobsCOM.Recordset oRS = (SAPbobsCOM.Recordset)Global.oComp.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                                    string qStr = @"SELECT DISTINCT D.""U_BASEREF"" FROM ""@FIL_DH_GIT"" M
                                                    INNER JOIN ""@FIL_DR_GIT"" D ON M.""DocEntry"" = D.""DocEntry""
                                                    WHERE M.""DocEntry"" = " + GITEntry + ";";
                                    oRS.DoQuery(qStr);

                                    List<string> baseRefList = new List<string>();

                                    while (!oRS.EoF)
                                    {
                                        baseRefList.Add(oRS.Fields.Item("U_BASEREF").Value.ToString());
                                        oRS.MoveNext();
                                    }

                                    if (baseRefList != null && baseRefList.Count > 0)
                                    {
                                        oMatrix.ClearSelections();

                                        for (int i = 1; i <= oMatrix.RowCount; i++)
                                        {
                                            string CurrentPoNo = ((SAPbouiCOM.EditText)oMatrix.Columns.Item("DocNum").Cells.Item(i).Specific).Value;
                                            bool isMatch = baseRefList.Any(x => x.Equals(CurrentPoNo, StringComparison.OrdinalIgnoreCase));
                                            if (isMatch == true)
                                            {
                                                oMatrix.Columns.Item("0").Cells.Item(i).Click(SAPbouiCOM.BoCellClickType.ct_Regular, (int)SAPbouiCOM.BoModifiersEnum.mt_CTRL);
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    oMatrix.ClearSelections();
                                    oMatrix.Columns.Item("0").Cells.Item(1).Click(SAPbouiCOM.BoCellClickType.ct_Regular, (int)SAPbouiCOM.BoModifiersEnum.mt_CTRL);
                                }
                            }
                        }
                    }

                    else if (pVal.EventType == SAPbouiCOM.BoEventTypes.et_FORM_ACTIVATE
                             && pVal.ItemUID == "")
                    {
                        if (!string.IsNullOrEmpty(GITNumber))
                        {
                            //Set Global While Copy From PO
                            ((SAPbouiCOM.EditText)oForm.Items.Item("ETGITNUM").Specific).Value = GITNumber;
                            ((SAPbouiCOM.EditText)oForm.Items.Item("ETGITETRY").Specific).Value = GITEntry;

                            //Reset Global Value
                            GITNumber = "";
                            GITEntry = "";
                        }
                    }

                    //Data Add After Event
                    else if (pVal.EventType == SAPbouiCOM.BoEventTypes.et_ITEM_PRESSED
                              && !pVal.BeforeAction && pVal.ItemUID == "1")
                    {
                        SAPbouiCOM.DBDataSource oDS = oForm.DataSources.DBDataSources.Item("OPDN");
                        string grpoDocNum = oDS.GetValue("DocNum", 0).Trim();
                        string grpoGitEntry = oDS.GetValue("U_GITENTRY", 0).Trim();
                        string grpoGitRef   = oDS.GetValue("U_GITREF", 0).ToString();
                        if (!string.IsNullOrEmpty(grpoGitEntry))
                        {
                            int grpoDocEntry = Convert.ToInt32(oDS.GetValue("DocEntry", 0).ToString().Trim());
        
                            if (grpoDocEntry != 0)
                            {
                                SAPbobsCOM.Recordset rs = (SAPbobsCOM.Recordset)Global.oComp.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                                string q = $@"
                                             SELECT ""U_LCNUM""
                                             FROM ""@FIL_DH_GIT""
                                             WHERE ""DocEntry"" = {grpoGitEntry}";

                                rs.DoQuery(q);
                                string GitLCNo = rs.Fields.Item("U_LCNUM").Value.ToString();
                                CreateLandedCostFromGRPO(grpoDocEntry, grpoDocNum, grpoGitEntry, grpoGitRef, GitLCNo);
                            }
                        }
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

            else if (pVal.FormTypeEx == "425" && pVal.EventType != SAPbouiCOM.BoEventTypes.et_FORM_UNLOAD)
            {
                if (pVal.EventType == SAPbouiCOM.BoEventTypes.et_ITEM_PRESSED
                     && !pVal.BeforeAction && pVal.ItemUID == "43")
                {
                    SAPbouiCOM.Form oFormPop = Application.SBO_Application.Forms.ActiveForm;
                    try
                    {
                        oFormPop.Freeze(true);
                        SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oFormPop.Items.Item("3").Specific;

                        if (!string.IsNullOrEmpty(GITEntry))
                        {
                            SAPbobsCOM.Recordset oRS = (SAPbobsCOM.Recordset)Global.oComp.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

                            string qStr = @"
                                        SELECT D.""DocEntry"", D.""LineId"", D.""U_BASEREF"", D.""U_ITEMCODE"", ( D.""U_QUANTITY"" - D.""U_GRPOQTY"" ) AS ""U_REMQTY""
                                        FROM ""@FIL_DH_GIT"" M
                                        INNER JOIN ""@FIL_DR_GIT"" D ON M.""DocEntry"" = D.""DocEntry""
                                        WHERE M.""DocEntry"" = " + GITEntry + ";";

                            oRS.DoQuery(qStr);

                            List<GITRowModel> gitList = new List<GITRowModel>();

                            while (!oRS.EoF)
                            {
                                GITRowModel row = new GITRowModel
                                {
                                    DocEntry   = oRS.Fields.Item("DocEntry").Value.ToString(),
                                    LineId     = oRS.Fields.Item("LineId").Value.ToString(),
                                    U_BASEREF  = oRS.Fields.Item("U_BASEREF").Value.ToString(),
                                    U_ITEMCODE = oRS.Fields.Item("U_ITEMCODE").Value.ToString(),
                                    U_REMQTY   = Convert.ToDouble(oRS.Fields.Item("U_REMQTY").Value)
                                };

                                gitList.Add(row);
                                oRS.MoveNext();
                            }

                            if (gitList != null && gitList.Count > 0)
                            {
                                oMatrix.ClearSelections();

                                for (int i = 1; i <= oMatrix.RowCount; i++)
                                {
                                    string CurrentPoNo   = ((SAPbouiCOM.EditText)oMatrix.Columns.Item("1").Cells.Item(i).Specific).Value;
                                    string CurrentItemNo = ((SAPbouiCOM.EditText)oMatrix.Columns.Item("2").Cells.Item(i).Specific).Value;
                                    GITRowModel match = gitList
                                        .FirstOrDefault(x =>
                                            x.U_BASEREF.Trim().Equals(CurrentPoNo, StringComparison.OrdinalIgnoreCase) &&
                                            x.U_ITEMCODE.Trim().Equals(CurrentItemNo, StringComparison.OrdinalIgnoreCase));

                                    if (match != null)
                                    {
                                        double quantity = match.U_REMQTY;
                                        ((SAPbouiCOM.EditText)oMatrix.Columns.Item("5").Cells.Item(i).Specific).Value = quantity.ToString();
                                        oMatrix.SetCellWithoutValidation(i, "U_GITENTRY", match.DocEntry);
                                        oMatrix.SetCellWithoutValidation(i, "U_GITLINE", match.LineId);
                                        oMatrix.Columns.Item("0").Cells.Item(i).Click(SAPbouiCOM.BoCellClickType.ct_Regular, (int)SAPbouiCOM.BoModifiersEnum.mt_CTRL);
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                       Application.SBO_Application.SetStatusBarMessage("Error - " + ex.ToString(), SAPbouiCOM.BoMessageTime.bmt_Medium, true);
                    }
                    finally
                    {
                        oFormPop.Freeze(false);
                    }
                }
            }
        
        }
        private void CreateLandedCostFromGRPO(int grpoDocEntry, string grpoDocNum, string grpoGitEntry,string grpoGitRef, string SetUDFLCno)
        {
            try
            {
                // Get GRPO line numbers (PDN1.LineNum)
                System.Collections.Generic.List<int> grpoLines = GetGRPOLineNums(grpoDocEntry);
                if (grpoLines.Count == 0)
                    return;

                // LandedCostsService
                SAPbobsCOM.CompanyService cs = Global.oComp.GetCompanyService();
                SAPbobsCOM.LandedCostsService lcService =
                    (SAPbobsCOM.LandedCostsService)cs.GetBusinessService(SAPbobsCOM.ServiceTypes.LandedCostsService);

                SAPbobsCOM.LandedCost lc =
                    (SAPbobsCOM.LandedCost)lcService.GetDataInterface(SAPbobsCOM.LandedCostsServiceDataInterfaces.lcsLandedCost);

                //Series by Branch
                int bplId = GetGRPOBranchId(grpoDocEntry);
                int lcSeries = ( bplId > 0)
                                ? GetSeriesForBranch("69", bplId) //Landed Cost Object Code is 69
                                : 0;

                if (lcSeries > 0)
                    lc.Series = lcSeries;

                // Add Item lines = link each GRPO line as base
                foreach (int baseLine in grpoLines)
                {
                    SAPbobsCOM.LandedCost_ItemLine itemLine = lc.LandedCost_ItemLines.Add();
                    itemLine.BaseDocumentType = SAPbobsCOM.LandedCostBaseDocumentTypeEnum.asGoodsReceiptPO; // GRPO :contentReferencE
                    itemLine.BaseEntry = grpoDocEntry;                                                      // GRPO DocEntry
                    itemLine.BaseLine = baseLine;                                                           // PDN1.LineNum
                }


                SAPbobsCOM.Recordset rs = (SAPbobsCOM.Recordset)Global.oComp.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

                string query = $@"
                                SELECT *
                                FROM ""@FIL_DR_LNDCTST""
                                WHERE ""DocEntry"" = '{grpoGitEntry}'
                                ORDER BY ""LineId""";

                rs.DoQuery(query);

                while (!rs.EoF)
                {
                    string lcCode = (rs.Fields.Item("U_ALCCODE").Value ?? "").ToString().Trim();
                    double amount = Convert.ToDouble(rs.Fields.Item("U_AMOUNT").Value ?? 0);
                    string Broker = (rs.Fields.Item("U_CARDCODE").Value ?? "").ToString().Trim();

                    if (!string.IsNullOrEmpty(lcCode) && amount > 0)
                    {
                        var costLine = lc.LandedCost_CostLines.Add();
                        costLine.LandedCostCode = lcCode;
                        costLine.amount = amount;
                        costLine.Broker = Broker;
                    }
                    rs.MoveNext();
                }
                // Add Landed Cost
                SAPbobsCOM.LandedCostParams outParams =
                    (SAPbobsCOM.LandedCostParams)lcService.GetDataInterface(SAPbobsCOM.LandedCostsServiceDataInterfaces.lcsLandedCostParams);

                lc.UserFields.Item("U_LC_NUM").Value   = SetUDFLCno; //Set Mandatory UDF Value
                lc.UserFields.Item("U_GITENTRY").Value = Convert.ToInt32(grpoGitEntry);
                lc.UserFields.Item("U_GITREF").Value   = grpoGitRef;

                outParams = lcService.AddLandedCost(lc); // create Landed Cost

                string LCDocNo = "";
                if (outParams.LandedCostNumber > 0)
                {
                    SAPbobsCOM.Recordset rs2 =(SAPbobsCOM.Recordset)Global.oComp.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                    string query2 = $@"SELECT ""DocNum"" From ""OIPF"" WHERE ""DocEntry"" = '{outParams.LandedCostNumber}'";
                    rs2.DoQuery(query2);

                    if (rs2.RecordCount > 0)
                    {
                        LCDocNo = rs2.Fields.Item("DocNum").Value.ToString();
                    }
                }

                Application.SBO_Application.StatusBar.SetText(
                $"Landed Cost created for GRPO {grpoDocNum}. Landed Cost No: {LCDocNo}",
                SAPbouiCOM.BoMessageTime.bmt_Short,
                SAPbouiCOM.BoStatusBarMessageType.smt_Success);
            }
            catch (Exception ex)
            {
                Application.SBO_Application.SetStatusBarMessage("Error - " + ex.ToString(), SAPbouiCOM.BoMessageTime.bmt_Medium, true);
            }
        }
        private System.Collections.Generic.List<int> GetGRPOLineNums(int grpoDocEntry)
        {
            var lines = new System.Collections.Generic.List<int>();

            SAPbobsCOM.Recordset rs = (SAPbobsCOM.Recordset)Global.oComp.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

            string q = $@"SELECT ""LineNum"" FROM ""PDN1""
                          WHERE ""DocEntry"" = {grpoDocEntry}
                         ORDER BY ""LineNum""";

            rs.DoQuery(q);

            while (!rs.EoF)
            {
                lines.Add(Convert.ToInt32(rs.Fields.Item("LineNum").Value));
                rs.MoveNext();
            }

            return lines;
        }
        private int GetGRPOBranchId(int grpoDocEntry)
        {
            SAPbobsCOM.Recordset rs =
                (SAPbobsCOM.Recordset)Global.oComp.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

            string q = $@"
                        SELECT IFNULL(""BPLId"", 0) AS ""BPLId""
                        FROM ""OPDN""
                        WHERE ""DocEntry"" = {grpoDocEntry}";

            rs.DoQuery(q);

            if (rs.RecordCount == 0) return 0;
            return Convert.ToInt32(rs.Fields.Item("BPLId").Value);
        }
        private int GetSeriesForBranch(string objectCode, int bplId)
        {
            SAPbobsCOM.Recordset rs =
                (SAPbobsCOM.Recordset)Global.oComp.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

            string q = $@"
                 SELECT TOP 1 N.""Series"",B.""BPLId""
                  From ""NNM1"" N
                       Inner Join ""OFPR"" O On O.""Indicator"" = N.""Indicator""
                       Inner Join ""OBPL"" B On B.""BPLId"" = N.""BPLId""
                 Where N.""ObjectCode"" = '{objectCode}'
                 And   N.""BPLId""      = '{bplId}'
                 And   O.""PeriodStat"" In('N', 'C')
                 And   N.""Locked""     = 'N'";

            rs.DoQuery(q);

            if (rs.RecordCount > 0)
                return Convert.ToInt32(rs.Fields.Item("Series").Value);

            return 0;
        }

    }
}
