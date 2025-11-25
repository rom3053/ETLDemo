using ETL.Types.Dtos;
using ETL.Types.Entities;

namespace ETL.Abstractions;

public interface ITaxiTripStorage
{
    Task InitTable();

    Task BulkInsertAsync(List<TaxiTrip> rows);

    Task<List<TaxiTrip>> GetDuplicatesAsync();

    Task<int> RemoveDuplicatesAsync();

    Task<TopTipLocationDto?> GetHighestAverageTipPULocation();

    Task<List<TaxiTripDto>?> Get100TopFaresByTripDistance(int? puLocationId = null);

    Task<List<TaxiTripDto>?> Get100TopFaresByLongestTimeTrip(int? puLocationId = null);
}
