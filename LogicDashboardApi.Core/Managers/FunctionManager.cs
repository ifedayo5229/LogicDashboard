using LogicDashboardApi.Core.Dtos;
using LogicDashboardApi.Core.Exceptions;
using LogicDashboardApi.Core.Interfaces.Managers;
using LogicDashboardApi.Core.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicDashboardApi.Core.Managers
{
    public class FunctionManager: IFunctionManager
    {
        private readonly IFunctionRepository functionRepository;
        public FunctionManager(IFunctionRepository functionRepository)
        {
            this.functionRepository = functionRepository;

        }

        public async  Task<FunctionDto> Activate(long id)
        {
            var location = await functionRepository.GetById(id);
            if (location == null)
                throw new BadRequestException("Function does not exist");

            location = await functionRepository.Activate(id);

            if (location == null)
                throw new BadRequestException("Request failed. Kindly retry");

            return location;
        }

        public async  Task<FunctionDto> Create(FunctionDto model)
        {
            var department = await functionRepository.GetByName(model.Name);
            if (department != null)
                throw new BadRequestException("Department already exist");

            department = await functionRepository.Create(model);
            if (department == null)
                throw new BadRequestException("Request failed. Kindly retry");

            return department;
        }

        public async Task<FunctionDto> Deactivate(long id)
        {
            var location = await functionRepository.GetById(id);
            if (location == null)
                throw new BadRequestException("Function does not exist");

            location = await functionRepository.Deactivate(id);

            if (location == null)
                throw new BadRequestException("Request failed. Kindly retry");

            return location;
        }

        public async Task<FunctionDto> GetById(long id)
        {
            return await functionRepository.GetById(id);
        }

        public async Task<FunctionDto> GetByName(string departmentName)
        {
            return await functionRepository.GetByName(departmentName);
        }

        public async Task<FunctionDto[]> GetFunctions()
        {
            return await functionRepository.GetFunctions();
        }

        public async  Task<FunctionDto> Update(FunctionDto model)
        {
            return await functionRepository.Update(model);
        }
    }
}
