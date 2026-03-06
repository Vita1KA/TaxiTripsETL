using Microsoft.Extensions.Configuration;
using TaxiTripsETL.Models;
using TaxiTripsETL.Services;

var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false)
    .Build();

string connectionString = config.GetConnectionString("TaxiTripsDb");
string csvPath = config["CsvFilePath"];
string duplicatesFile = config["DuplicatesFile"];

Console.WriteLine($"CSV Path: {csvPath}");

var csvService = new CsvReaderService();
var cleaner = new DataCleanerService();
var duplicateDetector = new DuplicateDetectorService();
var bulkService = new SqlBulkInsertService(connectionString, duplicatesFile);

var trips = csvService.ReadTrips(csvPath);

var cleanedTrips = new List<TaxiTrip>();

int total = 0;
int duplicates = 0;

foreach (var trip in trips)
{
    total++;

    if (duplicateDetector.IsDuplicate(trip))
    {
        duplicates++;
        continue;
    }

    var cleaned = cleaner.Clean(trip);
    cleanedTrips.Add(cleaned);
}

Console.WriteLine($"Rows read: {total}");
Console.WriteLine($"Duplicates: {duplicates}");
Console.WriteLine($"Rows to insert: {cleanedTrips.Count}");

bulkService.InsertTrips(cleanedTrips);

Console.WriteLine("Bulk insert completed.");