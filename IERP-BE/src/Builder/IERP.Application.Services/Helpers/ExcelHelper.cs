using AngleSharp.Html.Dom;
using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using Syncfusion.Drawing;
using Syncfusion.XlsIO;
using Syncfusion.XlsIO.Implementation;
using System;
using System.Data;
using System.Runtime.Caching;
using IERP.Application.Interfaces.Internal;
using IERP.Common.Constants;
using IERP.Common.DbContexts.Instances;
using IERP.Common.Dependency;
using IERP.Common.EFCore.UnitOfWork;
using IERP.Common.Enums;
using IERP.Common.Exceptions;
using IERP.Common.Extensions;
using IERP.Common.Libraries.MemoryCache;
using IERP.Core.Entities.Common;
using IERP.Services.Implementations.Common;

namespace IERP.Services.Helpers
{
    public static partial class ExcelHelper
    {
        public static void ValidateXlsxFile(IFormFile file)
        {
            string[] contentType = new[] { "application/vnd.ms-excel", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" };
            if (!contentType.Contains(file.ContentType.ToLower()))
            {
                throw new BusinessException("Invalid format file!", AppErrorCode.INVALID_FORMAT_FILE);
            }
        }

        public static void CreateSheet(this IWorkbook workbook, string sheetName, DataTable dataTable, IEnumerable<XlsxWriterColumn> columnMaps, out string dataRange, bool isUsingCaption = true, bool hasComment = false)
        {
            var sheet = workbook.Worksheets.Create(sheetName.ToUpper());
            sheet.EnableSheetCalculations();
            sheet.UsedRangeIncludesFormatting = false;
            int totalRow = dataTable.Rows.Count;
            var rowIndex = 1;

            Dictionary<string, int> columnCells;
            sheet.CreateHeaderRow(columnMaps, rowIndex, out columnCells, isUsingCaption, hasComment);
            var beginDataRow = rowIndex + 1;
            //sheet.CreateName(columnMaps, columnCells, rowIndex + 1, totalRow + rowIndex);
            //var autoSizeColumns = columnMaps.Where(o => o.IsAutoSizeColumn == true).Select(o => o.ColumnName).ToList();
            //var columnForInitData = columnMaps.Where(c => c.HasDataInitialization == true).ToList();
            if (columnMaps.Any())
            {
                foreach (DataRow dr in dataTable.Rows)
                {
                    sheet.CreateDataRow(dr, columnCells, columnMaps, beginDataRow, ref rowIndex);
                }
            }
            var maxColumn = columnMaps.Count();
            dataRange = "";//sheet.Range[2, 1, rowIndex, columnCells.Count()].Address.ToString();
        }

        public static void CreateHeaderRow(
            this IWorksheet workSheet,
            IEnumerable<XlsxWriterColumn> columns,
            int rowIndex,
            out Dictionary<string, int> columnCells,
            bool isUsingCaption = true,
            bool hasComment = false,
            IStyle? cellStyle = null)
        {
            columnCells = new Dictionary<string, int>();
            if (!columns?.Any() ?? true)
                return;

            var columnOrders = columns.OrderBy(o => o.ColumnIndex).ToList();
            int cellIndex = 0;
            foreach (var column in columnOrders)
            {
                cellIndex++;
                var cell = workSheet.Range[rowIndex, cellIndex];
                cell.Value = isUsingCaption ? column.ColumnCaption : column.ColumnName;
                if (hasComment)
                    cell.AddComment().RichText.Text = isUsingCaption ? column.ColumnName : column.ColumnCaption;

                if (column.ColumnWidth == null)
                    cell.AutofitColumns();
                else
                    cell.ColumnWidth = column.ColumnWidth ?? 10;

                if (column.IsHeaderWrapText == true)
                {
                    cell.WrapText = true;
                    cell.AutofitRows();
                }

                if (cellStyle != null)
                {
                    cell.CellStyle = cellStyle;
                }
                else
                {
                    cell.CreateHeaderStyle();
                }
                if (!column.ColumnCaptionColor.IsNullOrWhiteSpace())
                {
                    var rgbColor = column.ColumnCaptionColor.Split(",").Select(x => Int32.Parse(x)).ToArray();
                    cell.CellStyle.Color = Color.FromArgb(rgbColor[0], rgbColor[1], rgbColor[2]);
                }
                columnCells.Add(column.ColumnName, cellIndex);
            };
        }

        public static void CreateDataRow(this IWorksheet sheet, DataRow data, Dictionary<string, int> columnCells, IEnumerable<XlsxWriterColumn> columns, int beginDataRow, ref int rowIndex)
        {
            rowIndex++;
            var configTexts = SingletonDependency<IConfigTextManager>.Instance.GetConfigValueFromCache();
            var configDics = configTexts.GroupBy(o => o.ConfigGroup).ToDictionary(g => g.Key, g => g.OrderBy(x => x.ConfigOrder).ToList());
            List<string> configGroups = configTexts.GroupBy(o => o.ConfigGroup).Select(o => o.Key).Distinct().ToList();
            List<ConfigText> configs = new List<ConfigText>();
            List<ConfigText> dataListConfigs = new List<ConfigText>();
            ConfigText configValue;
            XlsxWriterColumn column;
            var dataColumns = (from dc in data.Table.Columns.Cast<DataColumn>() select dc.ColumnName).ToList();
            foreach (var keyPair in columnCells)
            {
                var cell = sheet.Range[rowIndex, keyPair.Value];
                cell.CreateDefaultStyle();
                column = columns.FirstOrDefault(o => o.ColumnName == keyPair.Key);
                if (column == null)
                    continue;

                if (column.IsRowIndex == true)
                    cell.Value2 = $"{(rowIndex - 1)}";
                else if (!column.DataPropertyName.IsNullOrWhiteSpace() && dataColumns.Any(clnName => clnName == column.DataPropertyName))
                {
                    object value = data[column.DataPropertyName];
                    if (column.IsDataConfigText == true)
                    {
                        configDics.TryGetValue(column.ConfigTextGroup, out configs);
                        configValue = configs?.FirstOrDefault(o => o.ConfigGroup == column.ConfigTextGroup && o.ConfigValue == value?.ToString());
                        cell.Text = configValue?.DisplayText;
                    }
                    else if (column.ColumnDataType == "String")
                    {
                        if (value.ToString().IsNullOrWhiteSpace())
                            cell.Value = string.Empty;
                        else
                            cell.Value = $"'{value}";
                    }
                    else
                    {
                        cell.Value2 = value;
                    }
                }
                //if (!column.NumberFormat.IsNullOrWhiteSpace())
                //    cell.NumberFormat = column.NumberFormat;

                if (column.IsWrapText == true)
                {
                    cell.WrapText = true;
                    cell.AutofitRows();
                }

                if (column.IsDataList == true)
                {
                    if (!column.DataListConfigTextGroup.IsNullOrWhiteSpace())
                    {
                        IDataValidation validation = cell.DataValidation;
                        configDics.TryGetValue(column.DataListConfigTextGroup, out dataListConfigs);
                        validation.ListOfValues = dataListConfigs?.Where(x => x.ConfigOrder > 0).Select(x => x.DisplayText).ToArray();
                    }
                    else if (!column.DataListFromFomular.IsNullOrWhiteSpace())
                    {
                        IDataValidation validation = cell.DataValidation;
                        validation.ListOfValues = new string[] { };
                        validation.FirstFormula = column.DataListFromFomular;
                    }
                }

                if (column.HorizontalAlignment == "Center")
                    cell.CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
                else if (column.HorizontalAlignment == "Left")
                    cell.CellStyle.HorizontalAlignment = ExcelHAlign.HAlignLeft;
                else if (column.HorizontalAlignment == "Right")
                    cell.CellStyle.HorizontalAlignment = ExcelHAlign.HAlignRight;

                if (columnCells.TryGetValue("InputParamMethod", out int refColumnIndex))
                {
                    var refColumnName = RangeImpl.GetColumnName(refColumnIndex);
                    var conditionalFormat = cell.ConditionalFormats.AddCondition();
                    conditionalFormat.FormatType = ExcelCFType.Formula;
                    conditionalFormat.NumberFormat = "#,##0.00%";
                    var fomularStr = @"FIND(""%"", " + $"$A$1)";
                    conditionalFormat.FirstFormula = fomularStr;
                }
                else if (column.ColumnCaption.StartsWith("%"))
                {
                    var refColumnName = RangeImpl.GetColumnName(keyPair.Value);
                    var conditionalFormat = cell.ConditionalFormats.AddCondition();
                    conditionalFormat.FormatType = ExcelCFType.Formula;
                    conditionalFormat.NumberFormat = "#,##0.00%";
                    var fomularStr = @"FIND(""%"", " + $"${refColumnName}$1)";
                    conditionalFormat.FirstFormula = fomularStr;
                }
                else if (!column.NumberFormat.IsNullOrWhiteSpace())
                {
                    cell.NumberFormat = column.NumberFormat;
                }
            }
        }

        private static bool IsNumber(this object value)
        {
            return value is sbyte
                    || value is byte
                    || value is short
                    || value is ushort
                    || value is int
                    || value is uint
                    || value is long
                    || value is ulong
                    || value is float
                    || value is double
                    || value is decimal;
        }

        public static void CreateDefaultStyle(this IRange range)
        {
            range.CellStyle.Borders[ExcelBordersIndex.EdgeLeft].LineStyle = ExcelLineStyle.Thin;
            range.CellStyle.Borders[ExcelBordersIndex.EdgeRight].LineStyle = ExcelLineStyle.Thin;
            range.CellStyle.Borders[ExcelBordersIndex.EdgeBottom].LineStyle = ExcelLineStyle.Thin;
            range.CellStyle.Borders[ExcelBordersIndex.EdgeTop].LineStyle = ExcelLineStyle.Thin;
        }

        public static void CreateNumberStyle(this IRange range)
        {
            range.CellStyle.Borders[ExcelBordersIndex.EdgeLeft].LineStyle = ExcelLineStyle.Thin;
            range.CellStyle.Borders[ExcelBordersIndex.EdgeRight].LineStyle = ExcelLineStyle.Thin;
            range.CellStyle.Borders[ExcelBordersIndex.EdgeBottom].LineStyle = ExcelLineStyle.Thin;
            range.CellStyle.Borders[ExcelBordersIndex.EdgeTop].LineStyle = ExcelLineStyle.Thin;
            range.NumberFormat = "###,##";
        }

        public static void CreateHeaderStyle(this IRange range)
        {
            range.CellStyle.Borders[ExcelBordersIndex.EdgeLeft].LineStyle = ExcelLineStyle.Thin;
            range.CellStyle.Borders[ExcelBordersIndex.EdgeRight].LineStyle = ExcelLineStyle.Thin;
            range.CellStyle.Borders[ExcelBordersIndex.EdgeBottom].LineStyle = ExcelLineStyle.Thin;
            range.CellStyle.Borders[ExcelBordersIndex.EdgeTop].LineStyle = ExcelLineStyle.Thin;
            range.CellStyle.Color = Color.FromArgb(189, 215, 238);
            range.CellStyle.Font.Color = ExcelKnownColors.Black;
            range.CellStyle.Font.Bold = true;
            range.CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
            range.CellStyle.VerticalAlignment = ExcelVAlign.VAlignCenter;
        }

        public static void CreateDateFormatStyle(this IRange range)
        {
            range.CellStyle.Borders[ExcelBordersIndex.EdgeLeft].LineStyle = ExcelLineStyle.Thin;
            range.CellStyle.Borders[ExcelBordersIndex.EdgeRight].LineStyle = ExcelLineStyle.Thin;
            range.CellStyle.Borders[ExcelBordersIndex.EdgeBottom].LineStyle = ExcelLineStyle.Thin;
            range.CellStyle.Borders[ExcelBordersIndex.EdgeTop].LineStyle = ExcelLineStyle.Thin;
            range.CellStyle.NumberFormat = "dd/MM/yyyy";
        }

        public static void CreateTimeFormatStyle(this IRange range)
        {
            range.CellStyle.Borders[ExcelBordersIndex.EdgeLeft].LineStyle = ExcelLineStyle.Thin;
            range.CellStyle.Borders[ExcelBordersIndex.EdgeRight].LineStyle = ExcelLineStyle.Thin;
            range.CellStyle.Borders[ExcelBordersIndex.EdgeBottom].LineStyle = ExcelLineStyle.Thin;
            range.CellStyle.Borders[ExcelBordersIndex.EdgeTop].LineStyle = ExcelLineStyle.Thin;
            range.CellStyle.NumberFormat = "HH:mm";
        }

        public static Type GetColumnDataType(string xlsxDataType)
        {
            switch (xlsxDataType)
            {
                case "Date":
                case "Time":
                case "DateTime":
                    return typeof(DateTime);
                case "Integer":
                    return typeof(int);
                case "Float":
                    return typeof(double);
                case "Text":
                    return typeof(string);
                default:
                    return typeof(string);
            }
        }
    }
}
