using System.Data;
using IERP.Common.Extensions;
using IERP.Core.Entities.Common;

namespace IERP.Services.Helpers
{
    public class DataTableHelper
    {
        public static DataTable CreateDataTable(IEnumerable<XlsxReaderColumn> columns)
        {
            DataTable dt = new DataTable();
            columns.All(column =>
            {
                switch (column.DataType)
                {
                    case "Interger":
                        dt.Columns.Add(column.MapToProperyName, typeof(int));
                        break;
                    case "Float":
                        dt.Columns.Add(column.MapToProperyName, typeof(float));
                        break;
                    case "String":
                        dt.Columns.Add(column.MapToProperyName, typeof(string));
                        break;
                    case "DateTime":
                        dt.Columns.Add(column.MapToProperyName, typeof(DateTime));
                        break;
                    default:
                        throw new Exception("Upsupport Import DataType");
                }
                return true;
            });
            return dt;
        }

        public static DataTable FakeDataOfSheet(IEnumerable<XlsxWriterColumn> xlsxWriterColumns, int fakeRowNumber = 5)
        {
            DataTable dataTable = new DataTable();
            xlsxWriterColumns.ForEach(x =>
            {
                dataTable.Columns.Add(x.ColumnName, ExcelHelper.GetColumnDataType(x.ColumnDataType));
            });
            for (int i = 0; i < 5; i++)
                dataTable.Rows.Add();

            return dataTable;
        }
    }
}
