using LogicDashboardApi.Core.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicDashboardApi.Core.Interfaces.Repositories
{
 
        public interface IFunctionRepository
        {
            Task<FunctionDto> GetById(long id);
            Task<FunctionDto> Activate(long id);
            Task<FunctionDto> Deactivate(long id);
            Task<FunctionDto> Update(FunctionDto model);
            Task<FunctionDto> GetByName(string departmentName);
            Task<FunctionDto> Create(FunctionDto model);
            Task<FunctionDto[]> GetFunctions();
        }
    
}
