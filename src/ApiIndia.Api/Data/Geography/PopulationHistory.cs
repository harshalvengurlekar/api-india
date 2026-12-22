using ApiIndia.Api.Data.Geography.Base;

namespace ApiIndia.Api.Data.Geography;

public class PopulationHistory : PlaceFact
{
    public required long Population { get; set; }
    public required short ReferenceYear { get; set; }
    public DateOnly? ReferenceDate { get; set; }
    public required string Residence { get; set; }
    public required string FigureType { get; set; }
    public required short BoundaryYear { get; set; }
    public bool? IsCensusTown { get; set; }
    public required string DataSource { get; set; }
}
