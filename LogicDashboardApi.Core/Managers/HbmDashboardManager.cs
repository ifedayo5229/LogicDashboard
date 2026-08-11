using LogicDashboardApi.Core.Interfaces.Managers;
using LogicDashboardApi.Core.Interfaces.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LogicDashboardApi.Core.Managers
{
    public class HbmDashboardManager : IHbmDashboardManager
    {
        private readonly IHbmDashboardRepository _repo;

        public HbmDashboardManager(IHbmDashboardRepository repo)
        {
            _repo = repo;
        }

        public Task<IEnumerable<string>> GetTablesAsync()
            => _repo.GetTablesAsync();

        public async Task<object> GetTableDataAsync(string tableName, int page, int pageSize)
        {
            var total = await _repo.GetTableRowCountAsync(tableName);
            var data  = await _repo.GetTableDataAsync(tableName, page, pageSize);

            return new
            {
                tableName,
                total,
                page,
                pageSize,
                totalPages = (total + pageSize - 1) / pageSize,
                data
            };
        }

        public Task<IEnumerable<IDictionary<string, object>>> GetTableColumnsAsync(string tableName)
            => _repo.GetTableColumnsAsync(tableName);
    }
}
