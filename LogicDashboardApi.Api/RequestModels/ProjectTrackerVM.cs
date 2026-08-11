using System;

namespace LogicDashboardApi.Api.RequestModels
{
    public class ProjectTrackerVM
    {
        public long Id { get; set; }

        public int TrackFunctionId { get; set; }

        public string TrackFunctionName { get; set; }

        public int ProcessDiscovery { get; set; }

        public int BluePrintDiscovery { get; set; }

        public int ProductDesign { get; set; }

        public int ProductDevelopment { get; set; }

        public int Uat { get; set; }

        public int TrialOperation { get; set; }

        public string ModifiedBy { get; set; }

        public DateTime ModifiedDate { get; set; }

        public string LatestComment { get; set; }

    }

    public class StreamFlowVM
    {
        public long Id { get; set; }
        public long StreamId { get; set; }
        public string StreamName { get; set; }
        public string Status { get; set; }
        public string LatestUpdate { get; set; }
        public string LatestNextStep { get; set; }
        public string ModifiedBy { get; set; }
    }

    public class CreateStreamVM
    {
        public string Name { get; set; }
        public string Status { get; set; }
        public string LatestUpdate { get; set; }
        public string LatestNextStep { get; set; }
        public string ModifiedBy { get; set; }
    }
   
}
