using System;
using TaxiTripsETL.Models;
using TaxiTripsETL.Services;
using Xunit;

public class DataCleanerServiceTests
{
    [Fact]
    public void ConvertsStoreAndFwdFlagCorrectly()
    {
        var cleaner = new DataCleanerService();

        var tripN = new TaxiTrip { StoreAndFwdFlag = "N" };
        var tripY = new TaxiTrip { StoreAndFwdFlag = "Y" };
        var tripOther = new TaxiTrip { StoreAndFwdFlag = " X " };

        cleaner.Clean(tripN);
        cleaner.Clean(tripY);
        cleaner.Clean(tripOther);

        Assert.Equal("No", tripN.StoreAndFwdFlag);
        Assert.Equal("Yes", tripY.StoreAndFwdFlag);
        Assert.Equal("X", tripOther.StoreAndFwdFlag); // trimmed
    }

    [Fact]
    public void ConvertsTimeToUtc()
    {
        var cleaner = new DataCleanerService();
        var estTime = new DateTime(2026, 3, 6, 12, 0, 0);
        var trip = new TaxiTrip
        {
            TpepPickupDatetime = estTime,
            TpepDropoffDatetime = estTime
        };

        cleaner.Clean(trip);

        var estZone = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
        var expectedUtc = TimeZoneInfo.ConvertTimeToUtc(estTime, estZone);

        Assert.Equal(expectedUtc, trip.TpepPickupDatetime);
        Assert.Equal(expectedUtc, trip.TpepDropoffDatetime);
    }
}