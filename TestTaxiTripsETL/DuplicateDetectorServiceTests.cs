using System;
using System.IO;
using TaxiTripsETL.Models;
using TaxiTripsETL.Services;
using Xunit;

public class DuplicateDetectorServiceTests : IDisposable
{
    private readonly string _duplicatesFile = "duplicates.csv";

    public DuplicateDetectorServiceTests()
    {
        if (File.Exists(_duplicatesFile))
            File.Delete(_duplicatesFile);
    }

    [Fact]
    public void DetectsDuplicatesCorrectly()
    {
        var detector = new DuplicateDetectorService();
        var trip1 = new TaxiTrip
        {
            TpepPickupDatetime = DateTime.Now,
            TpepDropoffDatetime = DateTime.Now.AddMinutes(10),
            PassengerCount = 2
        };

        var trip2 = new TaxiTrip
        {
            TpepPickupDatetime = trip1.TpepPickupDatetime,
            TpepDropoffDatetime = trip1.TpepDropoffDatetime,
            PassengerCount = 2
        };

        Assert.False(detector.IsDuplicate(trip1));
        Assert.True(detector.IsDuplicate(trip2));
    }

    [Fact]
    public void WritesDuplicateToFile()
    {
        var detector = new DuplicateDetectorService();
        var trip1 = new TaxiTrip
        {
            TpepPickupDatetime = DateTime.Now,
            TpepDropoffDatetime = DateTime.Now.AddMinutes(10),
            PassengerCount = 1,
            TripDistance = 5.0,
            StoreAndFwdFlag = "N",
            PULocationID = 100,
            DOLocationID = 200,
            FareAmount = 10.0m,
            TipAmount = 2.0m
        };

        var trip2 = new TaxiTrip
        {
            TpepPickupDatetime = trip1.TpepPickupDatetime,
            TpepDropoffDatetime = trip1.TpepDropoffDatetime,
            PassengerCount = trip1.PassengerCount
        };

        detector.IsDuplicate(trip1); // first insert, not duplicate
        detector.IsDuplicate(trip2); // duplicate, should write

        var content = File.ReadAllText(_duplicatesFile);
        Assert.Contains(trip1.TpepPickupDatetime.ToString(), content);
    }

    public void Dispose()
    {
        if (File.Exists(_duplicatesFile))
            File.Delete(_duplicatesFile);
    }
}