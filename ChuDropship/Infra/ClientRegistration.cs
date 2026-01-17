using Microsoft.Extensions.Options;
using ChuDropship.Client.BigCommerce;
using ChuDropship.Client.BigCommerce.GraphQL;
using ChuDropship.Client.Interlink;
using System.Net;
using Shared.Model.Core;
using ChuDropship.Client.Api;
using Polly;
using Microsoft.Extensions.Http.Resilience;

namespace ChuDropship.BigCommerceClient;

public static class ClientRegistration
{
    public static WebApplicationBuilder RegisterBigCommerceHttpClient(this WebApplicationBuilder builder)
    {
        builder.Services.AddTransient<IBigCommerceHttpClient, BigCommerceHttpClient>();

        builder.Services.AddHttpClient<IBigCommerceHttpClient, BigCommerceHttpClient>((sp, client) =>
        {
            client.Timeout = TimeSpan.FromSeconds(120);
            client.BaseAddress = new Uri(sp.GetService<IOptions<StoreConfiguration>>()!.Value.BaseUri!);
        })
        .AddResilienceHandler("InterlinkClientPolicy", builder =>
        {
            builder.AddRetry(new HttpRetryStrategyOptions
            {
                MaxRetryAttempts = 2,
                Delay = TimeSpan.FromSeconds(2),
                BackoffType = DelayBackoffType.Exponential
            });

            builder.AddTimeout(TimeSpan.FromMinutes(2));
        });

        return builder;
    }

    public static WebApplicationBuilder RegisterGraphQlLiveHttpClient(this WebApplicationBuilder builder)
    {
        builder.Services.AddTransient<IGraphQlClient, GraphQlClient>();

        builder.Services.AddHttpClient<IGraphQlClient, GraphQlClient>((sp, client) =>
        {
            client.Timeout = TimeSpan.FromSeconds(120);
            client.BaseAddress = new Uri("https://www.ChuDropship.co.uk/graphql");
        })
        .AddResilienceHandler("InterlinkClientPolicy", builder =>
        {
            builder.AddRetry(new HttpRetryStrategyOptions
            {
                MaxRetryAttempts = 2,
                Delay = TimeSpan.FromSeconds(2),
                BackoffType = DelayBackoffType.Exponential
            });

            builder.AddTimeout(TimeSpan.FromMinutes(2));
        });

        return builder;
    }

    public static WebApplicationBuilder RegisterInterlinkHttpClient(this WebApplicationBuilder builder)
    {
        builder.Services.AddTransient<IInterlinkClient, InterlinkClient>();

        builder.Services.AddHttpClient<IInterlinkClient, InterlinkClient>((sp, client) =>
        {
            client.Timeout = TimeSpan.FromSeconds(120);
            client.BaseAddress = new Uri(sp.GetService<IOptions<InternalApiConfiguration>>()!.Value.InterlinkUrl!);
        })
        .AddResilienceHandler("InterlinkClientPolicy", builder =>
        {
            builder.AddRetry(new HttpRetryStrategyOptions
            {
                MaxRetryAttempts = 2,
                Delay = TimeSpan.FromSeconds(2),
                BackoffType = DelayBackoffType.Exponential
            });

            builder.AddTimeout(TimeSpan.FromMinutes(2));
        });

        return builder;
    }

    public static WebApplicationBuilder RegisterChuDropshipCygnusApiClient(this WebApplicationBuilder builder)
    {
        builder.Services.AddTransient<ICygnusOpenApiClient, CygnusOpenApiClient>();

        builder.Services.AddHttpClient<ICygnusOpenApiClient, CygnusOpenApiClient>((sp, client) =>
        {
            HttpClientHandler handler = new()
            {
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
            };

            var cygnusOpenApiConfig = sp.GetService<IOptions<InternalApiConfiguration>>()!.Value;

            client.Timeout = TimeSpan.FromSeconds(120);
            client.BaseAddress = new Uri(sp.GetService<IOptions<InternalApiConfiguration>>()!.Value.CygnusOpenApiBaseUri!);
        })
        .AddResilienceHandler("InterlinkClientPolicy", builder =>
        {
            builder.AddRetry(new HttpRetryStrategyOptions
            {
                MaxRetryAttempts = 2,
                Delay = TimeSpan.FromSeconds(2),
                BackoffType = DelayBackoffType.Exponential
            });

            builder.AddTimeout(TimeSpan.FromMinutes(2));
        });

        return builder;
    }
}
