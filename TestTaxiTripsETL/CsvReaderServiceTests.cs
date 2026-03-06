using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TaxiTripsETL.Models;
using TaxiTripsETL.Services;
using Xunit;

public class CsvReaderServiceTests
{
    private readonly string _testCsvPath = "test_trips.csv";

    private void CreateCsvFile(string content)
    {
        File.WriteAllText(_testCsvPath, content);
    }

    [Fact]
    public void ThrowsFileNotFound_WhenCsvMissing()
    {
        var service = new CsvReaderService();
        var ex = Assert.Throws<FileNotFoundException>(() => service.ReadTrips("missing.csv").ToList());
        Assert.Contains("CSV file not found", ex.Message);
    }

    [Fact]
    public void ThrowsException_WhenCsvEmpty()
    {
        File.WriteAllText(_testCsvPath, string.Empty);
        var service = new CsvReaderService();
        var ex = Assert.Throws<Exception>(() => service.ReadTrips(_testCsvPath).ToList());
        Assert.Equal("CSV file is empty.", ex.Message);
    }

    [Fact]
    public void ReadsTripsCorrectly()
    {
        var csvContent = @"tpep_pickup_datetime,tpep_dropoff_datetime,passenger_count,trip_distance,store_and_fwd_flag,PULocationID,DOLocationID,fare_amount,tip_amount
2026-03-06 10:00:00,2026-03-06 10:20:00,1,3.5,N,100,200,12.5,2.5
2026-03-06 11:00:00,2026-03-06 11:30:00,2,5.0,Y,101,201,20.0,3.0";

        CreateCsvFile(csvContent);
        var service = new CsvReaderService();

        var trips = service.ReadTrips(_testCsvPath).ToList();

        Assert.Equal(2, trips.Count);
        Assert.Equal(1, trips[0].PassengerCount);
        Assert.Equal("N", trips[0].StoreAndFwdFlag);
        Assert.Equal(5.0, trips[1].TripDistance);
    }
}