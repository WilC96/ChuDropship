namespace ChuDropship.SqlDataAccess.MSBC;

public static class ConstantMsbcQueries
{
    public const string GetIntranetChuDropshipBranchesQuery =
        @"SELECT TOP (1000) *
        FROM [Chu].[dbo].[Branch];";
}
