using LogicDashboardApi.API.RequestModels;
using LogicDashboardApi.Core.Dtos;
using LogicDashboardApi.Core.Interfaces.Managers;
using LogicDashboardApi.Core.Models;
using LogicDashboardApi.Core.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LogicDashboardApi.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocationsController : ControllerBase
    {
    
        private readonly ILocationManager locationManager;
        public LocationsController( ILocationManager locationManager)
        {
            this.locationManager = locationManager;
         
        }
        [HttpGet()]
        public async Task<IActionResult> Gets()
        {
            var result = await locationManager.GetGetLocations();
            return Ok(new ResponseModel<object>
            {
                RequestSuccessful = true,
                ResponseCode = ResponseCodes.Successful,
                ResponseData = result
            });
        }
        [HttpPost]
        public async Task<IActionResult> CreateLocation([FromBody] LocationVm model)
        {
            model.Validate();

            var  location = new LocationDto().Assign(model);

            location = await locationManager.Create(location);
            return Ok(ResponseModel<LocationDto>.IsSuccessful(location, "Successful"));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(long id)
        {
            return Ok(new ResponseModel<object>
            {
                RequestSuccessful = true,
                ResponseCode = ResponseCodes.Successful,
                ResponseData = await locationManager.GetById(id)
            });
        }


    }
}
