

using MechanicShop.Contracts.Common;
using System.ComponentModel.DataAnnotations;

namespace MechanicShop.Contracts.Requests.WorkOrder
{
    public class UpdateWorkOrderStateRequest
    {
        [Required(ErrorMessage ="Error ,Must have status")]
      public  UpdateWorkOrderState State {  get; set; }
    }
}
