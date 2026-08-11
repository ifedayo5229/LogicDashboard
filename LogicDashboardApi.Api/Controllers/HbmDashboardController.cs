using LogicDashboardApi.Core.Exceptions;
using LogicDashboardApi.Core.Interfaces.Managers;
using LogicDashboardApi.Core.Models;
using LogicDashboardApi.Core.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace LogicDashboardApi.Api.Controllers
{
    [AllowAnonymous]
    [Route("api/[controller]")]
    [ApiController]
    public class HbmDashboardController : ControllerBase
    {
        private readonly IHbmDashboardManager _manager;

        public HbmDashboardController(IHbmDashboardManager manager)
        {
            _manager = manager;
        }

        /// <summary>
        /// Returns a list of all available tables in the HBM dashboard_reporting schema.
        /// </summary>
        [HttpGet("tables")]
        public async Task<IActionResult> GetTables()
        {
            try
            {
                var result = await _manager.GetTablesAsync();
                return Ok(new ResponseModel<object>
                {
                    RequestSuccessful = true,
                    ResponseCode = ResponseCodes.Successful,
                    ResponseData = result,
                    Message = "Tables retrieved successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    requestSuccessful = false,
                    message = ex.Message,
                    exceptionType = ex.GetType().FullName,
                    innerException = ex.InnerException?.Message,
                    innerExceptionType = ex.InnerException?.GetType().FullName,
                    stackTrace = ex.StackTrace
                });
            }
        }

        /// <summary>
        /// Returns column metadata for a specific table.
        /// </summary>
        [HttpGet("tables/{tableName}/columns")]
        public async Task<IActionResult> GetTableColumns(string tableName)
        {
            if (string.IsNullOrWhiteSpace(tableName))
                throw new BadRequestException("Table name is required");

            try
            {
                var result = await _manager.GetTableColumnsAsync(tableName);
                return Ok(new ResponseModel<object>
                {
                    RequestSuccessful = true,
                    ResponseCode = ResponseCodes.Successful,
                    ResponseData = result,
                    Message = "Column metadata retrieved successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    requestSuccessful = false,
                    message = ex.Message,
                    exceptionType = ex.GetType().FullName,
                    innerException = ex.InnerException?.Message,
                    innerExceptionType = ex.InnerException?.GetType().FullName,
                    stackTrace = ex.StackTrace
                });
            }
        }

        /// <summary>
        /// Returns paginated data from a specific table.
        /// </summary>
        /// <param name="tableName">Table name from the dashboard_reporting schema</param>
        /// <param name="page">Page number (1-based). Default: 1</param>
        /// <param name="pageSize">Rows per page. Default: 100, Max: 1000</param>
        [HttpGet("tables/{tableName}/data")]
        public async Task<IActionResult> GetTableData(
            string tableName,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 100)
        {
            if (string.IsNullOrWhiteSpace(tableName))
                throw new BadRequestException("Table name is required");

            if (page < 1) page = 1;
            if (pageSize < 1 || pageSize > 1000) pageSize = 100;

            try
            {
                var result = await _manager.GetTableDataAsync(tableName, page, pageSize);
                return Ok(new ResponseModel<object>
                {
                    RequestSuccessful = true,
                    ResponseCode = ResponseCodes.Successful,
                    ResponseData = result,
                    Message = "Data retrieved successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    requestSuccessful = false,
                    message = ex.Message,
                    exceptionType = ex.GetType().FullName,
                    innerException = ex.InnerException?.Message,
                    innerExceptionType = ex.InnerException?.GetType().FullName,
                    stackTrace = ex.StackTrace
                });
            }
        }
    }
}
