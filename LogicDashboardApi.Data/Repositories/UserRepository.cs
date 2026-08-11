 
using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using LogicDashboardApi.Core.Dtos;
using LogicDashboardApi.Core.Interfaces.Repositories;
using LogicDashboardApi.Core.Interfaces.Services;
using LogicDashboardApi.Core.Models;
using LogicDashboardApi.Core.Utilities;
using LogicDashboardApi.Data.Entities;
 
using LogicDashboardApi.Data.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using LogicDashboardApi.Core.DTOs;
using System.Diagnostics.Contracts;

namespace LogicDashboardApi.Data.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly IHttpContextService httpContextService;

        private readonly APPContext _dbContext;
        private readonly IMemoryCache memoryCache;
        private readonly IDapperContext dapperContext;
        private readonly IUtilityService utilityService;
        private readonly ILoggerService<UserRepository> loggerService;
        private readonly IFunctionRepository functionRepository;

        private readonly IRoleRepository roleRepository;
        private readonly IUserRoleRepository userRoleRepository;

        private readonly ILocationRepository locationRepository;
        public UserRepository(IUserRoleRepository userRoleRepository, IFunctionRepository functionRepository, ILocationRepository locationRepository,

            IDapperContext dapperContext, IUtilityService utilityService,
             IHttpContextService httpContextService, IRoleRepository roleRepository, IMemoryCache memoryCache, APPContext aPPContext, ILoggerService<UserRepository> loggerService)
        {
            this.memoryCache = memoryCache;
            this.httpContextService = httpContextService;

            this._dbContext = aPPContext;
            this.dapperContext = dapperContext;
            this.utilityService = utilityService;
            this.loggerService = loggerService;

            this.roleRepository = roleRepository;
            this.functionRepository = functionRepository;
            this.locationRepository = locationRepository;
            this.userRoleRepository = userRoleRepository;

        }
        public async Task<AppUserDto> Activate(string userId)
        {
            var entity = await _dbContext.AppUsers.FindAsync(userId);
            if (entity == null)
                return null;

            entity.IsActive = true;
            entity.ModifiedBy = httpContextService.CurrentUsername();
            entity.ModifiedDate = DateTimeOffset.Now;

            await _dbContext.SaveChangesAsync();

            return new AppUserDto().Assign(entity);
        }

        public async Task<AppUserDto> CreateUser(AppUserDto userDto)
        {
            // AppUser entity = _mapper.Map<AppUser>(userDto);
            var entity = new AppUser
            {
                FirstName = userDto.FirstName,
                LastName = userDto.LastName,
                Fullname = userDto.Fullname,
                Email = userDto.Email,
                EmployeeId = userDto.EmployeeId,
                Position = userDto.Position,
                PhoneNumber = userDto.PhoneNumber,
                LocationId = userDto.LocationId,
                FunctionId = userDto.FunctionId,
                UnitId = userDto.UnitId,
                Unit = userDto.Unit,
                FunctionName = userDto.FunctionName,
                LocationName = userDto.LocationName,
                LineManager = userDto.LineManager,
                LineManagerEmail = userDto.LineManagerEmail,
                HeadOfUnit = userDto.HeadOfUnit,
                HeadOfUnitEmail = userDto.HeadOfUnitEmail,
                HeadOfFunction = userDto.HeadOfFunction,
                HeadOfFunctionEmail = userDto.HeadOfFunctionEmail,
                HRBP = userDto.HRBP,
                HRBPEmail = userDto.HRBPEmail,
                ManagerId = userDto.ManagerId,


            };

            //   entity.Password = utilityService.ToSha256(userDto.Password);
            entity.Id = Guid.NewGuid().ToString();
            entity.CreatedBy = "AutoCreated"; // httpContextService.CurrentUsername();
            _dbContext.AppUsers.Add(entity);

            await _dbContext.SaveChangesAsync();
            return new AppUserDto().Assign(entity);

        }
        public async Task<AppUserDto> InsertUser(string email)
        {
            var name = email.Substring(0, email.IndexOf("@"));
            var nameSplit = name.Split('.');
            var user = new AppUser
            {
                FirstName = nameSplit[0].ToUpper(),
                LastName = nameSplit[1].ToUpper(),
                Email = email,
                CreatedDate = DateTime.Now,
                ModifiedDate = DateTime.Now,
                Id = Guid.NewGuid().ToString()
            };

            user.IsActive = true;


            //user.Password = utilityService.ToSha256(user.Password);

            //  user.CreatedBy = httpContextService.CurrentUsername();


            _dbContext.AppUsers.Add(user);
            await _dbContext.SaveChangesAsync();

            return new AppUserDto().Assign(user);
        }
        public async Task<AppUserDto> Deactivate(string userId)
        {
            var entity = await _dbContext.AppUsers.FindAsync(userId);
            if (entity == null)
                return null;

            entity.IsActive = false;
            entity.ModifiedBy = httpContextService.CurrentUsername();
            entity.ModifiedDate = DateTimeOffset.Now;

            await _dbContext.SaveChangesAsync();

            return new AppUserDto().Assign(entity);
        }

        public async Task<AppUserDto> GetById(string userId)
        {
            AppUser entity = await _dbContext.AppUsers.FindAsync(userId);
            if (entity == null)
                return null;

            return new AppUserDto().Assign(entity);
        }
        public async Task<AppUserDto[]> GetByFunctionId(long deptId)
        {
            var result = await _dbContext.AppUsers.Where(x => x.FunctionId == deptId).ToArrayAsync();

            if (result.Length <= 0)
                return Array.Empty<AppUserDto>();


            var response = result.Select(r => new AppUserDto().Assign(r)).ToArray();
            return response;
        }


        public async Task<RolePermissionDto[]> GetCurrentUserPermission(string userId)
        {
            //  string key = $"permission{userId}";

            RolePermissionDto[] permissions = Array.Empty<RolePermissionDto>();

            //if (!memoryCache.TryGetValue<RolePermissionDto[]>(key, out permissions))
            //{

            string query = " select rp.*, p.PermissionName from UserRoles ur " +
                " inner join RolePermissions rp on rp.RoleId = ur.RoleId  " +
                " inner join Permissions p on p.Id = rp.PermissionId " +
                " where ur.UserId = @userId ";


            using (var connection = dapperContext.GetDbConnection())
            {
                var result = await connection.QueryAsync<RolePermissionDto>(query, new { @userId = userId });
                if (result.Count() > 0)
                {
                    permissions = result.Select(r => new RolePermissionDto().Assign(r)).ToArray();

                }
                //       memoryCache.Set(key, permissions, DateTimeOffset.Now.AddMinutes(3));
            }
            //   }

            return permissions;
        }
        public async Task<AppUserDto> GetSuperAdmin()
        {
            AppUser entity = await _dbContext.AppUsers.FirstOrDefaultAsync(a => a.IsSuperAdmin);
            if (entity == null)
                return null;

            return new AppUserDto().Assign(entity);


        }


        public async Task<AppUserDto> FindUserByMail(string email)
        {
            AppUser entity = await _dbContext.AppUsers.FirstOrDefaultAsync(a => a.Email == email);

            if (entity == null)
                return null;

            else return new AppUserDto().Assign(entity);

        }
        public async Task<AppUserDto> GetUserByEmail(string email)
        {

            //AppUser entity = await _dbContext.AppUsers.FirstOrDefaultAsync(a => a.Email == email);
            //if (entity == null)
            //    return null;

            //return _mapper.Map<AppUserDto>(entity);
            var result = await (from appUser in _dbContext.Set<AppUser>()

                                join function in _dbContext.Set<Function>()
                                on appUser.FunctionId equals function.Id

                                join location in _dbContext.Set<Location>()
                              on appUser.LocationId equals location.Id

                                join units in _dbContext.Set<Unit>()
                                on appUser.UnitId equals units.Id //into ps


                                //  from units in ps.DefaultIfEmpty()




                                where appUser.Email == email

                                select new AppUserDto
                                {
                                    FunctionName = function.Name,
                                    FunctionId = function.Id,

                                    UnitId = units.Id,
                                    Unit = units.Name,
                                    Email = appUser.Email,
                                    PhoneNumber = appUser.PhoneNumber,
                                    LastName = appUser.LastName,
                                    FirstName = appUser.FirstName,
                                    IsSuperAdmin = appUser.IsSuperAdmin,
                                    Id = appUser.Id,
                                    LocationId = appUser.LocationId,
                                    LocationName = location.Name,
                                    EmployeeId = appUser.EmployeeId,

                                    ManagerId = appUser.ManagerId,
                                    MustChangePassword = appUser.MustChangePassword,
                                    LockoutCounter = appUser.LockoutCounter,
                                    IsLockedOut = appUser.IsLockedOut,
                                    LastLogin = appUser.LastLogin,
                                    DateAccountLocked = appUser.DateAccountLocked,
                                    DOA = appUser.DOA,
                                    IsAway = appUser.IsAway,
                                    AwayEndate = appUser.AwayEndate,
                                    AwayStartDate = appUser.AwayStartDate,
                                    DOASetBy = appUser.DOASetBy,
                                    DelegationId = appUser.DelegationId,
                                    //   IVMsApprovalLocationId = appUser.IVMsApprovalLocationId



                                }).FirstOrDefaultAsync();



            return result;

        }
        public async Task<AppUserDto> Login(string email, string password)
        {

            var result = await (from appUser in _dbContext.Set<AppUser>()
                                join function in _dbContext.Set<Function>()
                                on appUser.FunctionId equals function.Id

                                join location in _dbContext.Set<Location>()
                               on appUser.LocationId equals location.Id
                                join functions in _dbContext.Set<Function>()
                            on appUser.FunctionId equals functions.Id into ps
                                from functions in ps.DefaultIfEmpty()


                                where appUser.Email == email && appUser.Password == utilityService.ToSha256(password)

                                select new AppUserDto
                                {
                                    FunctionName = function.Name,

                                    FunctionId = function.Id,
                                    //   RoleId = role.Id,
                                    // RoleName = role.RoleName,
                                    Email = appUser.Email,
                                    PhoneNumber = appUser.PhoneNumber,
                                    LastName = appUser.LastName,
                                    FirstName = appUser.FirstName,
                                    IsSuperAdmin = appUser.IsSuperAdmin,
                                    LocationId = appUser.LocationId,
                                    LocationName = location.Name,
                                    Id = appUser.Id,

                                    ManagerId = appUser.ManagerId,
                                    MustChangePassword = appUser.MustChangePassword,
                                    LockoutCounter = appUser.LockoutCounter,
                                    IsLockedOut = appUser.IsLockedOut,
                                    LastLogin = appUser.LastLogin,
                                    DOA = appUser.DOA,
                                    IsAway = appUser.IsAway,
                                    AwayEndate = appUser.AwayEndate,
                                    AwayStartDate = appUser.AwayStartDate,
                                    DOASetBy = appUser.DOASetBy,
                                    DelegationId = appUser.DelegationId,
                                    //IVMsApprovalLocationId = appUser.IVMsApprovalLocationId,


                                }).FirstOrDefaultAsync();


            if (result == null)
            {
                return null;
            }

            else
            {

                return result;

            }


        }


        public async Task<Page<AppUserDto>> GetUsers(int pageNumber, int pageSize)
        {
            var query = _dbContext.AppUsers.OrderBy(a => a.LastName);

            AppUserDto[] appUserDto = Array.Empty<AppUserDto>();
            var result = await query.ToPageListAsync<AppUser>(pageNumber, pageSize);

            if (result.Data.Length > 0)

                appUserDto = result.Data.Select(r => new AppUserDto().Assign(r)).ToArray();

            return new Page<AppUserDto>(appUserDto, result.PageCount, pageNumber, pageSize);
        }

        public async Task<AppUserDto> Update(AppUserDto model)
        {
            AppUser entity = await _dbContext.AppUsers.FindAsync(model.Id);
            if (entity == null)
                return null;

            entity.LastName = model.LastName;
            entity.FirstName = model.FirstName;
            entity.PhoneNumber = model.PhoneNumber;

            await _dbContext.SaveChangesAsync();
            return new AppUserDto().Assign(entity);
        }
        public async Task<AppUserDto> UpdateUserInformation(AppUserDto userDto)
        {
            AppUser entity = await _dbContext.AppUsers.Where(x => x.Email == userDto.Email).FirstOrDefaultAsync();
            if (entity == null)
                return null;

            entity.LastName = userDto.LastName;
            entity.FirstName = userDto.FirstName;
            entity.Fullname = userDto.Fullname;
            entity.PhoneNumber = userDto.PhoneNumber;
            entity.EmployeeId = userDto.EmployeeId;
            entity.Position = userDto.Position;


            entity.Email = userDto.Email;
            entity.PhoneNumber = userDto.PhoneNumber;
            entity.LocationId = userDto.LocationId;
            entity.FunctionId = userDto.FunctionId;
            entity.UnitId = userDto.UnitId;
            entity.Unit = userDto.Unit;
            entity.FunctionName = userDto.FunctionName;
            entity.LocationName = userDto.LocationName;
            entity.LineManager = userDto.LineManager;
            entity.LineManagerEmail = userDto.LineManagerEmail;
            entity.HeadOfUnit = userDto.HeadOfUnit;
            entity.HeadOfUnitEmail = userDto.HeadOfUnitEmail;
            entity.HeadOfFunction = userDto.HeadOfFunction;
            entity.HeadOfFunctionEmail = userDto.HeadOfFunctionEmail;
            entity.HRBP = userDto.HRBP;
            entity.HRBPEmail = userDto.HRBPEmail;
            entity.ManagerId = userDto.ManagerId;

            await _dbContext.SaveChangesAsync();
            return new AppUserDto().Assign(entity);
        }
        public Task<AppUserDto> UpdateConfirmation(string email)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateIsSuperAdmin(string id)
        {
            throw new NotImplementedException();
        }

        public Task<PermissionDto[]> GetCurrentUserPermission()
        {
            throw new NotImplementedException();
        }

        public async Task<int> UpdatePassword(string email, string NewPassword, bool MustChangePassword)
        {

            AppUser appUser = await _dbContext.AppUsers.FirstOrDefaultAsync(a => a.Email == email);
            appUser.Password = utilityService.ToSha256(NewPassword);
            appUser.ModifiedBy = httpContextService.CurrentUsername();
            appUser.ModifiedDate = DateTimeOffset.Now;
            appUser.MustChangePassword = MustChangePassword;
            appUser.IsLockedOut = false;
            appUser.LockoutCounter = 0;

            var result = await _dbContext.SaveChangesAsync();

            return result;
        }

        public async Task<AppUserDto> UpdateDelegaton(AppUserDto model)
        {
            AppUser entity = await _dbContext.AppUsers.FindAsync(model.Id);
            if (entity == null)
                return null;

            entity.DOA = model.DOA;
            entity.IsAway = model.IsAway;
            entity.DOASetBy = model.DOASetBy;
            entity.AwayStartDate = model.AwayStartDate;
            entity.AwayEndate = model.AwayEndate;
            entity.DOASetBy = model.DOASetBy;

            await _dbContext.SaveChangesAsync();
            return new AppUserDto().Assign(entity);
        }



        public async Task<AppUserDto> CreateDefaultUser()
        {
            AppUserDto user = await GetSuperAdmin();
            if (user != null)
            {
                loggerService.LogInformation("Super admin already exist");
                return user;
            }


            var role = await roleRepository.GetByRoleName("Admin");
            if (role == null)
            { role = await roleRepository.Create(new RoleDto { RoleName = "Admin", RoleDescription = "Admin" }); }

            var department = await functionRepository.GetByName("FINANCE & IT");
            if (department == null)
            { department = await functionRepository.Create(new FunctionDto { Name = "FINANCE & IT", Description = "FINANCE & IT" }); }
            var location = await locationRepository.GetByName("Lagos");
            if (location == null)
            { location = await locationRepository.Create(new LocationDto { Name = "LAGOS", Description = "LAGOS LOCATION" }); }

            user = new AppUserDto { FirstName = "Super", LastName = "Admin", Email = "superadmin@yopmail.com", PhoneNumber = "08187470737", Password = "admin123", FunctionId = department.Id, LocationId = location.Id, IsSuperAdmin = true };

            //  return await CreateUser(user);

            var entity = new AppUser().Assign(user);

            entity.Password = utilityService.ToSha256(user.Password);
            entity.Id = Guid.NewGuid().ToString();
            entity.CreatedBy = "Application";// httpContextService.CurrentUsername();
            _dbContext.AppUsers.Add(entity);

            await _dbContext.SaveChangesAsync();

            return new AppUserDto().Assign(entity);

        }


        public async Task<AppUserDto[]> GetAllUsers()
        {
            var result = await (from appUser in _dbContext.Set<AppUser>()
                                join function in _dbContext.Set<Function>()
                                on appUser.FunctionId equals function.Id

                                join location in _dbContext.Set<Location>()
                                on appUser.LocationId equals location.Id
                                join functions in _dbContext.Set<Function>()
                             on appUser.FunctionId equals functions.Id into ps
                                from functions in ps.DefaultIfEmpty()

                                select new AppUserDto
                                {
                                    FunctionName = function.Name,

                                    FunctionId = function.Id,
                                    //  RoleId = role.Id,
                                    //    RoleName = role.RoleName,
                                    Email = appUser.Email,
                                    PhoneNumber = appUser.PhoneNumber,
                                    LastName = appUser.LastName,
                                    FirstName = appUser.FirstName,
                                    IsSuperAdmin = appUser.IsSuperAdmin,
                                    LocationId = appUser.LocationId,
                                    LocationName = location.Name,
                                    Position = appUser.Position,
                                    ManagerId = appUser.ManagerId,

                                    Id = appUser.Id,
                                    DOA = appUser.DOA,
                                    IsAway = appUser.IsAway,
                                    AwayEndate = appUser.AwayEndate,
                                    AwayStartDate = appUser.AwayStartDate,
                                    DOASetBy = appUser.DOASetBy,
                                    DelegationId = appUser.DelegationId,
                                    // IVMsApprovalLocationId = appUser.IVMsApprovalLocationId


                                }).ToArrayAsync();



            return result;
        }




        public async Task<AppUserDto> UpdateLockCounter(string email)
        {
            var entity = await _dbContext.AppUsers.Where(x => x.Email == email).FirstOrDefaultAsync();
            if (entity != null && entity.LockoutCounter != 3)
            { entity.LockoutCounter++; }

            if (entity.LockoutCounter == 3)
            {
                entity.IsLockedOut = true;
                entity.DateAccountLocked = DateTime.Now;


            }

            entity.ModifiedBy = httpContextService.CurrentUsername();
            entity.ModifiedDate = DateTimeOffset.Now;

            await _dbContext.SaveChangesAsync();


            return new AppUserDto().Assign(entity);
        }

        public async Task<int> ReleaseLockedAccounts()
        {

            var itemsToUpdate = await _dbContext.AppUsers.Where(x => x.LockoutCounter == 3 && x.IsLockedOut == true && (DateTime.Now > x.DateAccountLocked.AddHours(1))).ToListAsync();

            if (itemsToUpdate.Count() > 0)
            {
                foreach (var item in itemsToUpdate)
                {
                    item.LockoutCounter = 0;
                    item.IsLockedOut = false;
                    item.ReleasedDate = DateTime.Now;
                    item.Message = $"Account Unlocked at {DateTime.Now}";
                }
            }


            var result = await _dbContext.SaveChangesAsync();

            return result;
        }

        public async Task<AppUserDto> UpdateLastLogin(string email)
        {
            var entity = await _dbContext.AppUsers.Where(x => x.Email == email).FirstOrDefaultAsync();

            if (entity != null)
            {
                entity.LastLogin = DateTime.Now;

            }

            entity.ModifiedBy = httpContextService.CurrentUsername();
            entity.ModifiedDate = DateTimeOffset.Now;

            await _dbContext.SaveChangesAsync();


            return new AppUserDto().Assign(entity);
        }

        public async Task<AppUserDto[]> GetByIds(string[] Ids)
        {


            var result = (from appUser in _dbContext.Set<AppUser>()
                          join function in _dbContext.Set<Function>()
                          on appUser.FunctionId equals function.Id

                          //join role in _dbContext.Set<Role>()
                          //on appUser.RoleId equals role.Id

                          join location in _dbContext.Set<Location>()
                        on appUser.LocationId equals location.Id

                          join functions in _dbContext.Set<Function>()
                          on appUser.FunctionId equals functions.Id into ps
                          from functions in ps.DefaultIfEmpty()


                          where Ids.Contains(appUser.Id)


                          select new AppUserDto
                          {
                              FunctionName = function.Name,
                              FunctionId = function.Id,

                              //     RoleId = role.Id,
                              //   RoleName = role.RoleName,
                              Email = appUser.Email,
                              PhoneNumber = appUser.PhoneNumber,
                              LastName = appUser.LastName,
                              FirstName = appUser.FirstName,
                              IsSuperAdmin = appUser.IsSuperAdmin,
                              Id = appUser.Id,
                              LocationId = appUser.LocationId,
                              LocationName = location.Name,

                              ManagerId = appUser.ManagerId,
                              MustChangePassword = appUser.MustChangePassword,
                              LockoutCounter = appUser.LockoutCounter,
                              IsLockedOut = appUser.IsLockedOut,
                              LastLogin = appUser.LastLogin,
                              DateAccountLocked = appUser.DateAccountLocked,
                              DOA = appUser.DOA,
                              IsAway = appUser.IsAway,
                              AwayEndate = appUser.AwayEndate,
                              AwayStartDate = appUser.AwayStartDate,
                              DOASetBy = appUser.DOASetBy,
                              DelegationId = appUser.DelegationId,
                              //  IVMsApprovalLocationId = appUser.IVMsApprovalLocationId



                          }).AsEnumerable().OrderBy(x => x.LastName).ToArray();


            if (result.Count() <= 0)
                return Array.Empty<AppUserDto>();

            return result;

        }


        //public async Task<List<AppUserDto>> GetUsersByIVMSLocation(long locationId)
        //{


        //    var result = (from appUser in _dbContext.Set<AppUser>()
        //                  join function in _dbContext.Set<Function>()
        //                  on appUser.FunctionId equals function.Id

        //                  //join role in _dbContext.Set<Role>()
        //                  //on appUser.RoleId equals role.Id

        //                  join location in _dbContext.Set<Location>()
        //                on appUser.LocationId equals location.Id

        //                  join functions in _dbContext.Set<Function>()
        //                  on appUser.FunctionId equals functions.Id into ps
        //                  from functions in ps.DefaultIfEmpty()


        //                  where appUser.IVMsApprovalLocationId== locationId


        //                  select new AppUserDto
        //                  {
        //                      FunctionName = function.Name,
        //                      FunctionId = function.Id,

        //                      //     RoleId = role.Id,
        //                      //   RoleName = role.RoleName,
        //                      Email = appUser.Email,
        //                      PhoneNumber = appUser.PhoneNumber,
        //                      LastName = appUser.LastName,
        //                      FirstName = appUser.FirstName,
        //                      IsSuperAdmin = appUser.IsSuperAdmin,
        //                      Id = appUser.Id,
        //                      LocationId = appUser.LocationId,
        //                      LocationName = location.Name,

        //                      ManagerId = appUser.ManagerId,
        //                      MustChangePassword = appUser.MustChangePassword,
        //                      LockoutCounter = appUser.LockoutCounter,
        //                      IsLockedOut = appUser.IsLockedOut,
        //                      LastLogin = appUser.LastLogin,
        //                      DateAccountLocked = appUser.DateAccountLocked,
        //                      DOA = appUser.DOA,
        //                      IsAway = appUser.IsAway,
        //                      AwayEndate = appUser.AwayEndate,
        //                      AwayStartDate = appUser.AwayStartDate,
        //                      DOASetBy = appUser.DOASetBy,
        //                      DelegationId = appUser.DelegationId,
        //                      //IVMsApprovalLocationId =appUser.IVMsApprovalLocationId



        //                  }).AsEnumerable().OrderBy(x => x.LastName).ToList();


        //    if (result.Count() <= 0)
        //        return Array.Empty<AppUserDto>().ToList();

        //    return result;

        //}

    }
}