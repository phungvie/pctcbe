using Microsoft.EntityFrameworkCore;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using System.Reflection;
using IERP.Common.Constants;

namespace IERP.Common.Extensions
{
    public static class IQueryableExtensions
    {
        //public static IQueryable<T> Filter<T>(this IQueryable<T> source, string propertyName, object filterValue)
        //{
        //    var param = Expression.Parameter(typeof(T), "e");
        //    var body = (Expression)param;
        //    foreach (var propName in propertyName.Split('.'))
        //    {
        //        body = Expression.PropertyOrField(body, propName);
        //    }

        //    body = Expression.Call(body, "ToLower", Type.EmptyTypes);
        //    body = Expression.Call(typeof(DbFunctionsExtensions), "Like", Type.EmptyTypes,
        //        Expression.Constant(EF.Functions), body, Expression.Constant($"{filterValue}%".ToLower()));

        //    var lambda = Expression.Lambda(body, param);

        //    var queryExpr = Expression.Call(typeof(Queryable), "Where", new[] { typeof(T) }, source.Expression, lambda);

        //    return source.Provider.CreateQuery<T>(queryExpr);
        //}

        public static IQueryable<TEnity> Filter<TEnity>(this IQueryable<TEnity> query, string propertyName, object propertyValue) => propertyValue switch
        {
            string stringValue => query.Where(e => EF.Property<string>(e, propertyName) == stringValue),
            DateTime dateTimeValue => query.Where(e => EF.Property<DateTime>(e, propertyName) == dateTimeValue),
            int intValue => query.Where(e => EF.Property<int>(e, propertyName) == intValue),
            Guid guidValue => query.Where(e => EF.Property<Guid>(e, propertyName) == guidValue),
            _ => throw new NotImplementedException()
        };

        public static IQueryable<T> PageBy<T>([NotNull] this IQueryable<T> query, int skipCount, int maxResultCount)
        {
            return query.Skip(skipCount).Take(maxResultCount);
        }

        public static IQueryable Set(this DbContext context, Type T)
        {
            MethodInfo method = typeof(DbContext).GetMethod(nameof(DbContext.Set), BindingFlags.Public | BindingFlags.Instance);
            method = method.MakeGenericMethod(T);
            return method.Invoke(context, null) as IQueryable;
        }

        public static List<TEntity> AsPageList<TEntity>(this IQueryable<TEntity> query, int batchRead = CommonConstants.LimitDataReader, Expression<Func<TEntity, object>>? orderBy = null)
        {
            var result = new List<TEntity>();
            var count = query.Count();
            var pageSize = batchRead;
            var totalPage = Math.Ceiling((decimal)count / pageSize);

            if (orderBy != null)
            {
                query = query.OrderBy(orderBy);
            }
            else if (count > batchRead)
            {
                query = query.OrderBy(p => EF.Property<object>(p, "Id"));
            }

            for (int page = 0; page < totalPage; page++)
            {
                var items = query.Skip(page * pageSize).Take(pageSize).ToList();
                result.AddRange(items);
            }
            return result;
        }

        public static async Task<List<TEntity>> AsPageListAsync<TEntity>(this IQueryable<TEntity> query, int batchRead = CommonConstants.LimitDataReader, Expression<Func<TEntity, object>>? orderBy = null, Expression<Func<TEntity, object>>? thenOrderBy = null)
        {
            var result = new List<TEntity>();
            var count = await query.CountAsync();
            var pageSize = batchRead;
            var totalPage = Math.Ceiling((decimal)count / pageSize);

            if (orderBy != null)
            {
                query = thenOrderBy != null ? query.OrderBy(orderBy).ThenBy(thenOrderBy) : query.OrderBy(orderBy);
            }
            else if (count > batchRead)
            {
                query = thenOrderBy != null ? query.OrderBy(p => EF.Property<object>(p, "Id")).ThenBy(thenOrderBy) : query.OrderBy(p => EF.Property<object>(p, "Id"));
            }

            for (int page = 0; page < totalPage; page++)
            {
                var items = await query.Skip(page * pageSize).Take(pageSize).ToListAsync();
                result.AddRange(items);
            }
            return result;
        }
    }
}
