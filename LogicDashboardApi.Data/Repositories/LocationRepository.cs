using Microsoft.EntityFrameworkCore;
using LogicDashboardApi.Core.Dtos;
using LogicDashboardApi.Core.Interfaces.Repositories;
using LogicDashboardApi.Core.Interfaces.Services;
using LogicDashboardApi.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LogicDashboardApi.Core.Utilities;

namespace LogicDashboardApi.Data.Repositories
{
    public class LocationRepository : ILocationRepository
    {
    
        private readonly APPContext dbContext;
        private readonly IHttpContextService httpContextService;


        public LocationRepository(APPContext aPPContext,   IHttpContextService httpContextService)
        {
         
            this.dbContext = aPPContext;
            this.httpContextService = httpContextService;

        }

        public async Task<LocationDto> Activate(long id)
        {
            var entity = await dbContext.Locations.FindAsync(id);
            if (entity == null)
                return null;
            if (entity.IsActive)
                return new  LocationDto().Assign(entity);

            entity.IsActive = true;
            entity.ModifiedBy = httpContextService.CurrentUsername();
            entity.ModifiedDate = DateTimeOffset.Now;

            await dbContext.SaveChangesAsync();

            return new LocationDto().Assign(entity);
        }

        public async Task<LocationDto> Create(LocationDto model)
        {
            Location entity = new Location().Assign(model);
            entity.CreatedBy = httpContextService.CurrentUsername();

            dbContext.Locations.Add(entity);
            await dbContext.SaveChangesAsync();
            return new LocationDto().Assign(entity);
        }

        public async Task<LocationDto> Deactivate(long id)
        {
            var entity = await dbContext.Locations.FindAsync(id);
            if (entity == null)
                return null;
            if (!entity.IsActive)
                return new LocationDto().Assign(entity);

            entity.IsActive = false;
            entity.ModifiedBy = httpContextService.CurrentUsername();
            entity.ModifiedDate = DateTimeOffset.Now;

            await dbContext.SaveChangesAsync();
            return new LocationDto().Assign(entity);
        }

        public async Task<LocationDto> GetById(long id)
        {
            var entity = await dbContext.Locations.FindAsync(id);
            if (entity == null)
                return null;

            return new LocationDto().Assign(entity);
        }

        public async Task<LocationDto> GetByName(string locationNameName)
        {
            var entity = await dbContext.Locations.FirstOrDefaultAsync(a => a.Name == locationNameName);
            if (entity == null)
                return null;

            return new LocationDto().Assign(entity);
        }

        public async Task<LocationDto[]> GetGetLocations()
        {
            Location[] result = await dbContext.Locations.Where(x => x.IsActive).ToArrayAsync();

            if (result.Length <= 0)
                return Array.Empty<LocationDto>();

            var response = result.Select(r => new LocationDto().Assign(r)).ToArray();

            return response;
        }

        public async Task<LocationDto> Update(LocationDto model)
        {
            var entity = await dbContext.Locations.FindAsync(model.Id);
            if (entity == null)
                return null;

            entity.Name = model.Name;
            entity.Description = model.Description;

            await dbContext.SaveChangesAsync();
            return new LocationDto().Assign(entity);
        }
    }
}
