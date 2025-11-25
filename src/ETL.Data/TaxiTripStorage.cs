using Dapper;
using ETL.Abstractions;
using ETL.Core;
using ETL.Types.Dtos;
using ETL.Types.Entities;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ETL.Data;

public class TaxiTripStorage : ITaxiTripStorage
{
    private readonly string _connectionString;

    public TaxiTripStorage(ETLDemoConfig config)
    {
        _connectionString = config.ConnectionString;
    }

    public async Task InitTable()
    {
        string createTableSql = @"
            IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='TaxiTrips' AND xtype='U')
            BEGIN
                CREATE TABLE dbo.TaxiTrips
                (
                    Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
                    TpepPickupDatetime DATETIME2 NOT NULL,
                    TpepDropoffDatetime DATETIME2 NOT NULL,
                    PassengerCount INT NULL,
                    TripDistance FLOAT NULL,
                    StoreAndFwdFlag NVARCHAR(10) NULL,
                    PuLocationId INT NULL,
                    DoLocationId INT NULL,
                    FareAmount FLOAT NULL,
                    TipAmount FLOAT NULL
                )
            END
            ";

        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await connection.ExecuteAsync(createTableSql);
    }


    public async Task BulkInsertAsync(List<TaxiTrip> rows)
    {
        using var table = new DataTable();

        table.Columns.Add("Id", typeof(Guid));
        table.Columns.Add("TpepPickupDatetime", typeof(DateTime));
        table.Columns.Add("TpepDropoffDatetime", typeof(DateTime));
        table.Columns.Add("PassengerCount", typeof(int));
        table.Columns.Add("TripDistance", typeof(double));
        table.Columns.Add("StoreAndFwdFlag", typeof(string));
        table.Columns.Add("PuLocationId", typeof(int));
        table.Columns.Add("DoLocationId", typeof(int));
        table.Columns.Add("FareAmount", typeof(double));
        table.Columns.Add("TipAmount", typeof(double));

        foreach (var r in rows)
        {
            table.Rows.Add(
                r.Id,
                r.TpepPickupDatetime,
                r.TpepDropoffDatetime,
                r.PassengerCount,
                r.TripDistance,
                r.StoreAndFwdFlag,
                r.PuLocationId,
                r.DoLocationId,
                r.FareAmount,
                r.TipAmount
            );
        }

        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        using var bulkCopy = new SqlBulkCopy(connection)
        {
            DestinationTableName = "dbo.TaxiTrips",
            BatchSize = rows.Count
        };

        bulkCopy.ColumnMappings.Add("Id", "Id");
        bulkCopy.ColumnMappings.Add("TpepPickupDatetime", "TpepPickupDatetime");
        bulkCopy.ColumnMappings.Add("TpepDropoffDatetime", "TpepDropoffDatetime");
        bulkCopy.ColumnMappings.Add("PassengerCount", "PassengerCount");
        bulkCopy.ColumnMappings.Add("TripDistance", "TripDistance");
        bulkCopy.ColumnMappings.Add("StoreAndFwdFlag", "StoreAndFwdFlag");
        bulkCopy.ColumnMappings.Add("PuLocationId", "PuLocationId");
        bulkCopy.ColumnMappings.Add("DoLocationId", "DoLocationId");
        bulkCopy.ColumnMappings.Add("FareAmount", "FareAmount");
        bulkCopy.ColumnMappings.Add("TipAmount", "TipAmount");

        await bulkCopy.WriteToServerAsync(table);
    }

    public async Task<List<TaxiTrip>> GetDuplicatesAsync()
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        var duplicatesSql = @"
            SELECT *
            FROM (
                SELECT *,
                       ROW_NUMBER() OVER (
                           PARTITION BY TpepPickupDatetime, TpepDropoffDatetime, PassengerCount
                           ORDER BY Id
                       ) AS rn
                FROM dbo.TaxiTrips
            ) t
            WHERE rn > 1;
            ";

        var duplicates = (await connection.QueryAsync<TaxiTrip>(duplicatesSql)).ToList();

        return duplicates;
    }

    public async Task<int> RemoveDuplicatesAsync()
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        var deleteSql = @"
            WITH Duplicates AS (
                SELECT *,
                       ROW_NUMBER() OVER (
                           PARTITION BY TpepPickupDatetime, TpepDropoffDatetime, PassengerCount
                           ORDER BY Id
                       ) AS rn
                FROM dbo.TaxiTrips
            )
            DELETE FROM Duplicates
            WHERE rn > 1;
        ";

        var rowsDeleted = await connection.ExecuteAsync(deleteSql);

        return rowsDeleted;
    }

    public async Task<TopTipLocationDto?> GetHighestAverageTipPULocation()
    {
        var sql = @"
            SELECT TOP 1
                PuLocationId,
                AVG(TipAmount) AS AvgTip
            FROM dbo.TaxiTrips
            GROUP BY PuLocationId
            ORDER BY AvgTip DESC;
        ";

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        var result = await connection.QueryFirstOrDefaultAsync<TopTipLocationDto>(sql);

        return result;
    }

    public async Task<List<TaxiTripDto>?> Get100TopFaresByTripDistance(int? puLocationId = null)
    {
        var sql = @"
            SELECT TOP 100 *
            FROM dbo.TaxiTrips
            WHERE (@PuLocationId IS NULL OR PuLocationId = @PuLocationId)
                AND TripDistance IS NOT NULL
            ORDER BY TripDistance DESC;
        ";

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        var result = (await connection.QueryAsync<TaxiTripDto>(sql, new { PuLocationId = puLocationId })).ToList();

        return result;
    }

    public async Task<List<TaxiTripDto>?> Get100TopFaresByLongestTimeTrip(int? puLocationId = null)
    {
        var sql = @"
            SELECT TOP 100
                Id,
                TpepPickupDatetime,
                TpepDropoffDatetime,
                PassengerCount,
                TripDistance,
                PuLocationId,
                DoLocationId,
                FareAmount,
                TipAmount,
                DATEDIFF(MINUTE, TpepPickupDatetime, TpepDropoffDatetime) AS TripDurationMinutes
            FROM dbo.TaxiTrips
            WHERE (@PuLocationId IS NULL OR PuLocationId = @PuLocationId)
            ORDER BY TripDurationMinutes DESC;
        ";

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        var result = (await connection.QueryAsync<TaxiTripDto>(sql, new { PuLocationId = puLocationId })).ToList();

        return result;
    }
}