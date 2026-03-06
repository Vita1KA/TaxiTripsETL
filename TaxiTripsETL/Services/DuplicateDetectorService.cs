using TaxiTripsETL.Models;

namespace TaxiTripsETL.Services;

public class DuplicateDetectorService
{
    private readonly HashSet<string> _seenKeys = new();

    private readonly string _duplicatesFile = "duplicates.csv";

    public DuplicateDetectorService()
    {
        if (File.Exists(_duplicatesFile))
        {
            File.Delete(_duplicatesFile);
        }
    }

    public bool IsDuplicate(TaxiTrip trip)
    {
        var key = $"{trip.TpepPickupDatetime}-{trip.TpepDropoffDatetime}-{trip.PassengerCount}";

        if (_seenKeys.Contains(key))
        {
            WriteDuplicate(trip);
            return true;
        }

        _seenKeys.Add(key);
        return false;
    }

    private void WriteDuplicate(TaxiTrip trip)
    {
        var line = $"{trip.TpepPickupDatetime}," +
                   $"{trip.TpepDropoffDatetime}," +
                   $"{trip.PassengerCount}," +
                   $"{trip.TripDistance}," +
                   $"{trip.StoreAndFwdFlag}," +
                   $"{trip.PULocationID}," +
                   $"{trip.DOLocationID}," +
                   $"{trip.FareAmount}," +
                   $"{trip.TipAmount}";

        File.AppendAllText(_duplicatesFile, line + Environment.NewLine);
    }
}