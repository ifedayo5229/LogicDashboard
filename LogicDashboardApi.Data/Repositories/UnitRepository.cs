using LogicDashboardApi.Core.Dtos;
using LogicDashboardApi.Core.Interfaces.Repositories;
using LogicDashboardApi.Core.Interfaces.Services;
using LogicDashboardApi.Core.Utilities;
using LogicDashboardApi.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicDashboardApi.Data.Repositories
{
    public class UnitRepository: IUnitRepository
    {
       
        private readonly APPContext dbContext;
        private readonly IHttpContextService httpContextService;

        public UnitRepository(APPContext aPPContext, 
            IHttpContextService httpContextService)
        {
          
            this.dbContext = aPPContext;
            this.httpContextService = httpContextService;

        }

        public async Task<UnitDto> Create(UnitDto model)
        {

            var entity = new Unit().Assign(model);
            entity.CreatedBy = httpContextService.CurrentUsername();

            dbContext.Units.Add(entity);
            await dbContext.SaveChangesAsync();
            return new UnitDto().Assign(entity);
        }

        public async Task<UnitDto[]> GetAll()
        {
            var entities = await dbContext.Functions.Where(x => x.IsDeleted == false).ToArrayAsync();

            if (entities.Length <= 0)
                return Array.Empty<UnitDto>();
            else
                return entities.Select(r => new UnitDto().Assign(r)).ToArray();


        }

        //public async  Task<UnitDto[]> GetByDepartmentId(long id)
        //{
        //    var entities = await dbContext.Functions.Where(x => x.DepartmentId == id).ToArrayAsync();

        //    if (entities.Length <= 0)
        //        return Array.Empty<UnitDto>();
        //    else
        //        return entities.Select(r => new UnitDto().Assign(r)).ToArray();

        //}

        public async Task<UnitDto> GetById(long id)
        {
            var entities = await dbContext.Units.Where(x => x.Id == id).FirstOrDefaultAsync();

            if (entities == null)
                return null;
            else
                return new UnitDto().Assign(entities);
        }

        public async Task<UnitDto> GetByName(string Name)
        {
            var entities = await dbContext.Units.Where(x => x.Name == Name).FirstOrDefaultAsync();

            if (entities == null)
                return null;
            else
                return new UnitDto().Assign(entities);
        }

        public async Task<UnitDto> Update(UnitDto model)
        {
            var entity = await dbContext.Functions.Where(x => x.Id == model.Id).FirstOrDefaultAsync();

            if (entity == null)
                return null;
            entity.Name = model.Name;
            entity.ModifiedBy = httpContextService.CurrentUsername();
            model.ModifiedDate = DateTime.Now;
            // entity.DepartmentId = model.DepartmentId;
            entity.Description = model.Description;

            await dbContext.SaveChangesAsync();
            return new UnitDto().Assign(entity);
        }
    }
}
