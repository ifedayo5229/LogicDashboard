using System;
using System.Collections.Generic;

namespace LogicDashboardApi.API.RequestModels
{
    public class CreateReviewVm :Model
    {
        public long PIPId { get; set; }
        public DateTime ReviewDate { get; set; }
        public string Achievement { get; set; }
        public string LineManagerEmail { get; set; }
        public string Decision { get; set; }
        public List<ObjectiveReviewVm> ObjectiveReviews { get; set; }


    }

}
