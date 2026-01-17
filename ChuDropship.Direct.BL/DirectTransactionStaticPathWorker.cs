using ChuDropship.OpeningTimes.BL.Helpers;
using Serilog;
using Shared.Model.StoreCodes;

namespace ChuDropship.Direct.BL;

public class DirectTransactionStaticPathWorker
{
    public static async Task<string> GetTransactionFilePathAsync(string shopCode, string remoteAddr, int receipt, bool headOfficeSelect = false)
    {
        //from branch 192.168.114.10 hello york (114)
        //remoteAddr 192.168.11.99
        try
        {
            if (headOfficeSelect)
            {
                return $@"\\192.168.{shopCode}.10\matrix32\temp.dat";
            }
            else if (shopCode.Equals("138"))
            {
                return "C:/temp/WilTest/Bday01.dat";
            }
            else
            {
                string path;

                var ipCheck = new Dictionary<string, string[]>
                {
                    { "10", new string[] { "10", "11" } },
                    { "11", new string[] { "11", "10" } }
                };

                if (shopCode == "Head Office")
                {
                    // commented code below is from the php - still needed?

                    //path = @"\\192.168.109.10\matrix32\temp.dat";

                    //if (!Directory.Exists(@"\\192.168.109.10\matrix32"))
                    //{
                    //    Log.Error("Network share is not available");
                    //    return string.Empty;
                    //}

                    //if (await CheckFileExistsWithTimeoutAsync(path, 2000))
                    //{
                    //    Log.Error("No transactions processed today / Store not set up for Direct Entry");
                    //    return string.Empty;
                    //}

                    return string.Empty;
                }
                else
                {
                    var remoteAddrParts = remoteAddr.Split('.');
                    if (remoteAddrParts.Length < 4)
                    {
                        Log.Error("Invalid store location IP - " + remoteAddr);
                        return string.Empty;
                    }

                    if (remoteAddrParts[3] == "100")
                    {
                        remoteAddrParts[3] = "10";
                    }

                    if (!ipCheck.ContainsKey(remoteAddrParts[3]))
                    {
                        Log.Error("IP Address " + remoteAddr + " cannot be found");
                        return string.Empty;
                    }

                    string[] ipList = ipCheck[remoteAddrParts[3]];
                    path = string.Empty;

                    for (int i = 0; i < ipList.Length; i++)
                    {
                        path = $@"\\{remoteAddrParts[0]}.{remoteAddrParts[1]}.{remoteAddrParts[2]}.{ipList[i]}\matrix32\temp.dat";

                        if (await CheckFileExistsWithTimeoutAsync(path, 2000))
                        {
                            break;
                        }
                    }
                }

                // commented code below is from the php - still needed?

                //if (receipt == 0)
                //    throw new Exception("Invalid Receipt Number - " + receipt);

                if (shopCode == "Head Office")
                    shopCode = "109";

                return path;
            }

        }
        catch (Exception e)
        {
            Log.Error("Error: " + e.Message);
            return string.Empty;
        }
    }

    public static string GetAudFilePath(string shopCode) => $@"\\192.168.{shopCode}.10\matrix32\today.aud";

    public static string GetBranchPreviousDayPath(string shopCode) => $@"\\192.168.{shopCode}.10\matrix32\Bday01.dat";

    public static async Task<string> GetPathFromBranch(string label)
    {
        string path = "";
        var storeCode = StoreIpHelper.BranchNameFromCode(label);

        if (!string.IsNullOrEmpty(storeCode))
        {
            path = await GetTransactionFilePathAsync(storeCode, "", 1, true);
        }

        return path;
    }

    public static async Task<bool> CheckFileExistsWithTimeoutAsync(string path, int timeoutMilliseconds)
    {
        var existsTask = Task.Run(() => File.Exists(path));

        if (await Task.WhenAny(existsTask, Task.Delay(timeoutMilliseconds)) == existsTask)
        {
            return await existsTask;
        }
        else
        {
            return false;
        }
    }
}
