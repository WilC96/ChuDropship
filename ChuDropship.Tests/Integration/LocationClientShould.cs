using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using ChuDropship.OpeningTimes.BL.Services.Clients.Requestors;
using ChuDropship.Client.BigCommerce;
using Microsoft.Extensions.Http.Resilience;
using Polly;

namespace ChuDropship.Tests.Integration;

public sealed class LocationClientShould
{
    private ServiceCollection? _collection;
    private ServiceProvider? _provider;

    private ILocationClient? _locationClient;

    [SetUp]
    public void Setup()
    {
        var baseAppSettings = new ConfigurationBuilder()
                 .SetBasePath(Directory.GetCurrentDirectory())
                 .AddJsonFile("appsettings.json")
                 .Build();

        _collection = new ServiceCollection();
        _collection
            .AddOptions()
            .Configure<StoreConfiguration>(baseAppSettings.GetSection("BigCommerce").GetSection("Stores:0"));

        _collection.AddTransient<IBigCommerceHttpClient, BigCommerceHttpClient>();
        _collection.AddTransient<ILocationClient, LocationClient>();

        _collection.AddHttpClient<IBigCommerceHttpClient, BigCommerceHttpClient>((sp, client) =>
        {
            client.Timeout = TimeSpan.FromSeconds(120);
            client.BaseAddress = new Uri(sp.GetService<IOptions<StoreConfiguration>>()!.Value.BaseUri!);
        })
            .AddResilienceHandler("BigCommerceTestClientPolicy", builder =>
        {
            builder.AddRetry(new HttpRetryStrategyOptions
            {
                MaxRetryAttempts = 2,
                Delay = TimeSpan.FromMinutes(2),
                BackoffType = DelayBackoffType.Constant
            });

            builder.AddTimeout(TimeSpan.FromMinutes(2));
        });

        _provider = _collection.BuildServiceProvider();

        _locationClient = _provider.GetService<ILocationClient>()!;
    }

    [Test]
    public async ValueTask GetLocationsAsyncShould()
    {
        var locations = await _locationClient!.GetLocationsAsync(CancellationToken.None);

        if (locations is null)
        {
            Assert.Fail();
        }

        Assert.That(locations!.Any(), Is.True);
    }
}