using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LogicDashboardApi.API.RequestModels
{
    public class NewPIPObjectiveVm
    {
        public long PIPId { get; set; }
        [Required(ErrorMessage = "Message is required")]
        public string FocusArea { get; set; }
        [Required(ErrorMessage = "Message is required")]
        public string DevelopmentAction { get; set; }
        [Required(ErrorMessage = "Message is required")]
        public string PerformanceExpectation { get; set; }

        [Required(ErrorMessage = "Message is required")]
        public string Metrics { get; set; }
        public string Timeline { get; set; }
    }

    public class NewMultipleObjectives {
        public List<NewPIPObjectiveVm> objectives { get; set; }

    }
}
