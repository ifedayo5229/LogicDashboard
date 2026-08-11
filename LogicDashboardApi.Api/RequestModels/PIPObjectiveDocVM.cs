namespace LogicDashboardApi.API.RequestModels
{
    public class PIPObjectiveDocVM
    {

         public long PIPId { get; set; }
        public long PIPReviewId { get; set; }
        public string DocumentName { get; set; }
        public string DocumentContent { get; set; }
        public string ContentType { get; set; }
        public string DocumentDescription { get; set; }
    }
}
