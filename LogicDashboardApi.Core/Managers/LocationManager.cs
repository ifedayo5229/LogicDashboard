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
    public class LocationManager : ILocationManager
    {
        private readonly ILocationRepository locationRepository;
        public LocationManager(ILocationRepository locationRepository)
        {
            this.locationRepository = locationRepository;
        }

        public async Task<LocationDto> Activate(long id)
        {
            LocationDto location = await locationRepository.GetById(id);
            if (location == null)
                throw new BadRequestException("Location does not exist");

            location = await locationRepository.Activate(id);

            if (location == null)
                throw new BadRequestException("Request failed. Kindly retry");

            return location;
        }

        public async Task<LocationDto> Create(LocationDto model)
        {
            var location = await locationRepository.GetByName(model.Name);
            if (location != null)
                throw new BadRequestException("Location already exist");

            location = await locationRepository.Create(model);
            if (location == null)
                throw new BadRequestException("Request failed. Kindly retry");

            return location;
        }

        public async Task<LocationDto> Deactivate(long id)
        {
            var location = await locationRepository.GetById(id);
            if (location == null)
                throw new BadRequestException("Location does not exist");

            location = await locationRepository.Deactivate(id);

            if (location == null)
                throw new BadRequestException("Request failed. Kindly retry");

            return location;
        }

        public async Task<LocationDto> GetById(long id)
        {
            return await locationRepository.GetById(id);
        }

        public async Task<LocationDto> GetByName(string locationNameName)
        {
            return await locationRepository.GetByName(locationNameName);
        }

        public async Task<LocationDto[]> GetGetLocations()
        {
            return await locationRepository.GetGetLocations();
        }

        public async Task<LocationDto> Update(LocationDto model)
        {
            LocationDto location = await locationRepository.GetById(model.Id);
            if (location == null)
                throw new BadRequestException("Location does not exist");

            location = await locationRepository.Update(model);

            if (location == null)
                throw new BadRequestException("Request fail. Kindly retry");

            return location;

        }
    }
}
