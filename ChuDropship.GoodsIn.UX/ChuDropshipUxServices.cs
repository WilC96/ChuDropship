using Blazored.LocalStorage;
using Blazored.Toast;
using Microsoft.Extensions.DependencyInjection;
using ChuDropship.GoodsIn.BL;
using Shared.StateContainers.GoodsIn;

namespace ChuDropship.UX;

public static class ChuDropshipUxServices
{
    public static void RegisterChuDropshipUxServices(this IServiceCollection services)
    {
        services.AddBlazoredLocalStorage();
        services.AddBlazoredToast();
        services.AddScoped<StateContainer>();
        services.AddScoped<IDeliveryService, DeliveryService>();
    }
}
