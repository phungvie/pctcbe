namespace IERP.Application.Dtos.Common
{
    public class ValidationRuleDto
    {
        public int TableIndex { get; set; }

        public string ColumnName { get; set; }

        public string DataType { get; set; }

        public bool HasCheckDataIsValid { get; set; }

        public string MapToProperyName { get; set; }

        public string ValidateExpression { get; set; }

        public string ValidateErrorMessage { get; set; }
    }
}
