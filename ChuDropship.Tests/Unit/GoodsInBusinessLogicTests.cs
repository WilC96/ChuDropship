using Autofac.Extras.Moq;
using ChuDropship.GoodsIn.BL;
using ChuDropship.GoodsIn.Entities.Deliveries;
using ChuDropship.Tests.Helper;

namespace ChuDropship.Tests.Unit;

public sealed class GoodsInBusinessLogicTests
{
    [TestCase(new int[] { 0, 0, 0, 100, -1, 1 }, new object?[] { 0, null, 1, 0, -1, 10 }, 4)]
    [TestCase(new int[] { 0, 0, 0 }, new object?[] { 1, 2, null }, 2)]
    [TestCase(new int[] { 0, 2, 3, 100 }, new object?[] { null, null, -100, 20 }, 3)]
    public void TestGetCleanedConfirmationLines(int[] delivered, object[] confirmed, int Expected)
    {
        List<int?> confirmedList = confirmed.Select(c => c != null ? (int?)c : null).ToList();

        using var mock = AutoMock.GetLoose();
        var sut = mock.Create<DeliveryConfirmation>();

        var linesData = TestDataHelper.GetTupleForConfirmationSummary(delivered.ToList(), confirmedList);

        ConfirmationSummaryDTO summary = TestDataHelper.GetConfirmationSummary(linesData);

        var cleanedLines = TestPrivateMethodHelper.CallPrivateMethod<DeliveryConfirmation, List<DespatchLineDto>>(
            sut,
            "GetCleanedConfirmationLines",
            new object[] { summary.Lines! });

        int actual = cleanedLines?.Count ?? -999;

        Assert.That(actual, Is.EqualTo(Expected));
    }
}
