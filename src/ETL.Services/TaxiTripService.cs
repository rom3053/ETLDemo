using ETL.Abstractions;

namespace ETL.Services;

public sealed class TaxiTripService : ITaxiTripService
{
    private readonly ITaxiTripStorage _taxiTripStorage;

    public TaxiTripService(ITaxiTripStorage taxiTripStorage)
    {
        _taxiTripStorage = taxiTripStorage;
    }

    public async Task<Types.Dtos.TopTipLocationDto?> GetHighestAverageTipPULocation()
    {
        var result = await _taxiTripStorage.GetHighestAverageTipPULocation();

        return result;
    }

    public async Task<List<Types.Dtos.TaxiTripDto>?> Get100TopFaresByTripDistance(int? puLocationId = null)
    {
        var result = await _taxiTripStorage.Get100TopFaresByTripDistance(puLocationId);

        return result;
    }

    public async Task<List<Types.Dtos.TaxiTripDto>?> Get100TopFaresByLongestTimeTrip(int? puLocationId = null)
    {
        var result = await _taxiTripStorage.Get100TopFaresByLongestTimeTrip(puLocationId);

        return result;
    }
}
