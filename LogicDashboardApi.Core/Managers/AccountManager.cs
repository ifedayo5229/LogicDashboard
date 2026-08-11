using LogicDashboardApi.Core.DTOs;
using LogicDashboardApi.Core.Exceptions;
using LogicDashboardApi.Core.Interfaces.Managers;
using LogicDashboardApi.Core.Interfaces.Repositories;
using LogicDashboardApi.Core.Interfaces.Services;
using LogicDashboardApi.Core.Models;
using LogicDashboardApi.Core.Utilities;
using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Google.Apis.Auth;

namespace LogicDashboardApi.Core.Managers
{
    public class AccountManager : IAccountManager
    {
        private readonly IUserRepository _userRepository;
        private readonly ILoginAttemptLogRepository loginAttemptLogRepository;
        private readonly IPermissionRepository permissionRepository;
        private readonly IJWTService iJWTService;
        private readonly AppUrl _appUrl;
        private readonly IEmailService _emailService;
        private readonly IHttpContextService httpContextService;
        private readonly IUtilityService utilityService;
        private readonly IPasswordHistoryRepository passwordHistoryRepository;
        private readonly IUserRoleRepository userRoleRepository;
        private readonly ILoginTokenRepository loginTokenRepository;
        private readonly IEmailManager emailManager;
        private readonly IDapperContext _dapperContext;
        private readonly ILoggerService<AccountManager> loggerService;
        private readonly IRolePermissionRepository rolePermissionRepository;
        private readonly string _googleClientId;
        public AccountManager(ILoggerService<AccountManager> loggerService, IDapperContext dapperContext, IEmailManager emailManager, ILoginTokenRepository loginTokenRepository, IUserRoleRepository userRoleRepository, IPasswordHistoryRepository passwordHistoryRepository, IUtilityService utilityService, IHttpContextService httpContextService, IUserRepository userRepository, AppUrl appUrl, ILoginAttemptLogRepository loginAttemptLogRepository,
            IPermissionRepository permissionRepository, IEmailService emailService, IJWTService jWTService, IRolePermissionRepository rolePermissionRepository, Microsoft.Extensions.Configuration.IConfiguration configuration)
        {
            _userRepository = userRepository;
            this.loginAttemptLogRepository = loginAttemptLogRepository;
            this.permissionRepository = permissionRepository;
            this.iJWTService = jWTService;
            this._appUrl = appUrl;
            this.emailManager = emailManager;
            this._emailService = emailService;
            this.rolePermissionRepository = rolePermissionRepository;
            this.httpContextService = httpContextService;
            this.utilityService = utilityService;
            this.passwordHistoryRepository = passwordHistoryRepository;
            this.userRoleRepository = userRoleRepository;
            this.loginTokenRepository = loginTokenRepository;

            _dapperContext = dapperContext;
            this.loggerService = loggerService;
            _googleClientId = configuration["GoogleAuth:ClientId"];

        }

        public Task<bool> ConfirmationEmail(string password, string token)
        {
            throw new NotImplementedException();
        }

        public async Task<LoginResponseModel> Login(string email, string password)
        {



            AppUserDto user = await _userRepository.GetUserByEmail(email);
            if (user == null)
                throw new BadRequestException("Email/password is invalid");


            var appuserDto = await _userRepository.Login(email, password);

            if (appuserDto != null)
            {
                if (appuserDto.IsLockedOut)
                {
                    throw new BadRequestException("Account is locked out. Please contact Admin");
                }
            }
            if (appuserDto == null)
            { //
                // update failed counter;
                var res = await _userRepository.UpdateLockCounter(email);
                if (res.IsLockedOut)
                {
                    throw new BadRequestException("Account is locked out. Please contact Admin");
                }
                else
                    throw new BadRequestException("Invalid Email/password");

            }


            if (!appuserDto.IsLockedOut)
            {

                var upd = await _userRepository.UpdateLastLogin(email);


            }

            var login = new LoginResponseModel();
            login.Profile = user;
            if (user.IsSuperAdmin)
                login.Permission = await permissionRepository.GetSuperuserPermissions();
            else
                login.Permission = await _userRepository.GetCurrentUserPermission(user.Id);

            var roles = await userRoleRepository.GetRolesforUser(user.Id);

            login.Roles = roles;

            login.AccessToken = iJWTService.GenerateToken(appuserDto);
            login.Profile.Password = null;
            //  login.Permission =login.Profile.IsSuperAdmin ? await rolePermissionRepository.GetPermissionsforSuperAdmin(): await _userRepository.GetCurrentUserPermission();
            return login;
        }

        public async Task<int> ReleaseLockedAccounts()
        {
            var res = await _userRepository.ReleaseLockedAccounts();
            return 1;
        }

        public Task<bool> ResendConfirmationAccount(string email)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ResetPassword(string password, string token)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> SendForgetPassword(string email)
        {
            if (string.IsNullOrEmpty(email) || !email.IsValidEmail())
            {
                throw new BadRequestException("Email is required");
            }
            AppUserDto user = await _userRepository.GetUserByEmail(email);
            if (user == null)
                throw new BadRequestException("Email/ password is invalid");

            var newPassword = CryptographyExtensions.CreatePassword(6);
            var result = _userRepository.UpdatePassword(email, newPassword, true);

            // now send mail to user


            string loginURL = _appUrl.Url1;
            string username = $"{user.LastName} {user.FirstName}";
            string LOGINURL2 = _appUrl.Url2;



            var filecontent = System.IO.File.ReadAllText("EmailTemplates/ForgotPassword.html");

            filecontent = filecontent.Replace("##NAME##", $"{username}");
            filecontent = filecontent.Replace("##LOGINNAME##", $"{email}");
            filecontent = filecontent.Replace("##LOGINPASSWORD##", newPassword);
            filecontent = filecontent.Replace("##LOGINURL##", loginURL);
            filecontent = filecontent.Replace("##LOGINURL2##", LOGINURL2);
            await _emailService.Send(new EmailRequestModel
            {

                Body = filecontent,
                Subject = "Password Recovery",
                DestinationEmail = new Dictionary<string, string>() { { email, username } },

            });



            return true;

        }

        public Task<AppUserDto> SyncSuperAdmin()
        {
            throw new NotImplementedException();
        }

        public async Task<int> UpdatePassword(string NewPassword, string oldPassword, bool mustchangepasswor)
        {
            var UserId = httpContextService.CurrentUserId();
            var user = await _userRepository.GetById(UserId);
            var oldP = utilityService.ToSha256(oldPassword);
            if (oldP != user.Password)
                throw new BadRequestException("Old Password is not correct");


            var res = await passwordHistoryRepository.Create(new PasswordHistoryDto
            {
                UserId = user.Id,
                Email = user.Email,
                Password = NewPassword,
                IsCurrentPassword = true
            });

            var result = await _userRepository.UpdatePassword(user.Email, NewPassword, false);
            return result;

        }

        public async Task<LoginResponseModel> PasswordlessSignIn(string userinfo)
        {
            var user = await _userRepository.GetUserByEmail(userinfo);



            var login = new LoginResponseModel();
            login.Profile = user;
            if (user.IsSuperAdmin)
                login.Permission = await permissionRepository.GetSuperuserPermissions();
            else
                login.Permission = await _userRepository.GetCurrentUserPermission(user.Id);

            var roles = await userRoleRepository.GetRolesforUser(user.Id);

            login.Roles = roles;

            login.AccessToken = iJWTService.GenerateToken(user);
            login.Profile.Password = null;

            await _userRepository.UpdateLastLogin(user.Email);

            return login;

        }

        public async Task<bool> GetLoginCode(string email)
        {
            var user = await _userRepository.FindUserByMail(email);
            if (user == null)
            {
                user = await _userRepository.InsertUser(email);
            }

            var logintoke = new LoginTokenDto();
            logintoke.Token = GenerateRandomNumbersAsString(4);
            logintoke.IsValid = true;
            logintoke.Email = user.Email;


            var rs = await loginTokenRepository.Create(logintoke);

            // send mail
            try
            {
                var ma = await emailManager.SendLoginCode(user, logintoke.Token, "Login Code");

            }
            catch (Exception ex)
            {


            }
            return true;
        }


        public async Task<bool> GetLoginCodeNew(string email)
        {
            var AppUser = new AppUserDto();
            //check if user exist on repos
            using (var connection = _dapperContext.GetAuthServiceDbConnection())
            {
                var sql = "SELECT FirstName,LastName,Fullname, Email,Designation as Position,EmployeeId,Password,LocationName,LocationId,FunctionName," +
                    "FunctionId,Unit,UnitId,LineManager,LineManagerEmail,ManagerId,HeadOfUnit,HeadOfUnitEmail,HeadOfFunction,HeadOfFunctionEmail," +
                    "HRBP,HRBPEmail, IsDeleted  from AppUsers WHERE Email = '" + email + "'";
                AppUser = await connection.QueryFirstOrDefaultAsync<AppUserDto>(sql);

                if (AppUser == null)
                {
                    throw new BadRequestException("Invalid Login Request");
                }

                if (AppUser.IsDeleted)
                {
                    throw new BadRequestException("Access not Allowed");
                }
            }

            var user = await _userRepository.FindUserByMail(email);
            if (user == null)
            {
                user = await _userRepository.CreateUser(AppUser);
            }
            else // Update User information ...
            {
                var re = await _userRepository.UpdateUserInformation(AppUser);
            }

            var logintoke = new LoginTokenDto();
            logintoke.Token = GenerateRandomNumbersAsString(4);
            logintoke.IsValid = true;
            logintoke.Email = user.Email;

            var rs = await loginTokenRepository.Create(logintoke);

            // send mail
            try
            {
                var ma = await emailManager.SendLoginCode(user, logintoke.Token, "Login Code");
            }
            catch (Exception ex)
            {
            }
            return true;
        }



        string GenerateRandomNumbersAsString(int length)
        {
            if (length <= 0)
            {
                throw new ArgumentException("Length must be a positive integer.");
            }

            Random random = new Random();
            string result = "";

            for (int i = 0; i < length; i++)
            {
                int digit = random.Next(0, 10); // Generate a random digit between 0 and 9
                result += digit.ToString();
            }

            return result;
        }

        public async Task<LoginResponseModel> LoginWithCode(string Code)
        {
            var resp = await loginTokenRepository.Validate(Code);
            if (!resp)
            {
                throw new BadRequestException("Token has expired");
            }
            var token = await loginTokenRepository.GetByCode(Code);
            var user = await _userRepository.FindUserByMail(token.Email);
            try
            {
                var upd = await _userRepository.UpdateLastLogin(user.Email);
            }
            catch (Exception)
            {




            }

            var login = new LoginResponseModel();
            login.Profile = user;
            if (user.IsSuperAdmin)
                login.Permission = await permissionRepository.GetSuperuserPermissions();
            else
                login.Permission = await _userRepository.GetCurrentUserPermission(user.Id);

            var roles = await userRoleRepository.GetRolesforUser(user.Id);

            login.Roles = roles;

            login.AccessToken = iJWTService.GenerateToken(user);
            login.Profile.Password = null;
            //  login.Permission =login.Profile.IsSuperAdmin ? await rolePermissionRepository.GetPermissionsforSuperAdmin(): await _userRepository.GetCurrentUserPermission();
            return login;



        }

        public async Task<LoginResponseModel> GoogleLogin(string idToken)
        {
            GoogleJsonWebSignature.Payload payload;
            try
            {
                var settings = new GoogleJsonWebSignature.ValidationSettings
                {
                    Audience = new[] { _googleClientId }
                };
                payload = await GoogleJsonWebSignature.ValidateAsync(idToken, settings);
            }
            catch (InvalidJwtException)
            {
                throw new BadRequestException("Invalid Google token");
            }

            var email = payload.Email;
            if (string.IsNullOrEmpty(email))
                throw new BadRequestException("Google account has no email");

            // Check if user exists in auth service DB
            AppUserDto appUser;
            using (var connection = _dapperContext.GetAuthServiceDbConnection())
            {
                var sql = "SELECT FirstName,LastName,Fullname, Email,Designation as Position,EmployeeId,Password,LocationName,LocationId,FunctionName," +
                    "FunctionId,Unit,UnitId,LineManager,LineManagerEmail,ManagerId,HeadOfUnit,HeadOfUnitEmail,HeadOfFunction,HeadOfFunctionEmail," +
                    "HRBP,HRBPEmail, IsDeleted  from AppUsers WHERE Email = @Email";
                appUser = await connection.QueryFirstOrDefaultAsync<AppUserDto>(sql, new { Email = email });
            }

            if (appUser == null)
                throw new BadRequestException("No account found for this Google email. Contact an administrator.");

            if (appUser.IsDeleted)
                throw new BadRequestException("Access not allowed");

            // Ensure user exists in local DB
            var user = await _userRepository.FindUserByMail(email);
            if (user == null)
            {
                user = await _userRepository.CreateUser(appUser);
            }
            else
            {
                await _userRepository.UpdateUserInformation(appUser);
                user = await _userRepository.FindUserByMail(email);
            }

            try
            {
                await _userRepository.UpdateLastLogin(user.Email);
            }
            catch { }

            var login = new LoginResponseModel();
            login.Profile = user;
            if (user.IsSuperAdmin)
                login.Permission = await permissionRepository.GetSuperuserPermissions();
            else
                login.Permission = await _userRepository.GetCurrentUserPermission(user.Id);

            var roles = await userRoleRepository.GetRolesforUser(user.Id);
            login.Roles = roles;

            login.AccessToken = iJWTService.GenerateToken(user);
            login.Profile.Password = null;

            return login;
        }
    }
}
