CREATE INDEX IX_TaxiTrips_PULocationID
ON TaxiTrips(PULocationID);

CREATE INDEX IX_TaxiTrips_TripDistance
ON TaxiTrips(trip_distance DESC);

CREATE INDEX IX_TaxiTrips_PickupDropoff
ON TaxiTrips(tpep_pickup_datetime, tpep_dropoff_datetime);