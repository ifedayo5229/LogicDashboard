using LogicDashboardApi.Core.Dtos;
using LogicDashboardApi.Core.DTOs;
using LogicDashboardApi.Core.Exceptions;
using LogicDashboardApi.Core.Interfaces.Managers;
using LogicDashboardApi.Core.Interfaces.Repositories;
using LogicDashboardApi.Core.Interfaces.Services;
using LogicDashboardApi.Core.Models;
using LogicDashboardApi.Core.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LogicDashboardApi.Core.DTOs;
using LogicDashboardApi.Core.Exceptions;
using LogicDashboardApi.Core.Interfaces.Repositories;
using LogicDashboardApi.Core.Interfaces.Services;
using LogicDashboardApi.Core.Models;
using LogicDashboardApi.Core.Utilities;

namespace LogicDashboardApi.Core.Managers
{
    public class UserManager : IUserManager
    {

        private readonly IUserRepository _userRepository;
        private readonly IConfirmationTokenRepository _confirmationTokenRepository;
        private readonly AppUrl _appUrl;
        private readonly IHttpContextService _httpContextService;
        private readonly IEmailService _emailService;
        private readonly IFunctionRepository functionRepository;
        private readonly IUserRoleRepository userRoleRepository;

        private readonly IRoleRepository roleRepository;


        public UserManager(IRoleRepository roleRepository, IFunctionRepository functionRepository, IUserRoleRepository userRoleRepository, IUserRepository userRepository, IConfirmationTokenRepository confirmationTokenRepository,
            IHttpContextService httpContextService, AppUrl appUrl, IEmailService emailService, IConfirmationTokenRepository confirmationTokenRepository1)
        {

            _userRepository = userRepository;
            this._confirmationTokenRepository = confirmationTokenRepository;
            _appUrl = appUrl;
            _httpContextService = httpContextService;
            _emailService = emailService;
            this.functionRepository = functionRepository;

            this.userRoleRepository = userRoleRepository;

            this.roleRepository = roleRepository;

        }

        public async Task<AppUserDto> Activate(string userId)
        {
            AppUserDto user = await _userRepository.GetById(userId);
            if (user == null)
                throw new BadRequestException("User does not exist"); ;


            user = await _userRepository.Activate(userId);
            if (user == null)

                throw new BadRequestException("Request failed. Kindly retry");
            return user;
        }

        public async Task<AppUserDto> CreateUser(AppUserDto model)
        {
            AppUserDto userDto = await _userRepository.GetUserByEmail(model.Email);
            if (userDto != null)
                throw new BadRequestException("Email already exist");
            var department = await functionRepository.GetById(model.FunctionId);

            if (department == null)
                throw new BadRequestException("Invalid Department");


            var manager = "";
            if (model.ManagerId.Length > 0)
            {
                var mgr = await _userRepository.GetById(model.ManagerId);
                if (mgr != null)
                {
                    model.ManagerId = mgr.Email;

                }

            }

            model.Password = CryptographyExtensions.CreatePassword(6);
            var appUser = await _userRepository.CreateUser(model);
            if (appUser == null)
                throw new BadRequestException("User registration failed. Kindly retry or contact administrator if error persist");


            // Insert User Roles
            var rest = await userRoleRepository.Create(appUser.Id, model.RoleIds);


            // send account confirmation link
            await NewClientUserCreationEmail(model.Email, model.Password);

            return appUser;
        }


        public async Task<AppUserDto> Deactivate(string userId)
        {
            AppUserDto user = await _userRepository.GetById(userId);
            if (user == null)
                throw new BadRequestException("User does not exist"); ;


            user = await _userRepository.Deactivate(userId);
            if (user == null)

                throw new BadRequestException("Request failed. Kindly retry");
            return user;
        }

        public async Task<Page<AppUserDto>> GetUsers(int pageNumber, int pageSize)
        {
            return await _userRepository.GetUsers(pageNumber, pageSize);
        }

        public async Task<AppUserDto> Update(AppUserDto model)
        {
            AppUserDto user = await _userRepository.GetById(model.Id);
            if (user == null)
                throw new BadRequestException("User does not exist");

            user = await _userRepository.Update(model);
            if (user == null)
                throw new BadRequestException("Request failed. Kindly retry");

            return user;
        }

        public async Task<string> SendAccountConfirmation(string email)
        {
            var user = await _userRepository.GetUserByEmail(email);
            if (user == null)
                throw new NotFoundException($"{email} does not exist");


            var entity = await CreateToken(user.Id);
            if (entity == null)
                throw new BadRequestException("Request failed");

            var baseUrl = _appUrl.ConfirmtaionUrlLink;
            string username = $"{user.LastName} {user.FirstName}";

            string comfirmationLink = $"{baseUrl}/#/confirm_email/?token={entity.TokenId}";
            var filecontent = System.IO.File.ReadAllText("EmailTemplate/ConfirmationEmail.html");

            filecontent = filecontent.Replace("##NAME##", username);


            filecontent = filecontent.Replace("##ACTIVATIONLINK##", comfirmationLink);
            await _emailService.Send(new EmailRequestModel
            {

                Body = filecontent,
                Subject = "Confirm Account Registration",
                DestinationEmail = new Dictionary<string, string>() { { email, username } },

            });
            //   await _emailService.SendMail("Confirm Account Registration", email, filecontent);


            return "Please follow the link sent to your email for account confirmation";
        }

        public async Task<string> NewClientUserCreationEmail(string email, string password)
        {
            var user = await _userRepository.GetUserByEmail(email);
            if (user == null)
                throw new NotFoundException($"{email} does not exist");



            string loginURL = _appUrl.Url1;
            string username = $"{user.LastName} {user.FirstName}";
            string LOGINURL2 = _appUrl.Url2;




            var filecontent = System.IO.File.ReadAllText("EmailTemplate/ClientUserCreation.html");

            filecontent = filecontent.Replace("##NAME##", $"{username}");
            filecontent = filecontent.Replace("##LOGINNAME##", $"{email}");
            filecontent = filecontent.Replace("##LOGINPASSWORD##", password);
            filecontent = filecontent.Replace("##LOGINURL##", loginURL);
            filecontent = filecontent.Replace("##LOGINURL2##", LOGINURL2);
            await _emailService.Send(new EmailRequestModel
            {

                Body = filecontent,
                Subject = "Account Creation Notification",
                DestinationEmail = new Dictionary<string, string>() { { email, username } },

            });



            return "Please follow the link sent to your email for account confirmation";
        }



        public async Task<ConfirmationTokenDto> CreateToken(string userId)
        {
            var model = new ConfirmationTokenDto
            {
                TokenId = Guid.NewGuid().ToString().Replace("-", string.Empty).ToLower(),
                Token = Guid.NewGuid().ToString().Replace("-", string.Empty).ToLower(),
                UserId = userId,
                ExpiredDate = DateTime.Now.AddMinutes(15),
                CreatedBy = _httpContextService.CurrentUserId()

            };

            return await _confirmationTokenRepository.Create(model);
        }

        public async Task<AppUserDto[]> GetAllUsers()
        {
            return await _userRepository.GetAllUsers();
        }


        public async Task<UserRoleDto> AssignRoletoUser(string userId, long roleId)
        {
            var result = await userRoleRepository.Create(new UserRoleDto { UserId = userId, RoleId = roleId });
            return result;
        }
        public async Task<int> AssignMultipleRolestoUser(string userId, long[] roleId)
        {
            var result = await userRoleRepository.Create(userId, roleId);
            return result;
        }
        public async Task<int> RemoveUserRole(string userId, long Id)
        {
            var result = await userRoleRepository.Remove(userId, Id);
            return result;
        }
        public async Task<AppUserDto[]> GetHRBPs()
        {
            var hrbp = await roleRepository.GetByRoleName("HRBP");

            if (hrbp == null)
            {
                return Array.Empty<AppUserDto>();
            }
            var userroles = await userRoleRepository.GetUserRolesByRoleId(hrbp.Id);
            if (userroles.Length == 0)
                return Array.Empty<AppUserDto>();

            var HRBPIds = userroles.Select(x => x.UserId).ToArray();

            var result = await _userRepository.GetByIds(HRBPIds);
            return result;
        }

        public async Task<AppUserDto[]> GetUnitHeads()
        {
            var hrbp = await roleRepository.GetByRoleName("Head of Unit");

            if (hrbp == null)
            {
                return Array.Empty<AppUserDto>();
            }
            var userroles = await userRoleRepository.GetUserRolesByRoleId(hrbp.Id);
            if (userroles.Length == 0)
                return Array.Empty<AppUserDto>();

            var HRBPIds = userroles.Select(x => x.UserId).ToArray();

            var result = await _userRepository.GetByIds(HRBPIds);
            return result;
        }





        public async Task<AppUserDto[]> FunctionalDirectors()
        {
            var hrbp = await roleRepository.GetByRoleName("Functional Director");

            if (hrbp == null)
            {
                return Array.Empty<AppUserDto>();
            }
            var userroles = await userRoleRepository.GetUserRolesByRoleId(hrbp.Id);
            if (userroles.Length == 0)
                return Array.Empty<AppUserDto>();

            var HRBPIds = userroles.Select(x => x.UserId).ToArray();

            var result = await _userRepository.GetByIds(HRBPIds);
            return result;
        }
        //public async Task<bool> CreateDelegation(DateTime startdate, DateTime enddate, string DOA)
        //{

        //    var UserId = _httpContextService.CurrentUserId();
        //    var user = await _userRepository.GetById(UserId);
        //    var DOAUser = await _userRepository.GetUserByEmail(DOA);
        //    if (user.IsAway)
        //    {
        //        throw new BadRequestException("User already set delegation");
        //    }
        //    if (DOAUser.IsAway)
        //    {
        //        throw new BadRequestException("Selected DOA is not available for delegation");
        //    }
        //    if (!DOAUser.IsActive)
        //    {
        //        throw new BadRequestException("Selected User is not active");
        //    }

        //    user.IsAway = true;
        //    user.DOA = DOA;
        //    user.AwayEndate = enddate;
        //    user.AwayStartDate = startdate;
        //    user.DOASetBy = user.Email;

        //    var delegation = new ApprovalDelegationDto
        //    {
        //        UserEmail = user.Email,
        //        DOA = DOA,
        //        AwayStartDate = startdate,
        //        AwayEndate = enddate,
        //        DOASetBy = user.Email,
        //        Status = "Active"

        //    };

        //    var delegationCreate = await approvalDelegationRepositoy.Create(delegation);
        //    user.DelegationId = delegationCreate.Id;

        //    // if start date is now... move all pending next to me to another person


        //    // update user
        //    var resul = await _userRepository.UpdateDelegaton(user);

        //    // To-Do
        //    // update movement, manpower and contract
        //    if (startdate.Date == DateTime.Today)
        //    {
        //    //    var resMove = await movementRequestRepository.UpdateNextToApprovForDelegation(user.Email, DOA);
        //      //  var resManP = await manPowerRequestRepository.UpdateNextToApprovForDelegation(user.Email, DOA);
        //    }
        //    // send mail to DOA, 
        //  //  var mail = _emailService.SendDelegateCreationMail(user, DOAUser, delegation);
        //    return true;

        //}

        public async Task<List<AppUserDto>> GetUsersByRole(string roleName)
        {
            var hrbp = await roleRepository.GetByRoleName(roleName);

            if (hrbp == null)
            {
                return Array.Empty<AppUserDto>().ToList();
            }
            var userroles = await userRoleRepository.GetUserRolesByRoleId(hrbp.Id);
            if (userroles.Length == 0)
                return Array.Empty<AppUserDto>().ToList();

            var HRBPIds = userroles.Select(x => x.UserId).ToArray();

            var result = await _userRepository.GetByIds(HRBPIds);
            return result.ToList();
        }
    }
}
