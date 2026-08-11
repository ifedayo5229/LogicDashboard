namespace LogicDashboardApi.API.RequestModels
{
    public class EditReviewForLMVm
    {
        public long ProbationTargetAndGoalId { get; set; }
        public string LineManagerRating { get; set; }
        public string Outcome { get; set; }
        public string LineManagerComment { get; set; }
    }
}
