using IERP.Application.Dtos.Shared;
using IERP.Application.Interfaces.Common;
using IERP.Common.Dependency;
using IERP.Common.Extensions;

namespace IERP.Services.Helpers
{
    public static class CommonHelper
    {
        public static DictionaryItemDto ToDictionaryItemDto<T>(this string value)
            => ToDictionaryItemDto(value, typeof(T).Name);

        public static DictionaryItemDto ToDictionaryItemDto(this string value, string groupName)
        {
            return value == null ? null : ScopeDependency<IMenoryCacheManager>.Instance.GetDictionaryItemDto(groupName, value);
        }

        public static string ReplaceErrorMessage(this string msgError, Dictionary<string, string> replaceParams)
        {
            msgError = msgError.Replace("Can't convert", "Không thể chuyển đổi");
            msgError = msgError.Replace("Could not convert", "Không thể chuyển đổi");
            msgError = msgError.Replace("to Interger", "sang kiểu DL dạng số nguyên");
            msgError = msgError.Replace("to interger", "sang kiểu DL dạng số nguyên");
            msgError = msgError.Replace("to Double", "sang kiểu DL dạng số thập phân");
            msgError = msgError.Replace("to double", "sang kiểu DL dạng số thập phân");
            msgError = msgError.Replace("to Date", "sang kiểu DL ngày tháng năm");
            msgError = msgError.Replace("to date", "sang kiểu DL ngày tháng năm");
            msgError = msgError.Replace("string", "chuỗi");
            msgError = msgError.Replace("Interger", "số nguyên");
            msgError = msgError.Replace("interger", "số nguyên");
            msgError = msgError.Replace("Double", "số thập phân");
            msgError = msgError.Replace("double", "số thập phân");
            msgError = msgError.Replace(" Date", "ngày tháng");
            msgError = msgError.Replace(" date", "ngày tháng");
            msgError = msgError.Replace("line", "dòng");
            msgError = msgError.Replace("Path", "Đường dẫn");
            msgError = msgError.Replace("position", "vị trí");
            msgError = msgError.Replace("The format of the column: ", "Định dạng của cột: ");
            msgError = msgError.Replace("with value ", "có giá trị ");
            msgError = msgError.Replace("is incorrect. ", "không đúng định dạng. ");
            msgError = msgError.Replace("Please provide the correct format as ", "Vui lòng điền đúng định dạng là ");
            replaceParams.All(x =>
            {
                msgError = msgError.Replace($"[[{x.Value}]]", x.Key);
                msgError = msgError.Replace($"{x.Value}", x.Key);
                return true;
            });
            return msgError;
        }

        public static bool IsNullOrMatchEnumValue(Type typeOfEnum, string? value)
        {
            if (value.IsNullOrWhiteSpace())
                return true;

            var enumStrValues = Enum.GetNames(typeOfEnum);
            return enumStrValues.Contains(value);
        }
    }
}
