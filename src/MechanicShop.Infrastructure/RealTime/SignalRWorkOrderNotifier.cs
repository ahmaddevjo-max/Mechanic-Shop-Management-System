using MechanicShop.Application.Common.Interfaces;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Infrastructure.RealTime
{
    public class SignalRWorkOrderNotifier(IHubContext<WorkOrderHub> hubContext) : IWorkOrderNotifier
    {
        public Task NotifyWorkOrdersChangedAsync(CancellationToken ct = default) =>
             hubContext.Clients.All.SendAsync("WorkOrdersChanged",cancellationToken: ct);
    }
}
