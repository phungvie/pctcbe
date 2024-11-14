using ClosedXML.Excel;
using Syncfusion.XlsIO.Implementation;
using Syncfusion.XlsIO;
using System.Data;
using IERP.Application.Interfaces.Internal;
using IERP.Common.Dependency;
using IERP.Common.Extensions;
using IERP.Core.Entities.Common;

namespace IERP.Services.Helpers
{
    public static partial class ExcelHelper
    {
        public static void CreateSheet(this IXLWorkbook workbook, string sheetName, DataTable dataTable, DataSet dataSet, IEnumerable<XlsxWriterColumn> columnMaps, out string dataRange, bool isUsingCaption = true, bool hasComment = false)
        {
            var sheet = workbook.Worksheets.Add(sheetName.ToUpper());
            sheet.RecalculateAllFormulas();
            int totalRow = dataTable.Rows.Count;
            var rowIndex = 1;

            Dictionary<string, int> columnCells;
            sheet.CreateHeaderRow(columnMaps, rowIndex, out columnCells, isUsingCaption, hasComment);
            var beginDataRow = rowIndex + 1;
            if (columnMaps.Any())
            {
                foreach (DataRow dr in dataTable.Rows)
                {
                    sheet.CreateDataRow(dr, columnCells, columnMaps, beginDataRow, ref rowIndex);
                }
                sheet.CreateHiddenSheetData(workbook, dataSet, columnMaps, columnCells, totalRow);
            }
            dataRange = sheet.Range(2, 1, rowIndex, columnCells.Count()).RangeAddress.ToString();
        }

        public static void CreateHeaderRow(this IXLWorksheet workSheet, IEnumerable<XlsxWriterColumn> columns, int rowIndex, out Dictionary<string, int> columnCells, bool isUsingCaption = true, bool hasComment = false)
        {
            columnCells = new Dictionary<string, int>();
            if (!columns?.Any() ?? true)
                return;


            var columnOrders = columns.OrderBy(o => o.ColumnIndex).ToList();
            int cellIndex = 0;
            foreach (var column in columnOrders)
            {
                cellIndex++;
                var cell = workSheet.Cell(rowIndex, cellIndex);
                cell.Value = isUsingCaption ? column.ColumnCaption : column.ColumnName;
                if (hasComment)
                {
                    var comment = cell.CreateComment();
                    comment.AddText(isUsingCaption ? column.ColumnName : column.ColumnCaption);
                }
                if (column.ColumnWidth == null)
                    cell.WorksheetColumn().AdjustToContents();
                else
                    cell.WorksheetColumn().Width = column.ColumnWidth ?? 10;

                if (column.IsHeaderWrapText == true)
                {
                    cell.Style.Alignment.WrapText = true;
                    cell.WorksheetRow().AdjustToContents();
                }
                columnCells.Add(column.ColumnName, cellIndex);
            };
            workSheet.Range(1, 1, rowIndex, cellIndex).CreateHeaderStyle();
            foreach(var column in columnOrders)
            {
                if(column.IsStyleRequired.HasValue && (bool)column.IsStyleRequired)
                {
                    workSheet.Range(1, column.ColumnIndex, rowIndex, column.ColumnIndex).CreateHeaderRequiredStyle();
                }
            }
            workSheet.Row(1).AdjustToContents();
            workSheet.Row(1).ClearHeight();
        }

        public static void CreateHeaderStyle(this IXLRange range)
        {
            range.Style.Border.TopBorder = XLBorderStyleValues.Thin;
            range.Style.Border.LeftBorder = XLBorderStyleValues.Thin;
            range.Style.Border.RightBorder = XLBorderStyleValues.Thin;
            range.Style.Border.BottomBorder = XLBorderStyleValues.Thin;
            range.Style.Fill.BackgroundColor = XLColor.FromArgb(189, 215, 238);
            range.Style.Font.FontColor = XLColor.Black;
            range.Style.Font.Bold = true;
            range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            range.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            range.Style.Alignment.WrapText = true;
        }

        public static void CreateHeaderRequiredStyle(this IXLRange range)
        {
            range.Style.Border.TopBorder = XLBorderStyleValues.Thin;
            range.Style.Border.LeftBorder = XLBorderStyleValues.Thin;
            range.Style.Border.RightBorder = XLBorderStyleValues.Thin;
            range.Style.Border.BottomBorder = XLBorderStyleValues.Thin;
            range.Style.Fill.BackgroundColor = XLColor.FromArgb(255, 255, 0);
            range.Style.Font.FontColor = XLColor.Black;
            range.Style.Font.Bold = true;
            range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            range.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            range.Style.Alignment.WrapText = true;
        }

        public static void CreateDefaultStyle(this IXLCell range)
        {
            range.Style.Border.TopBorder = XLBorderStyleValues.Thin;
            range.Style.Border.LeftBorder = XLBorderStyleValues.Thin;
            range.Style.Border.RightBorder = XLBorderStyleValues.Thin;
            range.Style.Border.BottomBorder = XLBorderStyleValues.Thin;
        }

        public static void CreateDataRow(this IXLWorksheet sheet, DataRow data, Dictionary<string, int> columnCells, IEnumerable<XlsxWriterColumn> columns, int beginDataRow, ref int rowIndex)
        {
            rowIndex++;
            var configTexts = SingletonDependency<IConfigTextManager>.Instance.GetConfigValueFromCache();
            var configDics = configTexts.GroupBy(o => o.ConfigGroup).ToDictionary(g => g.Key, g => g.OrderBy(x => x.ConfigOrder).ToList());
            List<string> configGroups = configTexts.GroupBy(o => o.ConfigGroup).Select(o => o.Key).Distinct().ToList();
            List<ConfigText> configs = new List<ConfigText>();
            List<ConfigText> dataListConfigs = new List<ConfigText>();
            ConfigText configValue;
            XlsxWriterColumn column;
            foreach (var keyPair in columnCells)
            {
                var cell = sheet.Cell(rowIndex, keyPair.Value);
                cell.CreateDefaultStyle();
                column = columns.FirstOrDefault(o => o.ColumnName == keyPair.Key);
                if (column == null)
                    continue;

                if (column.IsRowIndex == true)
                    cell.Value = $"{(rowIndex - 1)}";
                else if (!column.DataPropertyName.IsNullOrWhiteSpace())
                {
                    object value = data[column.DataPropertyName];
                    if (column.IsDataConfigText == true)
                    {
                        configDics.TryGetValue(column.ConfigTextGroup, out configs);
                        configValue = configs?.FirstOrDefault(o => o.ConfigGroup == column.ConfigTextGroup && o.ConfigValue == value?.ToString());
                        cell.Value = configValue?.DisplayText;
                    }
                    else if (column.ColumnDataType == "String")
                    {
                        cell.Value = $"'{value}";
                    }
                    else
                    {
                        cell.Value = XLCellValue.FromObject(value);
                    }
                }
                if (column.IsWrapText == true)
                {
                    cell.Style.Alignment.WrapText = true;
                    cell.WorksheetRow().AdjustToContents();
                }

                if (column.IsDataList == true && !String.IsNullOrWhiteSpace(column.DataListConfigTextGroup))
                {
                    configDics.TryGetValue(column.DataListConfigTextGroup, out dataListConfigs);
                    var options = dataListConfigs?.Where(x => x.ConfigOrder > 0).Select(x => x.DisplayText).ToArray();
                    var validOptions = $"\"{string.Join(",", options)}\"";
                    var validation = cell.CreateDataValidation();
                    validation.List(validOptions);
                }
                // if (column.IsDataList == true && 
                //     String.IsNullOrWhiteSpace(column.DataListConfigTextGroup) &&
                //     column?.DataListIndex > 0)
                // {
                //     // string columnName = column.ColumnName;
                //     // int countRowData;
                //     // string columnLetter;
                //     // sheet.CreateHiddenColumn(dataSet, columnName, (int)column?.DataListIndex, columnCells.Count(), ref initHiddenColumn, out countRowData, out columnLetter);

                //     // var validOptions = String.Format("={0}:{1}", columnLetter + "1", columnLetter + countRowData.ToString());
                //     // var validation = cell.CreateDataValidation();
                //     // validation.List(validOptions);
                // }
                if (column.HorizontalAlignment == "Center")
                    cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                else if (column.HorizontalAlignment == "Left")
                    cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                else if (column.HorizontalAlignment == "Right")
                    cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;

                if (columnCells.TryGetValue("InputParamMethod", out int refColumnIndex))
                {
                    string refColumnName = sheet.CellsUsed().FirstOrDefault(x => x.Address.ColumnNumber == refColumnIndex)?.Address?.ColumnLetter;
                    if (!refColumnName.IsNullOrWhiteSpace())
                    {
                        var fomularStr = @"=FIND(""%"", " + $"${refColumnName}{rowIndex})";
                        cell.AddConditionalFormat().WhenIsTrue(fomularStr).NumberFormat.Format = "#,##0.00%";
                    }
                }
                else if (column.ColumnCaption.StartsWith("%"))
                {
                    var refColumnName = RangeImpl.GetColumnName(keyPair.Value);
                    var fomularStr = @"=FIND(""%"", " + $"${refColumnName}${1})";
                    cell.AddConditionalFormat().WhenIsTrue(fomularStr).NumberFormat.Format = "#,##0.00%";
                }
                else if (!column.NumberFormat.IsNullOrWhiteSpace())
                {
                    cell.Style.NumberFormat.Format = column.NumberFormat;
                }
            }
        }

        // private static void CreateHiddenColumn(this IXLWorksheet sheet, DataSet dataSet, string columnName, int dataListIndex, int countColumn, ref bool initHiddenColumn, out int countRowData, out string columnLetter)
        // {
        //     List<string> options = dataSet.Tables[dataListIndex].AsEnumerable().Select(m => m.Field<string>(columnName)).Distinct().ToList();
        //     int columnIndex = countColumn + dataListIndex;
        //     if(initHiddenColumn)
        //     {
        //         int rowIndex = 1;
        //         foreach(var item in options)
        //         {
        //             sheet.Cell(rowIndex, columnIndex).Value = item;
        //             rowIndex++;
        //         }
        //         sheet.Column(columnIndex).Hide();
        //     }
        //     columnLetter = sheet.Column(columnIndex).ColumnLetter();
        //     countRowData = options.Count();
        // }

        private static void CreateHiddenSheetData(this IXLWorksheet sheet, IXLWorkbook workbook, DataSet dataSet, IEnumerable<XlsxWriterColumn> columns, Dictionary<string, int> columnCells, int countRowData)
        {
            countRowData = countRowData + 1;
            var columnDynamicDataList = columns.Where(m => 
                m.IsDataList == true &&
                String.IsNullOrWhiteSpace(m.DataListConfigTextGroup) &&
                m?.DataListIndex > 0);
            foreach(var column in columnDynamicDataList)
            {
                var sheetData = workbook.Worksheets.Add(column.ColumnName.ToUpper()).Hide();
                sheetData.RecalculateAllFormulas();

                // int columnIndex = columns.Count() + (int)column.DataListIndex;
                string columnName = column.ColumnName;
                List<string> options = dataSet.Tables[(int)column.DataListIndex].AsEnumerable().Select(m => m.Field<string>(columnName)).Distinct().ToList();
                int rowIndex = 1;
                foreach(var item in options)
                {
                    sheetData.Cell(rowIndex, 1).Value = item;
                    rowIndex++;
                }
                
                if(countRowData > 1)
                {
                    var validOptions = String.Format("={0}!$A$1:$A${1}", column.ColumnName.ToUpper(), options.Count().ToString());
                    var columnValidationIndex = columnCells.First(m => m.Key == columnName).Value;
                    var columnValidationLetter = sheet.Column(columnValidationIndex).ColumnLetter();
                    var ranges = String.Format("{0}:{1}", columnValidationLetter + "2", columnValidationLetter + countRowData.ToString());
                    var validation = sheet.Ranges(ranges).CreateDataValidation();
                    validation.List(validOptions, true);
                }
            }
        }
    }
}
