using Autofac.Extras.Moq;
using Moq;
using ChuDropship.Client.BigCommerce;
using ChuDropship.OpeningTimes.BL.Services.Clients.Requestors;
using ChuDropship.Tests.Helper;
using Shared.Model.BigCommerce.OpeningTimes;
using Shared.Model.Core;

namespace ChuDropship.Tests.Unit;

public sealed class LocationClientTests
{
    [Test]
    public async ValueTask GetLocationMetafieldsAsyncShould()
    {
        List<LocationMetafields> expectedResponse = new();

        using var mock = AutoMock.GetLoose();

        mock.Mock<IBigCommerceHttpClient>()
            .Setup(bcClient => bcClient.InvokeAsync<ResponseList<LocationMetafields>>(
                HttpMethod.Get,
                It.IsAny<string>(),
                CancellationToken.None,
                It.IsAny<Dictionary<string, string>>(),
                It.IsAny<object>(),
                It.IsAny<byte[]>(),
                It.IsAny<string>()))
            .Returns(ValueTask.FromResult(TestDataHelper.GetLocationMetafields(out expectedResponse))!);

        var sut = mock.Create<LocationClient>();

        var actual = await sut.GetLocationMetafieldsAsync(1, CancellationToken.None);

        Assert.That(actual, Is.EqualTo(expectedResponse));
    }
}
