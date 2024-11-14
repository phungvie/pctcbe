namespace IERP.Common.Constants
{
    public class RegexConstants
    {
        public static readonly string ShortDate = "^(?<day>[0-3]?[0-9])/(?<month>[0-3]?[0-9])/(?<year>(?:[0-9]{2})?[0-9]{2})$";
        public static readonly string DateTime = "^(?<day>[0-3]?[0-9])/(?<month>[0-3]?[0-9])/(?<year>(?:[0-9]{2})?[0-9]{2}) (?:\\d{2}):(?:\\d{2}):(?:\\d{2})$";
        public static readonly string ISO8061Date = "^(?:\\d{4})-(?:\\d{2})-(?:\\d{2})T(?:\\d{2}):(?:\\d{2}):(?:\\d{2}(?:\\.\\d*)?)(?:(?:-(?:\\d{2}):(?:\\d{2})|Z)?)$";
        public static readonly string FloatingPointNumber = "^[+-]?([0-9]*[.])?[0-9]+$";
        public static readonly string IntegerNumber = "^[+-]?[0-9]+$";
        public static readonly string ValidatePassword = "^(?=.*[a-z])(?=.*[A-Z])(?=.*\\d)(?=.*[#$^+=!*()@%&]).{10,}$";
        public static readonly string ValidateCharacterPassword = "^(?!.*[Vv][Cc][Rr]|.*[Vv][Ii][Nn][Cc][Oo][Mm]|.*[Vv][Ii][Nn][Cc][Oo][Mm][Rr][Ee][Tt][Aa][Ii][Ll]).*$";
        public static readonly string Number = "^\\d+$";
        public static readonly string QuestionPoint = "^([0-9]|1[0-9]|20)$";
    }
}
