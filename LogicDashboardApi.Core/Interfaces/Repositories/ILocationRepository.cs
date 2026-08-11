using LogicDashboardApi.Core.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicDashboardApi.Core.Interfaces.Repositories
{
    public interface ILocationRepository
    {
        Task<LocationDto> GetById(long id);
        Task<LocationDto> Activate(long id);
        Task<LocationDto> Deactivate(long id);
        Task<LocationDto> Update(LocationDto model);
        Task<LocationDto> GetByName(string locationNameName);
        Task<LocationDto> Create(LocationDto model);
        Task<LocationDto[]> GetGetLocations();
    }
}
