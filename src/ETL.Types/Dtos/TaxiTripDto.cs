namespace ETL.Types.Dtos;

public record TaxiTripDto
{
    public Guid Id { get; set; }
    public DateTime? TpepPickupDatetime { get; init; }
    public DateTime? TpepDropoffDatetime { get; init; }
    public int? PassengerCount { get; init; }
    public double? TripDistance { get; init; }
    public string StoreAndFwdFlag { get; init; }
    public int? PuLocationId { get; init; }
    public int? DoLocationId { get; init; }
    public double? FareAmount { get; init; }
    public double? TipAmount { get; init; }
}
