using System;

namespace LogicDashboardApi.API.RequestModels
{
    public class CreateDelegateVM : Model
    {
        public string DOA { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
