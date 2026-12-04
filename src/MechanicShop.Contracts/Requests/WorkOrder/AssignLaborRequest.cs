
using System.ComponentModel.DataAnnotations;

namespace MechanicShop.Contracts.Requests.WorkOrder
{
    public class AssignLaborRequest 
    {

        [Required(ErrorMessage = "LaborId is required.")]
        public Guid LaborId { set; get; }
    }
}
