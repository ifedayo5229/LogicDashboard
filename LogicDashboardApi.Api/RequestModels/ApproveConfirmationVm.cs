using System.ComponentModel.DataAnnotations;

namespace LogicDashboardApi.API.RequestModels
{
    public class ApproveConfirmationVm:Model
    {
        public long Id { get; set; }
        [Required(ErrorMessage = "Comment is required")]
        public string Comment { get; set; }
    }
}
