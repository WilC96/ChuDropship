using Google.Apis.Auth.OAuth2;
using Google.Apis.MyBusinessAccountManagement.v1;
using Google.Apis.MyBusinessBusinessInformation.v1;
using Google.Apis.Services;
using Microsoft.Extensions.Options;

namespace ChuDropship.OpeningTimes.BL.Services.Clients.GoogleBusiness;

public sealed class GoogleApiUserAccountClient : GoogleApiClient, IGoogleApiUserAccountClient
{
    private readonly GoogleApiConfiguration? _googleApiConfiguration;
    private readonly UserCredential _userCredential;

    public GoogleApiUserAccountClient(IOptions<GoogleApiConfiguration> configuration)
    {
        _googleApiConfiguration = configuration.Value;
        _userCredential = Login(_googleApiConfiguration.ClientId!, _googleApiConfiguration.ClientSecret!);
    }

    private static UserCredential Login(string clientId, string clientSecret)
    {
        ClientSecrets credential = new()
        {
            ClientId = clientId,
            ClientSecret = clientSecret
        };

        return GoogleWebAuthorizationBroker.AuthorizeAsync(credential,
            new[] {
            "https://www.googleapis.com/auth/business.manage"
            },
            "opening hours api",
            CancellationToken.None).Result;
    }

    protected override MyBusinessAccountManagementService GetGmbManagementService()
    {
        return new MyBusinessAccountManagementService(new BaseClientService.Initializer()
        {
            HttpClientInitializer = _userCredential
        });
    }

    protected override MyBusinessBusinessInformationService GetGmbInformationService()
    {
        return new MyBusinessBusinessInformationService(new BaseClientService.Initializer()
        {
            HttpClientInitializer = _userCredential
        });
    }
}
