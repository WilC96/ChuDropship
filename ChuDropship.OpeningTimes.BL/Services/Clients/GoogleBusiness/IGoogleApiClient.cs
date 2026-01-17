using Shared.Model.BigCommerce.OpeningTimes;

namespace ChuDropship.OpeningTimes.BL.Services.Clients.GoogleBusiness;

public interface IGoogleApiClient
{
    bool PatchOpeningHours(Location location);
    bool PatchHeadOfficeOpeningHoursTest(Location location);
}
