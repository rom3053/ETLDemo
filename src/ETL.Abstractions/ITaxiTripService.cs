namespace ETL.Abstractions;

public interface ITaxiTripService
{
    Task<Types.Dtos.TopTipLocationDto?> GetHighestAverageTipPULocation();

    Task<List<Types.Dtos.TaxiTripDto>?> Get100TopFaresByTripDistance(int? puLocationId = null);

    Task<List<Types.Dtos.TaxiTripDto>?> Get100TopFaresByLongestTimeTrip(int? puLocationId = null);
}
