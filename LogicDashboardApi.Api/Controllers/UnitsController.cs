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
    public class UnitsController : ControllerBase
    {
        private readonly IUnitManager unitManager;
        public UnitsController(IUnitManager unitManager)
        {
            this.unitManager = unitManager;
        }

        [HttpPost]
        public async Task<IActionResult> CreateFunction([FromBody] UnitVM model)
        {
            model.Validate();

            var vendordto = new UnitDto().Assign(model); ;

            vendordto = await unitManager.Create(vendordto);
            return Ok(ResponseModel<UnitDto>.IsSuccessful(vendordto, "Successful"));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(long id)
        {
            return Ok(new ResponseModel<object>
            {
                RequestSuccessful = true,
                ResponseCode = ResponseCodes.Successful,
                ResponseData = await unitManager.GetById(id)
            });
        }
      

        [HttpGet()]
        public async Task<IActionResult> Get()
        {
            var result = await unitManager.GetAll();
            return Ok(new ResponseModel<object>
            {
                RequestSuccessful = true,
                ResponseCode = ResponseCodes.Successful,
                ResponseData = result
            });
        }
        [HttpPut]
        public async Task<IActionResult> UpdateContractor([FromBody] UnitVM model)
        {
            model.Validate();

            var vendordto = new UnitDto().Assign(model);

            var result = await unitManager.Update(vendordto);
            return Ok(ResponseModel<UnitDto>.IsSuccessful(result, "Successful"));
        }
    }
}
