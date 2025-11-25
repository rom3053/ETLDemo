namespace ETL.Types.Dtos;

public record TopTipLocationDto
{
    public int PuLocationId { get; init; }
    public double AvgTip { get; init; }
}
