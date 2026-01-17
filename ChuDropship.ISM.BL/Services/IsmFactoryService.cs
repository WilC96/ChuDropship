using ChuDropship.OpeningTimes.BL.Services.Clients.Requestors;
using ChuDropship.SqlDataAccess.IntranetServer;
using Shared.Model.BigCommerce.OpeningTimes;
using Shared.Model.DTOs.ISM;
using Shared.Model.DTOs.NewDirect;
using Shared.Model.Pages.Returns;
using Shared.Model.SSMS.ISM;
using Shared.Model.SSMS.StockAdjustments;

namespace ChuDropship.ISM.BL.Services;

public interface IIsmFactoryService
{
    // ISM
    ValueTask<List<DirectStoreAddressDto>> GetDeliveryToSelectAsync(CancellationToken ct);

    Location GetHeadOfficeLocation();

    IsmProductLine MapProductTableResponseToIsmProduct(GoodsIn.Entities.Product product);

    BranchStockMovementLineDto MapIsmProductToBranchStockMovementLine(IsmProductLine product, int branchStockMovementHeaderId, string createdBy);


    // RETURNS
    ReturnsHeaderAndLinesForView MapStockAdjustmentHeaderAndLineDtoToReturnHeaderLinesModel(
        StockAdjustmentHeaderDto headerDto,
        StockAdjustmentLineDto lineDto,
        int? linesCount = null);

    ReturnsHeader MapStockAdjustmentHeaderLinesToReturnHeaderModel(
        ReturnsHeaderAndLinesForView dto);

    ReturnsHeader MapStockAdjustmentHeaderDtoToReturnHeaderModel(
        StockAdjustmentHeaderDto dto,
        int? returnLines);

    ReturnsLine MapStockAdjustmentLineDtoToReturnLinesModel(
        StockAdjustmentLineDto dto);

    ReturnsLine MapProductsDtoToReturnLinesModel(
        GoodsIn.Entities.Product dto);
}

public sealed class IsmFactoryService : IIsmFactoryService
{
    private readonly ILocationClient? _locationClient;
    private readonly IBranchTableIntranet _intranetBranchTableService;

    public IsmFactoryService(
        ILocationClient locationClient,
        IBranchTableIntranet intranetBranchTableService)
    {
        _locationClient = locationClient;
        _intranetBranchTableService = intranetBranchTableService;
    }

    public async ValueTask<List<DirectStoreAddressDto>> GetDeliveryToSelectAsync(CancellationToken ct)
    {
        List<DirectStoreAddressDto> result = new();

        var branchTableQueryResponse = await _intranetBranchTableService.GetFromBranchAsync();
        var locationsResponse = _locationClient is null ? null : await _locationClient.GetLocationsAsync(ct, limit: 200, page: 1);

        if (locationsResponse?.Any() ?? false)
        {
            foreach (Location location in locationsResponse!.Where(l => !string.IsNullOrEmpty(l.Label)))
            {
                if (location.Label!.Contains("Default", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (location.Label.Contains("Guildford", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (location.Label.Contains("Shop Stock", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                var correspondingBranchFromIntranetSqlQuery = branchTableQueryResponse?.FirstOrDefault(b => b.BranchId == location.Code);

                result.Add(new()
                {
                    Label = location.Label,
                    Code = location.Code,
                    Address = location.Address,
                    IsBusinessCentral = correspondingBranchFromIntranetSqlQuery?.IsBusinessCentral ?? false
                });
            }
        }

        return result;
    }

    public Location GetHeadOfficeLocation()
    {
        return new()
        {
            Label = "Chu Warehouse",
            Code = "100",
            Address = new LocationAddress
            {
                Address1 = "Chu House, Brunleys",
                Address2 = "Kiln Farm",
                City = "Milton Keynes",
                State = "",
                Zip = "MK11 3HR",
                Email = "post@ChuDropship.co.uk",
                Phone = "",
                GeoCoordinates = new GeoCoordinates
                {
                    Latitude = 52.044912,
                    Longitude = -0.824243
                },
                CountryCode = "GB"
            }
        };
    }

    public IsmProductLine MapProductTableResponseToIsmProduct(GoodsIn.Entities.Product product) => new()
    {
        SKU = product.SKU,
        Barcode = product.Barcode,
        Price = (decimal?)product.Price,
        Gender = product.Gender,
        StyleText = product.StyleText,
        ColourText = product.ColourText,
        SizeText = product.SizeText,
    };

    public BranchStockMovementLineDto MapIsmProductToBranchStockMovementLine(IsmProductLine product, int branchStockMovementHeaderId, string createdBy) => new()
    {
        Id = (int)product.Id!,
        BranchStockMovementHeaderId = branchStockMovementHeaderId,
        Sku = product.SKU,
        Price = product.Price.HasValue ? (decimal?)product.Price.Value : null,
        Qty = product.Qty,
        Info = "New",
        CreatedBy = createdBy,
    };

    // RETURNS
    public ReturnsHeaderAndLinesForView MapStockAdjustmentHeaderAndLineDtoToReturnHeaderLinesModel(
       StockAdjustmentHeaderDto headerDto,
       StockAdjustmentLineDto lineDto,
       int? linesCount = null)
    {
        return new()
        {
            HeaderId = headerDto.Id,
            LineId = lineDto.Id,
            PostingDate = headerDto.PostingDate,
            Description = headerDto.Description,
            Reference = headerDto.Reference,
            StatusId = headerDto.StatusId,
            IsTest = headerDto.IsTest,
            TotalLines = linesCount,
            TotalUnits = null,
            Sku = lineDto.SKU,
            Qty = lineDto.Qty,
            LocationCode = lineDto.LocationCode,
            BinCode = lineDto.BinCode,
            LineNote = lineDto.LineNote,
            Created = headerDto.Created,
            CreatedBy = headerDto.CreatedBy
        };
    }

    public ReturnsHeader MapStockAdjustmentHeaderLinesToReturnHeaderModel(
        ReturnsHeaderAndLinesForView dto)
    {
        return new()
        {
            Id = dto.HeaderId,
            PostingDate = dto.PostingDate,
            Description = dto.Description,
            Reference = dto.Reference,
            StatusId = dto.StatusId,
            Created = dto.Created,
            CreatedBy = dto.CreatedBy,
            Updated = dto.Updated,
            UpdatedBy = dto.UpdatedBy,
            IsTest = dto.IsTest ?? false,
        };
    }

    public ReturnsHeader MapStockAdjustmentHeaderDtoToReturnHeaderModel(
        StockAdjustmentHeaderDto dto,
        int? returnLines)
    {
        return new()
        {
            Id = dto.Id,
            PostingDate = dto.PostingDate,
            Description = dto.Description,
            Reference = dto.Reference,
            StatusId = dto.StatusId,
            Created = dto.Created,
            CreatedBy = dto.CreatedBy,
            Updated = dto.Updated,
            UpdatedBy = dto.UpdatedBy,
            IsTest = dto.IsTest.HasValue ? dto.IsTest.Value : false,
            TotalLines = returnLines ?? 0
        };
    }

    public ReturnsLine MapStockAdjustmentLineDtoToReturnLinesModel(
        StockAdjustmentLineDto dto)
    {
        return new()
        {
            Id = dto.Id,
            HeaderId = dto.HeaderId,
            Qty = dto.Qty,
            Sku = dto.SKU,
            LocationCode = dto.LocationCode,
            BinCode = dto.BinCode,
            LineNote = dto.LineNote,
            Created = dto.Created,
            CreatedBy = dto.CreatedBy,
            Updated = dto.Updated,
            UpdatedBy = dto.UpdatedBy
        };
    }

    public ReturnsLine MapProductsDtoToReturnLinesModel(
        GoodsIn.Entities.Product product)
    {
        return new()
        {
            Sku = product.SKU
        };
    }
}
