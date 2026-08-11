using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using LogicDashboardApi.Core.Interfaces.Managers;
using LogicDashboardApi.Core.Models;
using LogicDashboardApi.Core.Utilities;

namespace LogicDashboardApi.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAccountManager accountManager;
        public AuthController(IAccountManager accountManager)
        {
            this.accountManager = accountManager;
        }


        [HttpGet("GetLoginCode/{userEmail}")]
        public async Task<IActionResult> Get(string userEmail)
        {
            return Ok(new ResponseModel<object>
            {
                RequestSuccessful = true,
                ResponseCode = ResponseCodes.Successful,
                ResponseData = await accountManager.GetLoginCodeNew(userEmail),
                Message = "Login Code sent Succesfuly"

            });
        }

        [HttpPost("ValidateLoginCode/{token}")]
        public async Task<IActionResult> LoginWithCode(string token)
        {
            return Ok(new ResponseModel<object>
            {
                RequestSuccessful = true,
                ResponseCode = ResponseCodes.Successful,
                ResponseData = await accountManager.LoginWithCode(token)
            });
        }

        [HttpPost("google-login")]
        public async Task<IActionResult> GoogleLogin([FromBody] GoogleLoginRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.IdToken))
                return BadRequest(new ResponseModel<object>
                {
                    RequestSuccessful = false,
                    ResponseCode = ResponseCodes.Failed,
                    Message = "Google ID token is required"
                });

            var result = await accountManager.GoogleLogin(request.IdToken);

            return Ok(new ResponseModel<object>
            {
                RequestSuccessful = true,
                ResponseCode = ResponseCodes.Successful,
                ResponseData = result,
                Message = "Google login successful"
            });
        }
    }

    public class GoogleLoginRequest
    {
        public string IdToken { get; set; }
    }
}
