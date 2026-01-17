using Google.Apis.Auth.OAuth2;
using Google.Apis.MyBusinessAccountManagement.v1;
using Google.Apis.MyBusinessBusinessInformation.v1;
using Google.Apis.Services;
using ChuDropship.OpeningTimes.BL.Helpers;
using Serilog;
using Shared.Model.BigCommerce.OpeningTimes;
using Shared.Model.StoreCodes;
using System.Text.Json;

namespace ChuDropship.OpeningTimes.BL.Services.Clients.GoogleBusiness;

public class GoogleApiClient : IGoogleApiClient
{
    private readonly ServiceAccountCredential _serviceAccountCredential;

    public GoogleApiClient()
    {
        _serviceAccountCredential = GetServiceAccountCredentials();
    }

    private static ServiceAccountCredential GetServiceAccountCredentials()
    {
        Log.Information("Getting service account authorisation from Google...");
        using var stream = new FileStream("openinghoursSA-123.json", FileMode.Open, FileAccess.Read);

        return ServiceAccountCredential.FromServiceAccountData(stream);
    }


    public bool PatchOpeningHours(Location location)
    {
        if (string.IsNullOrEmpty(location.Label))
        {
            Log.Error($"Should never happen - No label for current location address: {location.Address}");
            return false;
        }

        using var gmbManagementService = GetGmbManagementService();
        using var gmbInformationService = GetGmbInformationService();

        var allGoogleLocations = GetAllLocationsFromAccount(gmbManagementService, gmbInformationService);
        var googleLocation = GetGoogleLocation(allGoogleLocations, location);

        if (googleLocation is null)
        {
            Log.Error($"Error fetching google location with location: {location.Label}");
            return false;
        }

        var requestBodyForRegularAndSpecialHours = GenerateRequestBody(googleLocation, location);

        var patchRequestQuery = gmbInformationService.Locations.Patch(requestBodyForRegularAndSpecialHours, googleLocation.Name);
        patchRequestQuery.UpdateMask = "specialHours,regularHours";

        var patchResponseRegularHours = patchRequestQuery.Execute();

        return true;
    }


    public bool PatchHeadOfficeOpeningHoursTest(Location location)
    {
        if (string.IsNullOrEmpty(location.Label))
        {
            Log.Error($"Should never happen - No label for current location address: {location.Address}");
            return false;
        }

        using var gmbManagementService = GetGmbManagementService();
        using var gmbInformationService = GetGmbInformationService();

        var allGoogleLocations = GetAllLocationsFromAccount(gmbManagementService, gmbInformationService);

        var headOfficeGoogleLocationForTesting = allGoogleLocations.FirstOrDefault(l => l.StoreCode.Equals("chu1"));

        if (headOfficeGoogleLocationForTesting is null)
        {
            Log.Error($"Error fetching google location with location: {location.Label}");
            return false;
        }

        var requestBodyForRegularAndSpecialHours = GenerateRequestBody(headOfficeGoogleLocationForTesting, location);

        // Resets the head office to default (no regular or special hours)
        requestBodyForRegularAndSpecialHours.RegularHours = null;
        requestBodyForRegularAndSpecialHours.SpecialHours = null;
        // End of reset

        Log.Information("Patching head office for test with default values");

        var patchRequestQueryRegularHours = gmbInformationService.Locations.Patch(requestBodyForRegularAndSpecialHours, headOfficeGoogleLocationForTesting.Name);
        patchRequestQueryRegularHours.UpdateMask = "specialHours,regularHours";

        var patchResponseRegularHours = patchRequestQueryRegularHours.Execute();

        return true;
    }

    private static Google.Apis.MyBusinessBusinessInformation.v1.Data.Location? GetGoogleLocation(
        List<Google.Apis.MyBusinessBusinessInformation.v1.Data.Location> allGoogleLocations,
        Location location)
    {
        var allLocationsWithStoreCode = allGoogleLocations.Where(l => !string.IsNullOrEmpty(l.StoreCode)).ToList();

        var locationStoreCode = StoreIpHelper.BranchNameFromCode(location.Label!);

        if (string.IsNullOrEmpty(locationStoreCode))
        {
            Log.Error($"No matching store code for current location: {location.Label}");
            return null;
        }

        return allLocationsWithStoreCode.FirstOrDefault(l => l.StoreCode.Contains(locationStoreCode));
    }


    private List<Google.Apis.MyBusinessBusinessInformation.v1.Data.Location> GetAllLocationsFromAccount(
        MyBusinessAccountManagementService gmbManagementService,
        MyBusinessBusinessInformationService gmbInformationService)
    {
        const string mainAccountId = "102910674384341376133";

        var allGoogleAccounts = gmbManagementService.Accounts.List().Execute();
        var mainGoogleAccount = allGoogleAccounts.Accounts
            .FirstOrDefault(a => a.Name.Contains(mainAccountId));

        if (mainGoogleAccount is null)
        {
            Log.Error($"Could not find account for given id: {mainAccountId}");
            return new List<Google.Apis.MyBusinessBusinessInformation.v1.Data.Location>();
        }

        var accountLocationsQuery = gmbInformationService
            .Accounts.Locations.List(mainGoogleAccount.Name);

        string readMask = "name,metadata,openInfo,profile,title,labels,storeCode,storefrontAddress,regularHours,specialHours,moreHours";
        accountLocationsQuery.ReadMask = readMask;

        // If over 100 stores, loop using NextPageToken as provided
        accountLocationsQuery.PageSize = 100;

        var accountLocationsResponse = accountLocationsQuery.Execute();
        var allLocationsFromResponse = accountLocationsResponse.Locations.ToList();

        if (allLocationsFromResponse.Any())
        {
            Log.Information($"{allLocationsFromResponse.Count} Locations found for account with id: {mainAccountId}");
        }
        else
        {
            Log.Error($"No locations found for account with id: {mainAccountId}");
        }

        return allLocationsFromResponse;
    }

    protected virtual MyBusinessAccountManagementService GetGmbManagementService()
    {
        return new MyBusinessAccountManagementService(new BaseClientService.Initializer()
        {
            HttpClientInitializer = _serviceAccountCredential
        });
    }

    protected virtual MyBusinessBusinessInformationService GetGmbInformationService()
    {
        return new MyBusinessBusinessInformationService(new BaseClientService.Initializer()
        {
            HttpClientInitializer = _serviceAccountCredential
        });
    }

    private static Google.Apis.MyBusinessBusinessInformation.v1.Data.Location GenerateRequestBody(
        Google.Apis.MyBusinessBusinessInformation.v1.Data.Location googleLocation,
        Location location)
    {
        var googleLocationToClone = JsonSerializer.Serialize(googleLocation);
        var googleLocationClone = JsonSerializer.Deserialize<Google.Apis.MyBusinessBusinessInformation.v1.Data.Location>(googleLocationToClone)!;

        var timePeriodsList = googleLocationClone.RegularHours is null ?
            new List<Google.Apis.MyBusinessBusinessInformation.v1.Data.TimePeriod>() :
            googleLocationClone.RegularHours.Periods.ToList();

        if (timePeriodsList.Any())
        {
            for (int i = timePeriodsList.Count - 1; i >= 0; i--)
            {
                switch (timePeriodsList[i].OpenDay)
                {
                    case "MONDAY":
                        if (location.OperatingHours.Monday!.Open)
                        {
                            GoogleBusinessHoursMapper.HandleTimePeriodMonday(timePeriodsList[i], timePeriodsList, location);
                        }
                        else
                        {
                            timePeriodsList.RemoveAt(i);
                        }
                        break;
                    case "TUESDAY":
                        if (location.OperatingHours.Tuesday!.Open)
                        {
                            GoogleBusinessHoursMapper.HandleTimePeriodTuesday(timePeriodsList[i], timePeriodsList, location);
                        }
                        else
                        {
                            timePeriodsList.RemoveAt(i);
                        }
                        break;
                    case "WEDNESDAY":
                        if (location.OperatingHours.Wednesday!.Open)
                        {
                            GoogleBusinessHoursMapper.HandleTimePeriodWednesday(timePeriodsList[i], timePeriodsList, location);
                        }
                        else
                        {
                            timePeriodsList.RemoveAt(i);
                        }
                        break;
                    case "THURSDAY":
                        if (location.OperatingHours.Thursday!.Open)
                        {
                            GoogleBusinessHoursMapper.HandleTimePeriodThursday(timePeriodsList[i], timePeriodsList, location);
                        }
                        else
                        {
                            timePeriodsList.RemoveAt(i);
                        }
                        break;
                    case "FRIDAY":
                        if (location.OperatingHours.Friday!.Open)
                        {
                            GoogleBusinessHoursMapper.HandleTimePeriodFriday(timePeriodsList[i], timePeriodsList, location);
                        }
                        else
                        {
                            timePeriodsList.RemoveAt(i);
                        }
                        break;
                    case "SATURDAY":
                        if (location.OperatingHours.Saturday!.Open)
                        {
                            GoogleBusinessHoursMapper.HandleTimePeriodSaturday(timePeriodsList[i], timePeriodsList, location);
                        }
                        else
                        {
                            timePeriodsList.RemoveAt(i);
                        }
                        break;
                    case "SUNDAY":
                        if (location.OperatingHours.Sunday!.Open)
                        {
                            GoogleBusinessHoursMapper.HandleTimePeriodSunday(timePeriodsList[i], timePeriodsList, location);
                        }
                        else
                        {
                            timePeriodsList.RemoveAt(i);
                        }
                        break;
                }
            }
        }
        else
        {
            if (location.OperatingHours.Monday!.Open)
            {
                GoogleBusinessHoursMapper.HandleNewTimePeriodMonday(timePeriodsList, location);
            }
            if (location.OperatingHours.Tuesday!.Open)
            {
                GoogleBusinessHoursMapper.HandleNewTimePeriodTuesday(timePeriodsList, location);
            }
            if (location.OperatingHours.Wednesday!.Open)
            {
                GoogleBusinessHoursMapper.HandleNewTimePeriodWednesday(timePeriodsList, location);
            }
            if (location.OperatingHours.Thursday!.Open)
            {
                GoogleBusinessHoursMapper.HandleNewTimePeriodThursday(timePeriodsList, location);
            }
            if (location.OperatingHours.Friday!.Open)
            {
                GoogleBusinessHoursMapper.HandleNewTimePeriodFriday(timePeriodsList, location);
            }
            if (location.OperatingHours.Saturday!.Open)
            {
                GoogleBusinessHoursMapper.HandleNewTimePeriodSaturday(timePeriodsList, location);
            }
            if (location.OperatingHours.Sunday!.Open)
            {
                GoogleBusinessHoursMapper.HandleNewTimePeriodSunday(timePeriodsList, location);
            }

            googleLocationClone.RegularHours = new Google.Apis.MyBusinessBusinessInformation.v1.Data.BusinessHours();
        }

        googleLocationClone.RegularHours!.Periods = timePeriodsList;

        var newSpecialHourPeriods = googleLocationClone.SpecialHours is null ?
            new List<Google.Apis.MyBusinessBusinessInformation.v1.Data.SpecialHourPeriod>() :
            googleLocationClone.SpecialHours.SpecialHourPeriods.ToList();

        googleLocationClone.SpecialHours ??= new Google.Apis.MyBusinessBusinessInformation.v1.Data.SpecialHours();


        foreach (var bigCommerceSpecialHours in location.SpecialHours)
        {
            var dateSplit = bigCommerceSpecialHours.Date!.Split("/");

            var googleDate = new Google.Apis.MyBusinessBusinessInformation.v1.Data.Date()
            {
                Day = int.Parse(dateSplit[0]),
                Month = int.Parse(dateSplit[1]),
                Year = int.Parse(dateSplit[2][..^9]),
            };

            var newSpecialHourPeriod = new Google.Apis.MyBusinessBusinessInformation.v1.Data.SpecialHourPeriod();
            newSpecialHourPeriod.StartDate = googleDate;
            newSpecialHourPeriod.EndDate = googleDate;

            if (bigCommerceSpecialHours.Open)
            {
                newSpecialHourPeriod.Closed = false;

                newSpecialHourPeriod.CloseTime = new Google.Apis.MyBusinessBusinessInformation.v1.Data.TimeOfDay()
                {
                    Hours = int.Parse(bigCommerceSpecialHours.Closing![..^3]),
                    Minutes = int.Parse(bigCommerceSpecialHours.Closing![3..]),
                };

                newSpecialHourPeriod.OpenTime = new Google.Apis.MyBusinessBusinessInformation.v1.Data.TimeOfDay()
                {
                    Hours = int.Parse(bigCommerceSpecialHours.Opening![..^3]),
                    Minutes = int.Parse(bigCommerceSpecialHours.Opening![3..]),
                };
            }
            else
            {
                newSpecialHourPeriod.Closed = true;
            }

            newSpecialHourPeriods.Add(newSpecialHourPeriod);
        }

        googleLocationClone.SpecialHours.SpecialHourPeriods = newSpecialHourPeriods;

        return googleLocationClone;
    }
}
