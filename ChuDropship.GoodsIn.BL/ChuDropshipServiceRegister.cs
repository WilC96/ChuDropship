using Microsoft.Extensions.DependencyInjection;

namespace ChuDropship.GoodsIn.BL;

public static class ChuDropshipServiceRegister
{
    public static void RegisterChuDropshipGoodsInDependencies(this IServiceCollection services)
    {
        services.AddTransient<IBranches, Branches>();
        services.AddTransient<IGoodsInProduct, GoodsInProduct>();
        services.AddTransient<IDespatches, Despatches>();
        services.AddTransient<IEmailer, Emailer>();
        services.AddTransient<IDeliveryConfirmation, DeliveryConfirmation>();
        services.AddTransient<IDeliveryConfirmationEmailer, DeliveryConfirmationEmailer>();
    }
}
