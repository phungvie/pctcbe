using System.Data;
using System.Linq.Dynamic.Core;
using System.Linq.Expressions;
using IERP.Application.Dtos.Common;
using IERP.Common.Extensions;
using IERP.Core.Entities.Common;

namespace IERP.Services.Helpers
{
    public static class ValidationDataHelper
    {
        public static readonly string VietNamUniCode = "áàạảãâấầậẩẫăắằặẳẵÁÀẠẢÃÂẤẦẬẨẪĂẮẰẶẲẴéèẹẻẽêếềệểễÉÈẸẺẼÊẾỀỆỂỄóòọỏõôốồộổỗơớờợởỡÓÒỌỎÕÔỐỒỘỔỖƠỚỜỢỞỠúùụủũưứừựửữÚÙỤỦŨƯỨỪỰỬỮíìịỉĩÍÌỊỈĨđĐýỳỵỷỹÝỲỴỶỸ";

        public static IEnumerable<string> ValidationData<TEntity>(List<TEntity> data, DataSet validateDataSet, IEnumerable<ValidationRuleDto> columns)
        {
            Func<string, bool> CheckUnicodeFunc = (str) =>
            {
                if (string.IsNullOrWhiteSpace(str))
                    return false;

                var byteArr = VietNamUniCode.ToCharArray();
                foreach (var ch in str)
                {
                    if (byteArr.Contains(ch))
                        return true;
                }
                return false;
            };
            Func<string, bool> CheckContainsWhiteSpace = (str) =>
            {
                if (str != null && str.Contains(' '))
                    return true;

                return false;
            };
            Expression<Func<string, bool>> CheckUnicodeFuncExpression = str => CheckUnicodeFunc(str);
            Expression<Func<string, bool>> CheckContainsWhiteSpaceExpression = str => CheckContainsWhiteSpace(str);

            var typeOfEntity = typeof(TEntity);
            var props = typeOfEntity.GetProperties();
            var errors = new List<string>();
            var dataCount = data.Count();
            var checkValidProps = columns.Where(x => x.HasCheckDataIsValid == true).ToList();
            if (checkValidProps.Any())
            {
                var validateGroup = checkValidProps.GroupBy(x => x.TableIndex).ToDictionary(g => g.Key, g => g.ToList());
                foreach (var group in validateGroup)
                {
                    var dtValidation = validateDataSet.Tables[group.Key];
                    var dymcSelectProps = string.Join(", ", group.Value.Select(x => x.MapToProperyName));
                    var whereClause = string.Join(" AND ", group.Value.Select(x => x.MapToProperyName).Select(propName => $"!string.IsNullOrWhiteSpace({propName}.ToString())").ToArray());
                    var dataSource = dtValidation.AsEnumerable()
                                                 .AsQueryable()
                                                 .Select($"(new({dymcSelectProps})).ToString()")
                                                 .Distinct()
                                                 .ToDynamicList();

                    var dataNeedValidation = data.AsQueryable()
                                                 .Where(whereClause, CheckUnicodeFuncExpression, CheckContainsWhiteSpaceExpression)
                                                 .Select($"(new({dymcSelectProps})).ToString()")
                                                 .Distinct()
                                                 .ToDynamicList();

                    var errorData = dataNeedValidation.Except(dataSource).ToArray();
                    if (errorData.Any())
                    {
                        string objError = string.Join(", ", errorData);
                        group.Value.All(prop =>
                        {
                            var currentStr = $"{prop.MapToProperyName} =";
                            var replaceStr = $"{prop.ColumnName} =";
                            objError = objError.Replace(currentStr, replaceStr);
                            return true;
                        });
                        errors.Add(string.Format("Không tồn tại {0} trong dữ liệu nguồn.", objError));
                    }
                }
            }
            var validateColumns = columns.Where(x => !x.ValidateExpression.IsNullOrWhiteSpace()).ToArray();
            foreach (var column in validateColumns)
            {
                bool isError = data.AsQueryable().Where(column.ValidateExpression, CheckUnicodeFuncExpression, CheckContainsWhiteSpaceExpression).Count() < dataCount;
                if (isError)
                    errors.Add(column.ValidateErrorMessage);
            }
            return errors;
        }

        public static void SetPropertyData<TEntity>(List<TEntity> data, DataSet validateDataSet, List<XlsxReaderSetProperty> setDataColumns)
        {
            if (!setDataColumns.Any())
                return;

            var validateGroup = setDataColumns.GroupBy(x => x.ValidationDTIndex).ToDictionary(g => g.Key, g => g.ToList());
            foreach (var group in validateGroup)
            {
                var dtSource = validateDataSet.Tables[group.Key];
                foreach (var column in group.Value)
                {
                    var whereClause = column.DTWhereClause;
                    var whereProps = column.DTWhereClause.GetSubsInDelimiters();
                    var selectColumns = whereProps.Select(x => x.Item2).ToList();
                    selectColumns.Add(column.FromProperyName);
                    foreach (var item in data)
                    {
                        var whereItemClause = column.DTWhereClause;
                        foreach (var (propFullName, propName) in whereProps)
                        {
                            var prop = typeof(TEntity).GetProperty(propName);
                            whereItemClause = whereClause.Replace(propFullName, prop.GetValue(item).ToString());
                        }
                        DataRow dr = dtSource.Select(whereItemClause).FirstOrDefault();
                        if (dr != null)
                        {
                            var setProp = typeof(TEntity).GetProperty(column.ToProperyName);
                            var obj = dr[column.FromProperyName];
                            setProp.SetValue(item, obj);
                        }
                    }
                }
            }
        }

        public static IEnumerable<string> ValidationData(DataTable data, DataSet validateDataSet, IEnumerable<ValidationRuleDto> columns)
        {
            Func<string, bool> CheckUnicodeFunc = (str) =>
            {
                if (string.IsNullOrWhiteSpace(str))
                    return false;

                var byteArr = VietNamUniCode.ToCharArray();
                foreach (var ch in str)
                {
                    if (byteArr.Contains(ch))
                        return true;
                }
                return false;
            };
            Func<string, bool> CheckContainsWhiteSpace = (str) =>
            {
                if (str != null && str.Contains(' '))
                    return true;

                return false;
            };
            Expression<Func<string, bool>> CheckUnicodeFuncExpression = str => CheckUnicodeFunc(str);
            Expression<Func<string, bool>> CheckContainsWhiteSpaceExpression = str => CheckContainsWhiteSpace(str);

            var sourceDataQuery = data.AsEnumerable().AsQueryable();
            var errors = new List<string>();
            var dataCount = data.Rows.Count;
            var checkValidProps = columns.Where(x => x.HasCheckDataIsValid == true).ToList();
            if (checkValidProps.Any())
            {
                var validateGroup = checkValidProps.GroupBy(x => x.TableIndex).ToDictionary(g => g.Key, g => g.ToList());
                foreach (var group in validateGroup)
                {
                    var validateDataQuery = validateDataSet.Tables[group.Key].AsEnumerable().AsQueryable();
                    var dymcSelectProps = string.Join(", ", group.Value.Select(x => x.MapToProperyName));
                    var whereClause = string.Join(" AND ", group.Value.Select(x => x.MapToProperyName).Select(propName => $"!string.IsNullOrWhiteSpace({propName}.ToString())").ToArray());

                    var dataSource = validateDataQuery.Select($"(new({dymcSelectProps})).ToString()").Distinct().ToDynamicList();
                    var dataNeedValidation = sourceDataQuery.Where(whereClause, CheckUnicodeFuncExpression, CheckContainsWhiteSpaceExpression)
                                                            .Select($"(new({dymcSelectProps})).ToString()")
                                                            .Distinct()
                                                            .ToDynamicList();
                    var errorData = dataNeedValidation.Except(dataSource).ToArray();
                    if (errorData.Any())
                    {
                        string objError = string.Join(", ", errorData);

                        // Thay thế tên thuộc tính bằng tên cột tương ứng
                        group.Value.All(prop =>
                        {
                            var currentStr = $"{prop.MapToProperyName} =";
                            var replaceStr = $"{prop.ColumnName} =";
                            objError = objError.Replace(currentStr, replaceStr);
                            return true;
                        });

                        // Log để kiểm tra chuỗi objError sau khi thay thế
                        Console.WriteLine("After Replace: " + objError);

                        // Kiểm tra nếu objError chứa LocationTK1 hoặc ContractNoTK1
                        if (group.Value.Any(prop => prop.MapToProperyName == "LocationTK1" && objError.Contains(prop.ColumnName )))
                        {
                            errors.Add($"Không tồn tại {objError} trong TK02.Tái ký - Kế hoạch.");
                        }
                        else if (group.Value.Any(prop => prop.MapToProperyName == "ContractNoTK1" && objError.Contains(prop.ColumnName)))
                        {
                            errors.Add($"Không tồn tại {objError} trong TK02.Tái ký - Kế hoạch.");
                        }
                        else
                        {
                            // Xử lý chung cho các cột khác
                            errors.Add($"Không tồn tại {objError} trong dữ liệu nguồn.");
                        }
                    }
                }
            }
            var validateColumns = columns.Where(x => !x.ValidateExpression.IsNullOrWhiteSpace()).ToArray();
            foreach (var column in validateColumns)
            {
                var selectClause = column.DataType switch
                {
                    "Integer" => $"new(Convert.ToInt32({column.MapToProperyName}) as {column.MapToProperyName})",
                    "Interger" => $"new(Convert.ToInt32({column.MapToProperyName}) as {column.MapToProperyName})",
                    "Numberic" => $"new(Convert.ToDouble({column.MapToProperyName}) as {column.MapToProperyName})",
                    "numberic" => $"new(Convert.ToDouble({column.MapToProperyName}) as {column.MapToProperyName})",
                    "Float" => $"new(Convert.ToDouble({column.MapToProperyName}) as {column.MapToProperyName})",
                    "float" => $"new(Convert.ToDouble({column.MapToProperyName}) as {column.MapToProperyName})",
                    "bool" => $"new(Convert.ToBoolean({column.MapToProperyName}) as {column.MapToProperyName})",
                    "Boolean" => $"new(Convert.ToBoolean({column.MapToProperyName}) as {column.MapToProperyName})",
                    _ => $"new(Convert.ToString({column.MapToProperyName}) as {column.MapToProperyName})",
                };
                var passItemCount = sourceDataQuery.Select(selectClause)
                                                   .Where(column.ValidateExpression, CheckUnicodeFuncExpression, CheckContainsWhiteSpaceExpression)
                                                   .Count();
                if (passItemCount < dataCount)
                    errors.Add(column.ValidateErrorMessage);
            }
            return errors;
        }

        public static void SetPropertyData(DataTable data, DataSet validateDataSet, List<XlsxReaderSetProperty> setDataColumns)
        {
            if (!setDataColumns.Any())
                return;

            var validateGroup = setDataColumns.GroupBy(x => x.ValidationDTIndex).ToDictionary(g => g.Key, g => g.ToList());
            foreach (var group in validateGroup)
            {
                var dtSource = validateDataSet.Tables[group.Key];
                foreach (var column in group.Value)
                {
                    var whereClause = column.DTWhereClause;
                    var whereProps = column.DTWhereClause.GetSubsInDelimiters();
                    var selectColumns = whereProps.Select(x => x.Item2).ToList();
                    selectColumns.Add(column.FromProperyName);
                    foreach (DataRow item in data.Rows)
                    {
                        var whereItemClause = column.DTWhereClause;
                        foreach (var (propFullName, propName) in whereProps)
                        {
                            var drValue = item[propName];
                            whereItemClause = whereClause.Replace(propFullName, drValue.ToString());
                        }
                        DataRow dr = dtSource.Select(whereItemClause).FirstOrDefault();
                        if (dr != null)
                        {
                            item[column.ToProperyName] = dr[column.FromProperyName];
                        }
                    }
                }
            }
        }
    }
}
