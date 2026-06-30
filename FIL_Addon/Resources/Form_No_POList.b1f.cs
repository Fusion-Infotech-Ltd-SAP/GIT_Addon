using SAPbouiCOM.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FIL_Addon.Resources
{
    [FormAttribute("FIL_Addon.Resources.Form_No_POList", "Resources/Form_No_POList.b1f")]
    class Form_No_POList : UserFormBase
    {
        private SAPbouiCOM.Button BTSELECT;
        public Form_No_POList()
        {
        }

        /// <summary>
        /// Initialize components. Called by framework after form created.
        /// </summary>
        public override void OnInitializeComponent()
        {
            this.BTSELECT = ((SAPbouiCOM.Button)(this.GetItem("BTSELECT").Specific));
            this.BTSELECT.PressedAfter += new SAPbouiCOM._IButtonEvents_PressedAfterEventHandler(this.BTSELECT_PressedAfter);
            this.BTSELECT.PressedBefore += new SAPbouiCOM._IButtonEvents_PressedBeforeEventHandler(this.BTSELECT_PressedBefore);
            this.OnCustomInitialize();

        }

        /// <summary>
        /// Initialize form event. Called by framework before form creation.
        /// </summary>
        public override void OnInitializeFormEvents()
        {
        }

        private void OnCustomInitialize()
        {

        }

        internal static void LoadPOList(ref SAPbouiCOM.Form pForm, string strDocEntry)
        {
            int count = strDocEntry.Split(',').Length;
            pForm.Freeze(true);
            SAPbouiCOM.Grid oGrid = (SAPbouiCOM.Grid)pForm.Items.Item("GRID01").Specific;

                string qStr = @"
                                SELECT
                                T1.""DocEntry""    AS ""POEntry"",
                                T1.""LineNum""     AS ""BaseLine"",
                                T0.""DocNum""      AS ""PONumber"",
                                T1.""ItemCode""    AS ""ItemCode"",
                                T1.""Dscription""  AS ""ItemDescription"",
                                T1.""OpenQty"" - IFNULL(G.""IssuedQty"", 0) AS ""OpenQuantity"",
                                T1.""Price""       AS ""UnitPrice"",
                                T1.""Price"" * (T1.""OpenQty"" - IFNULL(G.""IssuedQty"", 0)) AS ""TotalPrice"",
                                0 AS ""GRPOQuantity"",
                                T0.""ObjType""
                            FROM ""OPOR"" T0
                            INNER JOIN ""POR1"" T1 ON T0.""DocEntry"" = T1.""DocEntry""
                            LEFT OUTER JOIN
                            (
                                SELECT
                                    ""U_BASENTRY"",
                                    ""U_BASELINE"",
                                    ""U_ITEMCODE"",
                                    IFNULL(SUM(""U_QUANTITY""), 0) AS ""IssuedQty""
                                FROM ""@FIL_DR_GIT""
                                GROUP BY ""U_BASENTRY"", ""U_BASELINE"", ""U_ITEMCODE""
                            ) G ON G.""U_BASENTRY"" = T1.""DocEntry""
                                AND G.""U_BASELINE"" = T1.""LineNum""
                                AND G.""U_ITEMCODE"" = T1.""ItemCode""
                            WHERE T0.""CANCELED"" = 'N'
                                AND T0.""DocEntry"" IN ({0})
                                AND (T1.""OpenQty"" - IFNULL(G.""IssuedQty"", 0)) > 0
                            ORDER BY T0.""DocNum"", T1.""LineNum"";
                            ";

                oGrid.DataTable.Clear();
                qStr = string.Format(qStr, strDocEntry);
                oGrid.DataTable.ExecuteQuery(qStr);

                if (oGrid.DataTable.IsEmpty)
                {
                    oGrid.DataTable.Clear();
                    Global.GFunc.ShowError("No Item Available");
                    pForm.Freeze(false);
                    return;
                }

            int rowCount = oGrid.DataTable.Rows.Count;
            for (int i = 0; i < rowCount; i++)
            {
                oGrid.Rows.SelectedRows.Add(i);
            }
            oGrid.AutoResizeColumns();
            pForm.Freeze(false);

        }

        private void BTSELECT_PressedBefore(object sboObject, SAPbouiCOM.SBOItemEventArg pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;
            SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item("FIL_FRM_NO_POLIST");
            SAPbouiCOM.Grid oGrid = (SAPbouiCOM.Grid)oForm.Items.Item("GRID01").Specific;

            SAPbouiCOM.SelectedRows selRows = oGrid.Rows.SelectedRows;


            List<string> checkList = new List<string>();

            for (int i = 0; i < selRows.Count; i++)
            {
                int dtRow = selRows.Item(i, SAPbouiCOM.BoOrderType.ot_RowOrder);

                string docEntry = oGrid.DataTable.GetValue("POEntry", dtRow)?.ToString();
                string lineNum  = oGrid.DataTable.GetValue("BaseLine", dtRow)?.ToString();
                var docNum      = oGrid.DataTable.GetValue("PONumber", dtRow)?.ToString();
                var itemCode    = oGrid.DataTable.GetValue("ItemCode", dtRow)?.ToString();
                string key      = docEntry + "-" + lineNum;

                if (checkList.Contains(key))
                {
                    Global.GFunc.ShowError($"Duplicate Rows Found! DocNum: {docNum}, ItemCode: {itemCode}");
                    BubbleEvent = false;
                }

                checkList.Add(key);
            }
        }

        private void BTSELECT_PressedAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            SAPbouiCOM.Form oForm = Application.SBO_Application.Forms.Item("FIL_FRM_NO_POLIST");
            
            SAPbouiCOM.Grid oGrid = (SAPbouiCOM.Grid)oForm.Items.Item("GRID01").Specific;

            SAPbouiCOM.SelectedRows selRows = oGrid.Rows.SelectedRows;

            if (selRows.Count == 0)
            {
                Application.SBO_Application.MessageBox("No rows selected!");
                return;
            }

            var Data = new List<(string DocEntry, string BaseType,int BaseLine, string PONumber, string ItemCode,
                                 string ItemDescription, double OpenQuantity, double UnitPrice, double TotalPrice, double GRPOQuantity)>();


            for (int i = 0; i < selRows.Count; i++)
            {
                int dtRow    = selRows.Item(i, SAPbouiCOM.BoOrderType.ot_RowOrder);
                var DocEntry = oGrid.DataTable.GetValue("POEntry", dtRow)?.ToString();
                var BaseType = oGrid.DataTable.GetValue("ObjType", dtRow)?.ToString();
                int.TryParse(oGrid.DataTable.GetValue("BaseLine", dtRow)?.ToString(), out int BaseLine);
                var PONumber        = oGrid.DataTable.GetValue("PONumber", dtRow)?.ToString() ?? null;
                var ItemCode        = oGrid.DataTable.GetValue("ItemCode", dtRow)?.ToString();
                var ItemDescription = oGrid.DataTable.GetValue("ItemDescription", dtRow)?.ToString();
                double.TryParse(oGrid.DataTable.GetValue("OpenQuantity", dtRow)?.ToString(), out double OpenQuantity);
                double.TryParse(oGrid.DataTable.GetValue("UnitPrice", dtRow)?.ToString(), out double UnitPrice);
                double.TryParse(oGrid.DataTable.GetValue("TotalPrice", dtRow)?.ToString(), out double TotalPrice);
                double.TryParse(oGrid.DataTable.GetValue("GRPOQuantity", dtRow)?.ToString(), out double GRPOQuantity);
                Data.Add((DocEntry, BaseType, BaseLine, PONumber, ItemCode, ItemDescription, OpenQuantity, UnitPrice, TotalPrice, GRPOQuantity));
            }
            oForm.Close();
            Form_UDO_GIT.ItemList(Data);

            //Header Total 
            SAPbouiCOM.Form oForm_Main = Application.SBO_Application.Forms.Item("FIL_FRM_UDO_GIT");
            //oForm_Main.Freeze(true);
            SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm_Main.Items.Item("MTX01").Specific;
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
            SAPbouiCOM.EditText ETTotal = (SAPbouiCOM.EditText)oForm_Main.Items.Item("ETTVALUE").Specific;
            ETTotal.Value = total.ToString();
            //Header Total 
            //oForm_Main.Freeze(false);
        }

    }
}

