using CsvHelper;
using CsvHelper.Configuration;
using ETL.Abstractions;
using ETL.Types.Entities;
using Microsoft.AspNetCore.Http;
using System.Globalization;
using TimeZoneConverter;

namespace ETL.Services;

public sealed class TaxiTripExportMap : ClassMap<TaxiTrip>
{
    public TaxiTripExportMap()
    {
        Map(m => m.TpepPickupDatetime).Name("tpep_pickup_datetime").TypeConverterOption.Format("MM/dd/yyyy hh:mm:ss tt");
        Map(m => m.TpepDropoffDatetime).Name("tpep_dropoff_datetime").TypeConverterOption.Format("MM/dd/yyyy hh:mm:ss tt");
        Map(m => m.StoreAndFwdFlag).Name("store_and_fwd_flag");
        Map(m => m.PassengerCount).Name("passenger_count");
        Map(m => m.TripDistance).Name("trip_distance");
        Map(m => m.PuLocationId).Name("PULocationID");
        Map(m => m.DoLocationId).Name("DOLocationID");
        Map(m => m.FareAmount).Name("fare_amount");
        Map(m => m.TipAmount).Name("tip_amount");
    }
}
public sealed class TaxiTripMap : ClassMap<TaxiTrip>
{
    private static readonly TimeZoneInfo EST =
       TZConvert.GetTimeZoneInfo("EST");

    public TaxiTripMap()
    {
        Map(m => m.TpepPickupDatetime)
              .Name("tpep_pickup_datetime")
              .Convert(args =>
              {
                  var raw = args.Row.GetField("tpep_pickup_datetime");
                  if (string.IsNullOrEmpty(raw))
                  {
                      return default;
                  }
                  var local = DateTime.ParseExact(raw, "MM/dd/yyyy hh:mm:ss tt", CultureInfo.InvariantCulture);
                  return TimeZoneInfo.ConvertTimeToUtc(local, EST);
              });

        Map(m => m.TpepDropoffDatetime)
            .Name("tpep_dropoff_datetime")
            .Convert(args =>
            {
                var raw = args.Row.GetField("tpep_dropoff_datetime");
                if (string.IsNullOrEmpty(raw))
                {
                    return default;
                }
                var local = DateTime.ParseExact(raw, "MM/dd/yyyy hh:mm:ss tt", CultureInfo.InvariantCulture);
                return TimeZoneInfo.ConvertTimeToUtc(local, EST);
            });

        Map(m => m.StoreAndFwdFlag)
            .Name("store_and_fwd_flag")
            .Convert(args =>
            {
                var raw = args.Row.GetField("store_and_fwd_flag")?.Trim().ToUpper();

                return raw switch
                {
                    "N" => "No",
                    "Y" => "Yes",
                    _ => raw
                };
            });

        Map(m => m.PassengerCount).Name("passenger_count");
        Map(m => m.TripDistance).Name("trip_distance");
        Map(m => m.PuLocationId).Name("PULocationID");
        Map(m => m.DoLocationId).Name("DOLocationID");
        Map(m => m.FareAmount).Name("fare_amount");
        Map(m => m.TipAmount).Name("tip_amount");
    }
}

public sealed class CSVService : ICSVService
{
    private readonly ITaxiTripStorage _taxiTripStorage;

    public CSVService(ITaxiTripStorage taxiTripStorage)
    {
        _taxiTripStorage = taxiTripStorage;
    }

    public async Task ImportTaxiTripsAsync(IFormFile file, int batchSize = 5000)
    {
        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
        };

        using var reader = new StreamReader(file.OpenReadStream());
        using var csv = new CsvReader(reader, config);
        csv.Context.RegisterClassMap<TaxiTripMap>();

        var buffer = new List<TaxiTrip>(batchSize);

        await foreach (var record in csv.GetRecordsAsync<TaxiTrip>())
        {
            buffer.Add(record);

            if (buffer.Count >= batchSize)
            {
                await _taxiTripStorage.BulkInsertAsync(buffer);
                buffer.Clear();
            }
        }

        // Last partial batch
        if (buffer.Count > 0)
            await _taxiTripStorage.BulkInsertAsync(buffer);
    }

    public async Task<MemoryStream> RemoveDuplicatesAndExportFile()
    {
        var duplicates = await _taxiTripStorage.GetDuplicatesAsync();

        await using var memoryStream = new MemoryStream();
        await using (var writer = new StreamWriter(memoryStream, leaveOpen: true))
        await using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
        {
            csv.Context.RegisterClassMap<TaxiTripExportMap>();
            await csv.WriteRecordsAsync(duplicates);
            await writer.FlushAsync();
        }

        memoryStream.Position = 0;

        await _taxiTripStorage.RemoveDuplicatesAsync();

        return memoryStream;
    }
}