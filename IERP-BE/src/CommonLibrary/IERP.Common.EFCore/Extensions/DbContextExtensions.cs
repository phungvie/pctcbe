using Hrm.Common.Extensions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using IERP.Common.Constants;
using IERP.Common.EntityInterface;

namespace IERP.Common.Extensions
{
    public static class DbContextExtensions
    {
        public static bool CreateObjectDateTempTable(this DbContext dbContext, string tableTemp, List<TempDateQueryData> data, bool isPrimaryKey = false)
        {
            var columns = new List<string> { nameof(TempDateQueryData.Id), nameof(TempDateQueryData.Date) };
            try
            {
                SqlConnection sqlCon = (SqlConnection)dbContext.Database.GetDbConnection();
                var sqlCommand = $@"IF OBJECT_ID(N'tempdb..{tableTemp}') IS NOT NULL DROP TABLE {tableTemp} ;
                                    CREATE TABLE {tableTemp} ([{nameof(TempDateQueryData.Id)}] uniqueidentifier, [{nameof(TempDateQueryData.Date)}] DATETIME2)";

                if (sqlCon.State != ConnectionState.Open)
                {
                    dbContext.Database.OpenConnection();
                }
                dbContext.Database.ExecuteSqlRaw(sqlCommand);
                if (!data.IsNullOrEmpty())
                {
                    using (SqlBulkCopy bulkcopy = new SqlBulkCopy(sqlCon))
                    {
                        bulkcopy.BulkCopyTimeout = CommonConstants.DbBulkUpdateTimeout;
                        bulkcopy.DestinationTableName = tableTemp;
                        using (var dataReader = new ListDataReader<TempDateQueryData>(data, columns.ToArray()))
                        {
                            bulkcopy.WriteToServer(dataReader);
                            bulkcopy.Close();
                        }
                    }
                }
            }
            catch (Exception)
            {
                dbContext.Database.CloseConnection();
                throw;
            }
            return true;
        }


        public static bool CreateObjectIdTempTable(this DbContext dbContext, string tableTemp, List<Guid> listWhereInIds)
        {
            if (listWhereInIds.IsNullOrEmpty()) return false;

            var simpleLookups = new List<TempIdQueryData>(listWhereInIds.Distinct().Select(x => new TempIdQueryData { Id = x }).ToList());
            var columns = new List<string> { nameof(TempIdQueryData.Id) };
            try
            {
                SqlConnection sqlCon = (SqlConnection)dbContext.Database.GetDbConnection();
                var sqlCommand = $@"IF OBJECT_ID(N'tempdb..{tableTemp}') IS NOT NULL DROP TABLE {tableTemp} ;
                                    CREATE TABLE {tableTemp} ({nameof(TempIdQueryData.Id)} uniqueidentifier, PRIMARY KEY ({nameof(TempIdQueryData.Id)}))";

                if (sqlCon.State != ConnectionState.Open)
                {
                    dbContext.Database.OpenConnection();
                }
                dbContext.Database.ExecuteSqlRaw(sqlCommand);
                using (SqlBulkCopy bulkcopy = new SqlBulkCopy(sqlCon))
                {
                    bulkcopy.BulkCopyTimeout = CommonConstants.DbBulkUpdateTimeout;
                    bulkcopy.DestinationTableName = tableTemp;
                    using (var dataReader = new ListDataReader<TempIdQueryData>(simpleLookups, columns.ToArray()))
                    {
                        bulkcopy.WriteToServer(dataReader);
                        bulkcopy.Close();
                    }
                }
            }
            catch (Exception)
            {
                dbContext.Database.CloseConnection();
                throw;
            }
            return true;
        }

        public static bool CreateObjectNoTempTable(this DbContext dbContext, string tableTemp, List<string> listWhereInNos)
        {
            if (listWhereInNos.IsNullOrEmpty()) return false;

            var simpleLookups = new List<TempNoQueryData>(listWhereInNos.Distinct().Select(x => new TempNoQueryData { No = x }).ToList());
            var columns = new List<string> { nameof(TempNoQueryData.No) };
            try
            {
                SqlConnection sqlCon = (SqlConnection)dbContext.Database.GetDbConnection();
                var sqlCommand = $@"IF OBJECT_ID(N'tempdb..{tableTemp}') IS NOT NULL DROP TABLE {tableTemp} ;
                                    CREATE TABLE {tableTemp} ({nameof(TempNoQueryData.No)} NVARCHAR(255))";

                if (sqlCon.State != ConnectionState.Open)
                {
                    dbContext.Database.OpenConnection();
                }
                dbContext.Database.ExecuteSqlRaw(sqlCommand);
                using (SqlBulkCopy bulkcopy = new SqlBulkCopy(sqlCon))
                {
                    bulkcopy.BulkCopyTimeout = CommonConstants.DbBulkUpdateTimeout;
                    bulkcopy.DestinationTableName = tableTemp;
                    using (var dataReader = new ListDataReader<TempNoQueryData>(simpleLookups, columns.ToArray()))
                    {
                        bulkcopy.WriteToServer(dataReader);
                        bulkcopy.Close();
                    }
                }
            }
            catch (Exception)
            {
                dbContext.Database.CloseConnection();
                throw;
            }
            return true;
        }

        public static bool DeleteTempTable(this DbContext dbContext, string tableTemp)
        {
            try
            {
                SqlConnection sqlCon = (SqlConnection)dbContext.Database.GetDbConnection();
                var sqlCommand = $"IF OBJECT_ID(N'tempdb..{tableTemp}') IS NOT NULL DROP TABLE {tableTemp}";
                if (sqlCon.State != ConnectionState.Open)
                {
                    dbContext.Database.OpenConnection();
                }
                dbContext.Database.ExecuteSqlRaw(sqlCommand);
                if (sqlCon.State == ConnectionState.Open)
                {
                    dbContext.Database.CloseConnection();
                }
            }
            catch (Exception)
            {
                dbContext.Database.CloseConnection();
                throw;
            }
            return true;
        }
    }
}
