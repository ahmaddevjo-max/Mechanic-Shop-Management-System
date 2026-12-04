

using MechanicShop.Contracts.Common;

namespace MechanicShop.Contracts.Requests.WorkOrder
{
    public  class RelocateWorkOrderRequest
    {
        public DateTimeOffset NewStartAtUtc { get; set; }
        public Spot NewSpot { get; set; }
    }
}
