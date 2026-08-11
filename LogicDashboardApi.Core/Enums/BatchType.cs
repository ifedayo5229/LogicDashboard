using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicDashboardApi.Core.Enums
{
    public enum BatchType
    {
        [Display(Name = "IVMS")]
        IVMS = 1,

        [Display(Name = "Training")]
        Training,

        [Display(Name = "Haulage")]
        Haulage,

        [Display(Name = "Fuel Subsidy")]
        FuelSubsidy,

        [Display(Name = "Truck Intervention")]
        TruckIntervention,

        [Display(Name = "Tyre Intervention")]
        TyreIntervention,
        [Display(Name = "Empty Deployment of Truck")]
        EmptyDeploymentOfTruck,
    }
}
