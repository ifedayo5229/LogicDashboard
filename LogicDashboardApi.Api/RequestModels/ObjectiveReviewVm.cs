using System;

namespace LogicDashboardApi.API.RequestModels
{
    public class ObjectiveReviewVm:Model
    {
        public long ObjectiveId { get; set; }
        public DateTime? ReviewDate { get; set; }
        public string ProgressNotes { get; set; }
        public string ObjectiveReviewRating { get; set; }
      

    }
}
