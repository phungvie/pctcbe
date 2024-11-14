namespace IERP.Application.Dtos.Shared
{
    public class ColumnViewerDto
    {
        public string ColumnName { get; set; }

        public string ColumnCaption { get; set; }

        public string DataType { get; set; }

        public string NumberFormat { get; set; }

        public int ColumnWidth { get; set; }

        public string ConfigTextGroup { get; set; }

        public bool IsVisible { get; set; } = true;
    }
}
