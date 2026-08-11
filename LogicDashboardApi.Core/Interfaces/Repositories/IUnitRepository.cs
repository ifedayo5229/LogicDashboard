using LogicDashboardApi.Core.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicDashboardApi.Core.Interfaces.Repositories
{
    public interface  IUnitRepository
    {
        Task<UnitDto> GetById(long id);
        //    Task<UnitDto[]> GetByDepartmentId(long id);
        Task<UnitDto> Update(UnitDto model);
        Task<UnitDto> GetByName(string Name);
        Task<UnitDto> Create(UnitDto model);
        Task<UnitDto[]> GetAll();
    }
}
