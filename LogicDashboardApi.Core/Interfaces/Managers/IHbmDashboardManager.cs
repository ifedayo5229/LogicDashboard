using System.Collections.Generic;
using System.Threading.Tasks;

namespace LogicDashboardApi.Core.Interfaces.Managers
{
    public interface IHbmDashboardManager
    {
        Task<IEnumerable<string>> GetTablesAsync();
        Task<object> GetTableDataAsync(string tableName, int page, int pageSize);
        Task<IEnumerable<IDictionary<string, object>>> GetTableColumnsAsync(string tableName);
    }
}
