using System.Collections.Generic;
using System.Threading.Tasks;

namespace LogicDashboardApi.Core.Interfaces.Repositories
{
    public interface IHbmDashboardRepository
    {
        /// <summary>Returns all table names in the dashboard_reporting schema.</summary>
        Task<IEnumerable<string>> GetTablesAsync();

        /// <summary>Returns all rows from a named table in the dashboard_reporting schema.
        /// Each row is a dictionary of column → value.</summary>
        Task<IEnumerable<IDictionary<string, object>>> GetTableDataAsync(string tableName, int page, int pageSize);

        /// <summary>Returns the total row count for the named table.</summary>
        Task<long> GetTableRowCountAsync(string tableName);

        /// <summary>Returns column metadata for the named table.</summary>
        Task<IEnumerable<IDictionary<string, object>>> GetTableColumnsAsync(string tableName);
    }
}
