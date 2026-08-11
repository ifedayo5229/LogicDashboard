using System.ComponentModel.DataAnnotations;

namespace LogicDashboardApi.API.RequestModels
{
    public class UserVm : Model
    {
        public UserVm()
        {
        }

        [Required(ErrorMessage = "First name is required")]
        public string FirstName { get; set; }
        [Required(ErrorMessage = "Last name is required")]
        public string LastName { get; set; }
        [Required(ErrorMessage = "Email is required")]
        public string Email { get; set; }
        public string EmployeeId { get; set; }
        public string PhoneNumber { get; set; }
        public string Position { get; set; }
        // public string Password { get; set; }
        public long FunctionId { get; set; }
        public long UnitId { get; set; }
        // public long DesignationId { get; set; }
        //public long RoleId { get; set; }
        //public long[] RoleIds { get; set; }
        public long LocationId { get; set; }

        public string ManagerId { get; set; }
        public bool IsManager { get; set; }

    }
}
