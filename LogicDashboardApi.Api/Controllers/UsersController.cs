using LogicDashboardApi.API.RequestModels;
using LogicDashboardApi.Core.DTOs;
using LogicDashboardApi.Core.Interfaces.Managers;
using LogicDashboardApi.Core.Models;
using LogicDashboardApi.Core.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace LogicDashboardApi.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserManager _userManager;

        public UsersController(IUserManager userManager)
        {

            _userManager = userManager;
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] UserVm model)
        {
            model.Validate();

            AppUserDto user = new AppUserDto().Assign(model);

            user = await _userManager.CreateUser(user);

            return Ok(ResponseModel<AppUserDto>.IsSuccessful(user, "Confirmation email has been sent to user email address"));
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            Page<AppUserDto> users = await _userManager.GetUsers(pageNumber, pageSize);
            return Ok(users);
        }

        [HttpPut("{userId}")]
        public async Task<IActionResult> Update(string userId, [FromBody] UserVm model)
        {
            if (string.IsNullOrEmpty(userId))
                return BadRequest(ResponseModel<string>.Failed("", "user is required"));

            AppUserDto user = new AppUserDto().Assign(model);
            user.Id = userId;
            user = await _userManager.Update(user);

            return Ok(ResponseModel<AppUserDto>.IsSuccessful(user, "Successful"));
        }

        [HttpPut("activate/{userId}")]
        public async Task<IActionResult> Activate(string userId)
        {
            if (string.IsNullOrEmpty(userId))
                return BadRequest(ResponseModel<string>.Failed("", "user is required"));

            AppUserDto user = await _userManager.Activate(userId);

            return Ok(ResponseModel<AppUserDto>.IsSuccessful(user, "Successful"));
        }

        [HttpPut("deactivate/{userId}")]
        public async Task<IActionResult> Dectivate(string userId)
        {
            if (string.IsNullOrEmpty(userId))
                return BadRequest(ResponseModel<string>.Failed("", "user is required"));

            AppUserDto user = await _userManager.Deactivate(userId);

            return Ok(ResponseModel<AppUserDto>.IsSuccessful(user, "Successful"));
        }


        [HttpGet("getAllUsers")]
        public async Task<IActionResult> Get()
        {
            var users = await _userManager.GetAllUsers();
            return Ok(ResponseModel<AppUserDto[]>.IsSuccessful(users, "Successful"));

        }

        [HttpGet("getUnitHeads")]
        public async Task<IActionResult> getUnitHeads()
        {
            var users = await _userManager.GetUnitHeads();
            return Ok(ResponseModel<AppUserDto[]>.IsSuccessful(users, "Successful"));

        }
        [HttpGet("getHRBPS")]
        public async Task<IActionResult> GetHRBPs()
        {
            var users = await _userManager.GetHRBPs();
            return Ok(ResponseModel<AppUserDto[]>.IsSuccessful(users, "Successful"));

        }



        [HttpGet("getFunctionalDirectors")]
        public async Task<IActionResult> getFunctionalDirectors()
        {
            var users = await _userManager.FunctionalDirectors();
            return Ok(ResponseModel<AppUserDto[]>.IsSuccessful(users, "Successful"));

        }
        //[HttpGet("GetPerformanceManagers")]
        //public async Task<IActionResult> GetPerformanceManagers()
        //{
        //    var users = await _userManager.GetPerformanceManagers();
        //    return Ok(ResponseModel<AppUserDto[]>.IsSuccessful(users, "Successful"));

        //}
        //[HttpGet("GetPlantManagers")]
        //public async Task<IActionResult> GetPlantManagers()
        //{
        //    var users = await _userManager.GetPlantManagers();
        //    return Ok(ResponseModel<AppUserDto[]>.IsSuccessful(users, "Successful"));

        //}

        [HttpPost("assignRoleToUser")]
        public async Task<IActionResult> AssignRoleToUser([FromBody] UserRoleRequestVM model)
        {
            model.Validate();
            return Ok(new ResponseModel<object>
            {
                RequestSuccessful = true,
                ResponseCode = ResponseCodes.Successful,
                ResponseData = await _userManager.AssignRoletoUser(model.UserId, model.RoleId),
                Message = "Role added to user successfully"
            });
        }
        [HttpPost("assignRolesToUser")]
        public async Task<IActionResult> assignRolesToUser([FromBody] MultipleUserRoleRequestVM model)
        {
            model.Validate();
            return Ok(new ResponseModel<object>
            {
                RequestSuccessful = true,
                ResponseCode = ResponseCodes.Successful,
                ResponseData = await _userManager.AssignMultipleRolestoUser(model.UserId, model.RoleIds),
                Message = "Role added to user successfully"
            });
        }

        [HttpPost("removeRoleToUser")]
        public async Task<IActionResult> RemoveRoleToUser([FromBody] RemoveRoleVm model)
        {

            return Ok(new ResponseModel<object>
            {
                RequestSuccessful = true,
                ResponseCode = ResponseCodes.Successful,
                ResponseData = await _userManager.RemoveUserRole(model.UserId, model.Id),
                Message = "Role removed successfully"
            });
        }
        //[HttpPost("AssignDOA")]
        //public async Task<IActionResult> AssignDOA([FromBody] CreateDelegateVM model)
        //{

        //    return Ok(new ResponseModel<object>
        //    {
        //        RequestSuccessful = true,
        //        ResponseCode = ResponseCodes.Successful,
        //        ResponseData = await _userManager.CreateDelegation(model.StartDate, model.EndDate, model.DOA),
        //        Message = "Delegation Created successfully"
        //    });
        //}
    }
}
