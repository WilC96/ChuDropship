using Microsoft.AspNetCore.Components.Server.Circuits;
using Serilog;
using Shared.StateContainers.UserInfo;

namespace ChuDropship.Infra.Health;

public sealed class CircuitEvents 
    //: CircuitHandler
{
    //private readonly UserInfoStateService? _userInfoStateService;

    //public CircuitEvents(UserInfoStateService? userInfoStateService)
    //{
    //    _userInfoStateService = userInfoStateService;
    //}

    //public override Task OnConnectionDownAsync(Circuit circuit, CancellationToken ct)
    //{
    //    try
    //    {
    //        _userInfoStateService?.OnDisconnect();
    //    }
    //    catch (Exception ex)
    //    {
    //        Log.Warning($"{nameof(OnConnectionDownAsync)} has failed to notify: {ex}");
    //    }

    //    return base.OnCircuitClosedAsync(circuit, ct);
    //}
}
