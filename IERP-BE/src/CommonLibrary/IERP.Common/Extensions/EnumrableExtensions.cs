using System.Data;

namespace IERP.Common.Extensions
{
    public static class EnumrableExtensions
    {
        public static TResult[] ConvertArray<TSource, TResult>(this IEnumerable<TSource> items, Func<TSource, TResult> toResult)
        {
            return items == null ? EmptyArray<TResult>.Instance : items.Select(toResult).ToArray();
        }

        public static DataTable ToDataTableIds(this IEnumerable<int> entity)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add(new DataColumn("Id", typeof(int)));
            entity?.Distinct()?.All(objectId =>
            {
                if (objectId == 0)
                    return true;

                DataRow dr = dt.NewRow();
                dr["Id"] = objectId;
                dt.Rows.Add(dr);
                return true;
            });
            return dt;
        }

        public static DataTable ToDataTableIds(this IEnumerable<Guid> entity)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add(new DataColumn("Id", typeof(Guid)));
            entity?.Distinct()?.All(objectId =>
            {
                if (objectId == Guid.Empty)
                    return true;

                DataRow dr = dt.NewRow();
                dr["Id"] = objectId;
                dt.Rows.Add(dr);
                return true;
            });
            return dt;
        }

        public static DataTable ToDataTableIds(this IEnumerable<Guid?> entity)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add(new DataColumn("Id", typeof(Guid)));
            entity?.Distinct()?.All(objectId =>
            {
                if (objectId == null || objectId == Guid.Empty)
                    return true;

                DataRow dr = dt.NewRow();
                dr["Id"] = objectId;
                dt.Rows.Add(dr);
                return true;
            });
            return dt;
        }

        public static DataTable ToDataTableDates(this IEnumerable<DateTime> entity)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add(new DataColumn("Date", typeof(DateTime)));
            entity?.Distinct()?.All(date =>
            {
                DataRow dr = dt.NewRow();
                dr["Date"] = date;
                dt.Rows.Add(dr);
                return true;
            });
            return dt;
        }

        public static void ForEach<T>(this IEnumerable<T> enumeration, Action<T> action)
        {
            foreach (T item in enumeration)
            {
                action(item);
            }
        }
    }
}
