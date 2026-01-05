using Api.Models;
namespace Api.Models
{
    public class Step
    {
    public string TravelMode { get; set; } = string.Empty;
    public TransitDetails? TransitDetails { get; set; }
    public DurationInfo? Duration { get; set; }
    public DistanceInfo? Distance { get; set; }
    public string StartAddress { get; set; } = string.Empty;
    public string EndAddress { get; set; } = string.Empty;
    }
}
