using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;
using TaxiTripsETL.Models;

namespace TaxiTripsETL.Services;

public class CsvReaderService
{
    public IEnumerable<TaxiTrip> ReadTrips(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"CSV file not found: {filePath}");
        }

        var fileInfo = new FileInfo(filePath);

        if (fileInfo.Length == 0)
        {
            throw new Exception("CSV file is empty.");
        }

        using var reader = new StreamReader(filePath);

        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            BadDataFound = null,
            MissingFieldFound = null,
            HeaderValidated = null
        };

        using var csv = new CsvReader(reader, config);

        if (!csv.Read())
        {
            yield break;
        }

        csv.ReadHeader();

        while (csv.Read())
        {
            csv.TryGetField<DateTime>("tpep_pickup_datetime", out var pickup);
            csv.TryGetField<DateTime>("tpep_dropoff_datetime", out var dropoff);
            csv.TryGetField<int>("passenger_count", out var passengerCount);
            csv.TryGetField<double>("trip_distance", out var tripDistance);
            csv.TryGetField<string>("store_and_fwd_flag", out var flag);
            csv.TryGetField<int>("PULocationID", out var puLocation);
            csv.TryGetField<int>("DOLocationID", out var doLocation);
            csv.TryGetField<decimal>("fare_amount", out var fare);
            csv.TryGetField<decimal>("tip_amount", out var tip);

            TaxiTrip trip = new TaxiTrip
            {
                TpepPickupDatetime = pickup,
                TpepDropoffDatetime = dropoff,
                PassengerCount = passengerCount,
                TripDistance = tripDistance,
                StoreAndFwdFlag = flag,
                PULocationID = puLocation,
                DOLocationID = doLocation,
                FareAmount = fare,
                TipAmount = tip
            };

            yield return trip;
        }
    }
}