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
    public class UnitManager: IUnitManager
    {
        private readonly IUnitRepository unitRepository;
        public UnitManager(IUnitRepository unitRepository)
        {
            this.unitRepository = unitRepository;

        }

        public async Task<UnitDto> Create(UnitDto model)
        {
            var function = await unitRepository.GetByName(model.Name);

            if (function != null)
            {

                throw new BadRequestException("Unit with name already exist");

            }
            return await unitRepository.Create(model);
        }

        public async Task<UnitDto[]> GetAll()
        {
            return await unitRepository.GetAll();
        }

        public async Task<UnitDto> GetById(long id)
        {
            return await unitRepository.GetById(id);
        }

        public async Task<UnitDto> GetByName(string Name)
        {
            return await unitRepository.GetByName(Name);
        }

        public async Task<UnitDto> Update(UnitDto model)
        {
            return await unitRepository.Update(model);
        }
    }
}
