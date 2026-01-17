using Autofac.Extras.Moq;
using NodaTime;
using ChuDropship.Extensions;

namespace ChuDropship.Tests.Unit;

public class NodaTimeDateHelperShould
{
    [TestCase(2024, 11, 29, false)]
    [TestCase(2025, 01, 01, false)]
    [TestCase(2024, 11, 12, true)]
    public void IsDateOnOrAfterTodayInUKTest(int year, int month, int day, bool expected)
    {
        // These tests depends depend on the day you run them
        // Arrange
        LocalDate dateToCheck = new LocalDate(year, month, day);

        // Act
        var actual = NodaTimeDateHelper.IsDateOnOrAfterTodayInUK(dateToCheck);

        // Assert
        Assert.That(actual, Is.EqualTo(expected));
    }
}
