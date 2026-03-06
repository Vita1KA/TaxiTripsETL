using TaxiTripsETL.Models;
using System;

namespace TaxiTripsETL.Services;

public class DataCleanerService
{
    private readonly TimeZoneInfo _estTimeZone;

    public DataCleanerService()
    {
        _estTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
    }

    public TaxiTrip Clean(TaxiTrip trip)
    {
        trip.StoreAndFwdFlag = trip.StoreAndFwdFlag?.Trim();

        if (trip.StoreAndFwdFlag == "N") trip.StoreAndFwdFlag = "No";
        else if (trip.StoreAndFwdFlag == "Y") trip.StoreAndFwdFlag = "Yes";

        trip.TpepPickupDatetime = TimeZoneInfo.ConvertTimeToUtc(trip.TpepPickupDatetime, _estTimeZone);
        trip.TpepDropoffDatetime = TimeZoneInfo.ConvertTimeToUtc(trip.TpepDropoffDatetime, _estTimeZone);

        return trip;
    }
}