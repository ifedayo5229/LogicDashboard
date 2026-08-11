using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LogicDashboardApi.API.RequestModels;
using LogicDashboardApi.Core.Dtos;
using LogicDashboardApi.Core.Exceptions;
using LogicDashboardApi.Core.Interfaces.Managers;
using LogicDashboardApi.Core.Models;
using LogicDashboardApi.Core.Utilities;
using System.Threading.Tasks;
using LogicDashboardApi.Data.Entities;
using LogicDashboardApi.Core.DTOs;

namespace LogicDashboardApi.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolePermissionsController : ControllerBase
    {
      
        private readonly IRolePermissionManager rolePermissionManager;
        public RolePermissionsController(IRolePermissionManager rolePermissionManager)
        {
            this.rolePermissionManager = rolePermissionManager;
         
        }

        [HttpPost("addrolepermission")]
        // [Permission(PermissionEnums.Roles, PermissionType.CanCreate)]
        public async Task<IActionResult> AddRolePermissions([FromBody] RolePermissionVm model)
        {
            model.Validate();
            var rolepermission = new RolePermissionDto().Assign(model);
            var result = await rolePermissionManager.Create(rolepermission);
            return Ok(new ResponseModel<object>
            {
                RequestSuccessful = true,
                ResponseCode = ResponseCodes.Successful,
                Message = $"{result.PermissionName} permission has been added successfully."
            });

        }


        [HttpPost("addrolepermissions")]
        //  [Permission(PermissionEnums.Roles, PermissionType.CanCreate)]
        public async Task<IActionResult> AddRolePermissions([FromBody] RolePermissionModel model)
        {
            // model.Validate();

            int count = await rolePermissionManager.AddRolePermissions(model.RoleId, model);
            if (count > 0) return Ok(new ResponseModel<object>
            {
                RequestSuccessful = true,
                ResponseCode = ResponseCodes.Successful,
                Message = $"{count} permissions has been added successfully."
            });
            else return BadRequest(new ResponseModel<object>
            {
                ResponseCode = ResponseCodes.Failed,
                Message = "Failed. Please try again or contact your administrator"
            });
        }


        [HttpPut("update")]
        //  [Permission(PermissionEnums.Roles, PermissionType.CanUpdate)]
        public async Task<IActionResult> UpdatePermission([FromBody] RolePermissionVm model)
        {
            model.Validate();


            var result = await rolePermissionManager.Update(new RolePermissionDto
            {
                Id = model.Id,
                CanAdd = model.CanAdd,
                CanDelete = model.CanDelete,
                CanEdit = model.CanEdit,
                CanRead = model.CanRead,
                CanTerminate = model.CanTerminate,
                CanApprove = model.CanApprove,
                PermissionId = model.PermissionId,
                RoleId = model.RoleId
            });
            return Ok(ResponseModel<RolePermissionDto>.IsSuccessful(result, "Successful"));

        }


        [HttpGet("getPermissionforRole")]
        public async Task<IActionResult> GetPermissionforRole(long roleId)
        {
            if (roleId <= default(long))
            {
                throw new BadRequestException("Role Id is required");
            }

            var result = await rolePermissionManager.GetPermissionsforRoleId(roleId);
            return Ok(ResponseModel<RolePermissionDto[]>.IsSuccessful(result, "Successful"));
        }
    }
}
