using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace LogicDashboardApi.API.RequestModels
{
    public class LocationVm : Model
    {
        public LocationVm()
        {
        }

        [Required(ErrorMessage = "Location name is required")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; }
    }
}
