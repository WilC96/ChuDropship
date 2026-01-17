using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ChuDropship.Client.BigCommerce;
using ChuDropship.OpeningTimes.BL.Services.Clients.GoogleBusiness;
using ChuDropship.OpeningTimes.BL.Services.Clients.Requestors;

namespace ChuDropship.Tests.Integration;

public sealed class GoogleApiShould
{
    private ServiceCollection? _collection;
    private ServiceProvider? _provider;

    private ILocationClient? _locationClient;
    private IGoogleApiUserAccountClient? _googleApiUserAccountClient;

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
            .Configure<StoreConfiguration>(baseAppSettings.GetSection("BigCommerce").GetSection("Stores:0"))
            .Configure<GoogleApiConfiguration>(baseAppSettings.GetSection("GoogleApi"));


        _collection.AddTransient<IBigCommerceHttpClient, BigCommerceHttpClient>();
        _collection.AddTransient<ILocationClient, LocationClient>();
        _collection.AddTransient<IGoogleApiUserAccountClient, GoogleApiUserAccountClient>();

        _provider = _collection.BuildServiceProvider();

        _locationClient = _provider.GetService<ILocationClient>()!;
        _googleApiUserAccountClient = _provider.GetService<IGoogleApiUserAccountClient>()!;
    }

    [Test]
    [Ignore("Google api needs review")]
    public async ValueTask GetLocationsAsyncShould()
    {
        var locationsLive = await _locationClient!.GetLocationsAsync(CancellationToken.None);

        var anyValidLocation = locationsLive!.FirstOrDefault(l =>
        {
            var isParseSuccess = int.TryParse(l.Code, out int codeAsInt);

            if (isParseSuccess && codeAsInt > 0 && codeAsInt < 201)
            {
                return true;
            }

            return false;
        });

        Assert.That(anyValidLocation, !Is.Null);

        var isPatchSuccessful = _googleApiUserAccountClient!.PatchHeadOfficeOpeningHoursTest(anyValidLocation);

        Assert.That(isPatchSuccessful, Is.True);
    }
}
