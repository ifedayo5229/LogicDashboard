using Dapper;
using LogicDashboardApi.Core.Interfaces.Repositories;
using LogicDashboardApi.Core.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LogicDashboardApi.Data.Repositories
{
    public class HbmDashboardRepository : IHbmDashboardRepository
    {
        private const string Schema = "dashboard_reporting";
        private readonly IDapperContext _dapperContext;
        private readonly ILoggerService<HbmDashboardRepository> _logger;

        public HbmDashboardRepository(IDapperContext dapperContext, ILoggerService<HbmDashboardRepository> logger)
        {
            _dapperContext = dapperContext;
            _logger = logger;
        }

        public async Task<IEnumerable<string>> GetTablesAsync()
        {
            const string sql = @"
                SELECT table_name
                FROM information_schema.tables
                WHERE table_schema = @schema
                  AND table_type = 'BASE TABLE'
                ORDER BY table_name;";
            try
            {
                _logger.LogInformation($"[HBM] Opening connection to PostgreSQL read replica...");
                using var conn = _dapperContext.GetHbmReportingDbConnection();
                _logger.LogInformation($"[HBM] Connection opened. Querying tables in schema '{Schema}'...");
                var result = await conn.QueryAsync<string>(sql, new { schema = Schema });
                _logger.LogInformation($"[HBM] GetTablesAsync succeeded. Found {result?.AsList().Count ?? 0} tables.");
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex);
                _logger.LogInformation($"[HBM] GetTablesAsync FAILED. Type={ex.GetType().FullName} | Message={ex.Message} | Inner={ex.InnerException?.Message}");
                throw;
            }
        }

        public async Task<long> GetTableRowCountAsync(string tableName)
        {
            ValidateIdentifier(tableName);
            var sql = $@"SELECT COUNT(*) FROM ""{Schema}"".""{tableName}"";";
            try
            {
                using var conn = _dapperContext.GetHbmReportingDbConnection();
                return await conn.ExecuteScalarAsync<long>(sql);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex);
                _logger.LogInformation($"[HBM] GetTableRowCountAsync FAILED for table '{tableName}'. Type={ex.GetType().FullName} | Message={ex.Message} | Inner={ex.InnerException?.Message}");
                throw;
            }
        }

        public async Task<IEnumerable<IDictionary<string, object>>> GetTableDataAsync(
            string tableName, int page, int pageSize)
        {
            ValidateIdentifier(tableName);
            int offset = (page - 1) * pageSize;
            var sql = $@"
                SELECT *
                FROM ""{Schema}"".""{tableName}""
                LIMIT @pageSize OFFSET @offset;";
            try
            {
                using var conn = _dapperContext.GetHbmReportingDbConnection();
                var rows = await conn.QueryAsync(sql, new { pageSize, offset });
                return rows.Select(r => (IDictionary<string, object>)r).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex);
                _logger.LogInformation($"[HBM] GetTableDataAsync FAILED for table '{tableName}'. Type={ex.GetType().FullName} | Message={ex.Message} | Inner={ex.InnerException?.Message}");
                throw;
            }
        }

        public async Task<IEnumerable<IDictionary<string, object>>> GetTableColumnsAsync(string tableName)
        {
            ValidateIdentifier(tableName);
            const string sql = @"
                SELECT
                    column_name      AS ""columnName"",
                    data_type        AS ""dataType"",
                    is_nullable      AS ""isNullable"",
                    character_maximum_length AS ""maxLength""
                FROM information_schema.columns
                WHERE table_schema = @schema
                  AND table_name   = @table
                ORDER BY ordinal_position;";
            try
            {
                using var conn = _dapperContext.GetHbmReportingDbConnection();
                var rows = await conn.QueryAsync(sql, new { schema = Schema, table = tableName });
                return rows.Select(r => (IDictionary<string, object>)r).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex);
                _logger.LogInformation($"[HBM] GetTableColumnsAsync FAILED for table '{tableName}'. Type={ex.GetType().FullName} | Message={ex.Message} | Inner={ex.InnerException?.Message}");
                throw;
            }
        }

        // Guard against SQL injection on identifiers (table names can't be parameterised)
        private static void ValidateIdentifier(string name)
        {
            if (string.IsNullOrWhiteSpace(name) ||
                !System.Text.RegularExpressions.Regex.IsMatch(name, @"^[a-zA-Z0-9_]+$"))
                throw new ArgumentException($"Invalid table name: '{name}'");
        }
    }
}
