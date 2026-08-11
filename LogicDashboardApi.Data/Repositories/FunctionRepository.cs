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
   public  class FunctionRepository: IFunctionRepository
    {
     
        private readonly APPContext dbContext;
        private readonly IHttpContextService httpContextService;
        private readonly IUtilityService utilityService;
        public FunctionRepository(APPContext aPPContext, IUtilityService utilityService,
            IHttpContextService httpContextService)
        {
     
            this.dbContext = aPPContext;
            this.httpContextService = httpContextService;
            this.utilityService = utilityService;
        }

        public async Task<FunctionDto> Activate(long id)
        {
            var entity = await dbContext.Functions.FindAsync(id);
            if (entity == null)
                return null;
            if (entity.IsActive)
                return  new FunctionDto().Assign(entity);

            entity.IsActive = true;
            entity.ModifiedBy = httpContextService.CurrentUsername();
            entity.ModifiedDate = DateTimeOffset.Now;

            await dbContext.SaveChangesAsync();

            return new FunctionDto().Assign(entity);

        }

        public async Task<FunctionDto> Create(FunctionDto model)
        {
            Function entity = new Function().Assign(model);
           
            entity.CreatedBy = httpContextService.CurrentUsername();

            dbContext.Functions.Add(entity);
            await dbContext.SaveChangesAsync();

            return new FunctionDto().Assign(entity);
        }

        public async Task<FunctionDto> Deactivate(long id)
        {
            var entity = await dbContext.Functions.FindAsync(id);
            if (entity == null)
                return null;
            if (!entity.IsActive)
                return new FunctionDto().Assign(entity);

            entity.IsActive = false;
            entity.ModifiedBy = httpContextService.CurrentUsername();
            entity.ModifiedDate = DateTimeOffset.Now;

            await dbContext.SaveChangesAsync();
            return new FunctionDto().Assign(entity);
        }

        public async Task<FunctionDto> GetById(long id)
        {
            var entity = await dbContext.Functions.FindAsync(id);
            if (entity == null)
                return null;

            return new FunctionDto().Assign(entity);
        }

        public async Task<FunctionDto> GetByName(string departmentName)
        {
            var entity = await dbContext.Functions.FirstOrDefaultAsync(a => a.Name == departmentName); //Do you mean Functions instead of Location?
            if (entity == null)
                return null;

            return new FunctionDto().Assign(entity);
        }

        public async Task<FunctionDto[]> GetFunctions()
        {
            Function[] result = await dbContext.Functions.Where(x => x.IsActive).ToArrayAsync();

            if (result.Length <= 0)
                return Array.Empty<FunctionDto>();

            var response = result.Select(r => new FunctionDto().Assign(r)).ToArray();
            return  response;
        }

        public async Task<FunctionDto> Update(FunctionDto model)
        {
            var entity = await dbContext.Functions.FindAsync(model.Id);
            if (entity == null)
                return null;

            entity.Name = model.Name;
            entity.Description = model.Description;
            entity.ModifiedDate = DateTime.Now;
            entity.ModifiedBy = httpContextService.CurrentUsername();


            await dbContext.SaveChangesAsync();
            return new FunctionDto().Assign(entity);
        }
    }
}
 