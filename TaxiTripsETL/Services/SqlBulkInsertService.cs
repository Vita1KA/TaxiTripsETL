using Microsoft.Data.SqlClient;
using System.Data;
using TaxiTripsETL.Models;

namespace TaxiTripsETL.Services;

public class SqlBulkInsertService
{
    private readonly string _connectionString;
    private readonly string _duplicatesFile;

    public SqlBulkInsertService(string connectionString, string duplicatesFile)
    {
        _connectionString = connectionString;
        _duplicatesFile = duplicatesFile;
    }

    public void InsertTrips(IEnumerable<TaxiTrip> trips, int batchSize = 10000)
    {
        var table = new DataTable();
        table.Columns.Add("tpep_pickup_datetime", typeof(DateTime));
        table.Columns.Add("tpep_dropoff_datetime", typeof(DateTime));
        table.Columns.Add("passenger_count", typeof(int));
        table.Columns.Add("trip_distance", typeof(double));
        table.Columns.Add("store_and_fwd_flag", typeof(string));
        table.Columns.Add("PULocationID", typeof(int));
        table.Columns.Add("DOLocationID", typeof(int));
        table.Columns.Add("fare_amount", typeof(decimal));
        table.Columns.Add("tip_amount", typeof(decimal));

        int count = 0;

        foreach (var trip in trips)
        {
            table.Rows.Add(
                trip.TpepPickupDatetime,
                trip.TpepDropoffDatetime,
                trip.PassengerCount,
                trip.TripDistance,
                trip.StoreAndFwdFlag,
                trip.PULocationID,
                trip.DOLocationID,
                trip.FareAmount,
                trip.TipAmount
            );

            count++;

            if (count % batchSize == 0)
            {
                BulkInsert(table);
                table.Clear();
            }
        }

        if (table.Rows.Count > 0)
            BulkInsert(table);
    }

    private void BulkInsert(DataTable table)
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        using var bulk = new SqlBulkCopy(connection)
        {
            DestinationTableName = "TaxiTrips",
            BatchSize = table.Rows.Count
        };

        bulk.ColumnMappings.Add("tpep_pickup_datetime", "tpep_pickup_datetime");
        bulk.ColumnMappings.Add("tpep_dropoff_datetime", "tpep_dropoff_datetime");
        bulk.ColumnMappings.Add("passenger_count", "passenger_count");
        bulk.ColumnMappings.Add("trip_distance", "trip_distance");
        bulk.ColumnMappings.Add("store_and_fwd_flag", "store_and_fwd_flag");
        bulk.ColumnMappings.Add("PULocationID", "PULocationID");
        bulk.ColumnMappings.Add("DOLocationID", "DOLocationID");
        bulk.ColumnMappings.Add("fare_amount", "fare_amount");
        bulk.ColumnMappings.Add("tip_amount", "tip_amount");

        bulk.WriteToServer(table);
    }
}