using Shared.Model.DTOs.StoreCodes;

namespace Shared.Model.StoreCodes;

public static class StoreIpHelper
{
    public static string? BranchNameFromCode(string branchCode)
    {
        var branchLocationLabel = branchCode switch
        {
            ConstantStoreCode.Aberdeen => ConstantLabelType.Aberdeen,
            ConstantStoreCode.Ambleside => ConstantLabelType.Ambleside,
            ConstantStoreCode.Bakewell => ConstantLabelType.Bakewell,
            ConstantStoreCode.Bath => ConstantLabelType.Bath,
            ConstantStoreCode.BetwsYCoed => ConstantLabelType.BetwsYCoed,
            ConstantStoreCode.Beverley => ConstantLabelType.Beverley,
            ConstantStoreCode.Brighton => ConstantLabelType.Brighton,
            ConstantStoreCode.Cambridge => ConstantLabelType.Cambridge,
            ConstantStoreCode.Canterbury => ConstantLabelType.Canterbury,
            ConstantStoreCode.Chelmsford => ConstantLabelType.Chelmsford,
            ConstantStoreCode.Chester => ConstantLabelType.Chester,
            ConstantStoreCode.Chichester => ConstantLabelType.Chichester,
            ConstantStoreCode.CoventGarden => ConstantLabelType.CoventGarden,
            ConstantStoreCode.Cowbridge => ConstantLabelType.Cowbridge,
            ConstantStoreCode.Dunster => ConstantLabelType.Dunster,
            ConstantStoreCode.Durham => ConstantLabelType.Durham,
            ConstantStoreCode.Edinburgh => ConstantLabelType.Edinburgh,
            ConstantStoreCode.Exeter => ConstantLabelType.Exeter,
            ConstantStoreCode.Glasgow => ConstantLabelType.Glasgow,
            ConstantStoreCode.Guildford => ConstantLabelType.Guildford,
            ConstantStoreCode.Harrogate => ConstantLabelType.Harrogate,
            ConstantStoreCode.HayOnWye => ConstantLabelType.HayOnWye,
            ConstantStoreCode.HebdenBridge => ConstantLabelType.HebdenBridge,
            ConstantStoreCode.HenleyOnThames => ConstantLabelType.HenleyOnThames,
            ConstantStoreCode.Inverness => ConstantLabelType.Inverness,
            ConstantStoreCode.Keswick => ConstantLabelType.Keswick,
            ConstantStoreCode.KingstonUponThames => ConstantLabelType.KingstonUponThames,
            ConstantStoreCode.Knutsford => ConstantLabelType.Knutsford,
            ConstantStoreCode.LongPreston => ConstantLabelType.LongPreston,
            ConstantStoreCode.Lymington => ConstantLabelType.Lymington,
            ConstantStoreCode.Marlborough => ConstantLabelType.Marlborough,
            ConstantStoreCode.MiltonKeynes => ConstantLabelType.MiltonKeynes,
            ConstantStoreCode.Newcastle => ConstantLabelType.Newcastle,
            ConstantStoreCode.Norwich => ConstantLabelType.Norwich,
            ConstantStoreCode.Nottingham => ConstantLabelType.Nottingham,
            ConstantStoreCode.Oxford => ConstantLabelType.Oxford,
            ConstantStoreCode.Perth => ConstantLabelType.Perth,
            ConstantStoreCode.Preston => ConstantLabelType.Preston,
            ConstantStoreCode.Sheffield => ConstantLabelType.Sheffield,
            ConstantStoreCode.Sherborne => ConstantLabelType.Sherborne,
            ConstantStoreCode.Shipley => ConstantLabelType.Shipley,
            ConstantStoreCode.Shrewsbury => ConstantLabelType.Shrewsbury,
            ConstantStoreCode.Southport => ConstantLabelType.Southport,
            ConstantStoreCode.Stamford => ConstantLabelType.Stamford,
            ConstantStoreCode.StAndrews => ConstantLabelType.StAndrews,
            ConstantStoreCode.StowOnTheWold => ConstantLabelType.StowOnTheWold,
            ConstantStoreCode.StratfordUponAvon => ConstantLabelType.StratfordUponAvon,
            ConstantStoreCode.Swinfen => ConstantLabelType.Swinfen,
            ConstantStoreCode.Trentham => ConstantLabelType.Trentham,
            ConstantStoreCode.Truro => ConstantLabelType.Truro,
            ConstantStoreCode.Wimborne => ConstantLabelType.Wimborne,
            ConstantStoreCode.Winchester => ConstantLabelType.Winchester,
            ConstantStoreCode.Woodbridge => ConstantLabelType.Woodbridge,
            ConstantStoreCode.Worcester => ConstantLabelType.Worcester,
            ConstantStoreCode.York => ConstantLabelType.York,
            _ => null
        };

        if (!string.IsNullOrEmpty(branchLocationLabel))
        {
            return branchLocationLabel;
        }

        return string.Empty;
    }

    public static string? LabelFromIp(string ip, bool justCode = false)
    {
        string? branchCode;

        if (justCode)
        {
            branchCode = ip;
        }
        else
        {
            string[]? branchCodeArray = ip.Split('.');

            if (branchCodeArray.Length != 4)
            {
                return null;
            }

            branchCode = branchCodeArray[2];
        }

        var branchLocationLabel = branchCode switch
        {
            ConstantStoreCode.Aberdeen => ConstantLabelType.Aberdeen,
            ConstantStoreCode.Ambleside => ConstantLabelType.Ambleside,
            ConstantStoreCode.Bakewell => ConstantLabelType.Bakewell,
            ConstantStoreCode.Bath => ConstantLabelType.Bath,
            ConstantStoreCode.BetwsYCoed => ConstantLabelType.BetwsYCoed,
            ConstantStoreCode.Beverley => ConstantLabelType.Beverley,
            ConstantStoreCode.Brighton => ConstantLabelType.Brighton,
            ConstantStoreCode.Cambridge => ConstantLabelType.Cambridge,
            ConstantStoreCode.Canterbury => ConstantLabelType.Canterbury,
            ConstantStoreCode.Chelmsford => ConstantLabelType.Chelmsford,
            ConstantStoreCode.Chester => ConstantLabelType.Chester,
            ConstantStoreCode.Chichester => ConstantLabelType.Chichester,
            ConstantStoreCode.CoventGarden => ConstantLabelType.CoventGarden,
            ConstantStoreCode.Cowbridge => ConstantLabelType.Cowbridge,
            ConstantStoreCode.Dunster => ConstantLabelType.Dunster,
            ConstantStoreCode.Durham => ConstantLabelType.Durham,
            ConstantStoreCode.Edinburgh => ConstantLabelType.Edinburgh,
            ConstantStoreCode.Exeter => ConstantLabelType.Exeter,
            ConstantStoreCode.Glasgow => ConstantLabelType.Glasgow,
            ConstantStoreCode.Guildford => ConstantLabelType.Guildford,
            ConstantStoreCode.Harrogate => ConstantLabelType.Harrogate,
            ConstantStoreCode.HayOnWye => ConstantLabelType.HayOnWye,
            ConstantStoreCode.HebdenBridge => ConstantLabelType.HebdenBridge,
            ConstantStoreCode.HenleyOnThames => ConstantLabelType.HenleyOnThames,
            ConstantStoreCode.Inverness => ConstantLabelType.Inverness,
            ConstantStoreCode.Keswick => ConstantLabelType.Keswick,
            ConstantStoreCode.KingstonUponThames => ConstantLabelType.KingstonUponThames,
            ConstantStoreCode.Knutsford => ConstantLabelType.Knutsford,
            ConstantStoreCode.LongPreston => ConstantLabelType.LongPreston,
            ConstantStoreCode.Lymington => ConstantLabelType.Lymington,
            ConstantStoreCode.Marlborough => ConstantLabelType.Marlborough,
            ConstantStoreCode.MiltonKeynes => ConstantLabelType.MiltonKeynes,
            ConstantStoreCode.Newcastle => ConstantLabelType.Newcastle,
            ConstantStoreCode.Norwich => ConstantLabelType.Norwich,
            ConstantStoreCode.Nottingham => ConstantLabelType.Nottingham,
            ConstantStoreCode.Oxford => ConstantLabelType.Oxford,
            ConstantStoreCode.Perth => ConstantLabelType.Perth,
            ConstantStoreCode.Preston => ConstantLabelType.Preston,
            ConstantStoreCode.Sheffield => ConstantLabelType.Sheffield,
            ConstantStoreCode.Sherborne => ConstantLabelType.Sherborne,
            ConstantStoreCode.Shipley => ConstantLabelType.Shipley,
            ConstantStoreCode.Shrewsbury => ConstantLabelType.Shrewsbury,
            ConstantStoreCode.Southport => ConstantLabelType.Southport,
            ConstantStoreCode.Stamford => ConstantLabelType.Stamford,
            ConstantStoreCode.StAndrews => ConstantLabelType.StAndrews,
            ConstantStoreCode.StowOnTheWold => ConstantLabelType.StowOnTheWold,
            ConstantStoreCode.StratfordUponAvon => ConstantLabelType.StratfordUponAvon,
            ConstantStoreCode.Swinfen => ConstantLabelType.Swinfen,
            ConstantStoreCode.Trentham => ConstantLabelType.Trentham,
            ConstantStoreCode.Truro => ConstantLabelType.Truro,
            ConstantStoreCode.Wimborne => ConstantLabelType.Wimborne,
            ConstantStoreCode.Winchester => ConstantLabelType.Winchester,
            ConstantStoreCode.Woodbridge => ConstantLabelType.Woodbridge,
            ConstantStoreCode.Worcester => ConstantLabelType.Worcester,
            ConstantStoreCode.York => ConstantLabelType.York,
            _ => null
        };

        if (branchLocationLabel is not null)
        {
            return branchLocationLabel;
        }

        var branchCodeAsInt = int.Parse(branchCode);

        if (0 <= branchCodeAsInt && branchCodeAsInt <= 17)
        {
            return ConstantLabelType.HeadOffice;
        }

        return null;
    }

    public static Dictionary<string, string> GetBranchNames()
    {
        return new Dictionary<string, string>
        {
            { ConstantStoreCode.Aberdeen, ConstantLabelType.Aberdeen },
            { ConstantStoreCode.Ambleside, ConstantLabelType.Ambleside },
            { ConstantStoreCode.Bakewell, ConstantLabelType.Bakewell },
            { ConstantStoreCode.Bath, ConstantLabelType.Bath },
            { ConstantStoreCode.BetwsYCoed, ConstantLabelType.BetwsYCoed },
            { ConstantStoreCode.Beverley, ConstantLabelType.Beverley },
            { ConstantStoreCode.Brighton, ConstantLabelType.Brighton },
            { ConstantStoreCode.Cambridge, ConstantLabelType.Cambridge },
            { ConstantStoreCode.Canterbury, ConstantLabelType.Canterbury },
            { ConstantStoreCode.Chelmsford, ConstantLabelType.Chelmsford },
            { ConstantStoreCode.Chester, ConstantLabelType.Chester },
            { ConstantStoreCode.Chichester, ConstantLabelType.Chichester },
            { ConstantStoreCode.CoventGarden, ConstantLabelType.CoventGarden },
            { ConstantStoreCode.Cowbridge, ConstantLabelType.Cowbridge },
            { ConstantStoreCode.Dunster, ConstantLabelType.Dunster },
            { ConstantStoreCode.Durham, ConstantLabelType.Durham },
            { ConstantStoreCode.Edinburgh, ConstantLabelType.Edinburgh },
            { ConstantStoreCode.Exeter, ConstantLabelType.Exeter },
            { ConstantStoreCode.Glasgow, ConstantLabelType.Glasgow },
            { ConstantStoreCode.Guildford, ConstantLabelType.Guildford },
            { ConstantStoreCode.Harrogate, ConstantLabelType.Harrogate },
            { ConstantStoreCode.HayOnWye, ConstantLabelType.HayOnWye },
            { ConstantStoreCode.HebdenBridge, ConstantLabelType.HebdenBridge },
            { ConstantStoreCode.HenleyOnThames, ConstantLabelType.HenleyOnThames },
            { ConstantStoreCode.Inverness, ConstantLabelType.Inverness },
            { ConstantStoreCode.Keswick, ConstantLabelType.Keswick },
            { ConstantStoreCode.KingstonUponThames, ConstantLabelType.KingstonUponThames },
            { ConstantStoreCode.Knutsford, ConstantLabelType.Knutsford },
            { ConstantStoreCode.LongPreston, ConstantLabelType.LongPreston },
            { ConstantStoreCode.Lymington, ConstantLabelType.Lymington },
            { ConstantStoreCode.Marlborough, ConstantLabelType.Marlborough },
            { ConstantStoreCode.MiltonKeynes, ConstantLabelType.MiltonKeynes },
            { ConstantStoreCode.Newcastle, ConstantLabelType.Newcastle },
            { ConstantStoreCode.Norwich, ConstantLabelType.Norwich },
            { ConstantStoreCode.Nottingham, ConstantLabelType.Nottingham },
            { ConstantStoreCode.Oxford, ConstantLabelType.Oxford },
            { ConstantStoreCode.Perth, ConstantLabelType.Perth },
            { ConstantStoreCode.Preston, ConstantLabelType.Preston },
            { ConstantStoreCode.Sheffield, ConstantLabelType.Sheffield },
            { ConstantStoreCode.Sherborne, ConstantLabelType.Sherborne },
            { ConstantStoreCode.Shipley, ConstantLabelType.Shipley },
            { ConstantStoreCode.Shrewsbury, ConstantLabelType.Shrewsbury },
            { ConstantStoreCode.Southport, ConstantLabelType.Southport },
            { ConstantStoreCode.Stamford, ConstantLabelType.Stamford },
            { ConstantStoreCode.StAndrews, ConstantLabelType.StAndrews },
            { ConstantStoreCode.StowOnTheWold, ConstantLabelType.StowOnTheWold },
            { ConstantStoreCode.StratfordUponAvon, ConstantLabelType.StratfordUponAvon },
            { ConstantStoreCode.Swinfen, ConstantLabelType.Swinfen },
            { ConstantStoreCode.Trentham, ConstantLabelType.Trentham },
            { ConstantStoreCode.Truro, ConstantLabelType.Truro },
            { ConstantStoreCode.Wimborne, ConstantLabelType.Wimborne },
            { ConstantStoreCode.Winchester, ConstantLabelType.Winchester },
            { ConstantStoreCode.Woodbridge, ConstantLabelType.Woodbridge },
            { ConstantStoreCode.Worcester, ConstantLabelType.Worcester },
            { ConstantStoreCode.York, ConstantLabelType.York }
        };
    }

    public static string? DeviceTypeFromIp(string ip)
    {
        var deviceType = ip.Split('.');

        if (deviceType.Length != 4)
        {
            return null;
        }

        return deviceType[3] switch
        {
            "10" => ConstantLabelType.Till,
            "100" => ConstantLabelType.Laptop,
            _ => null,
        };
    }
}
