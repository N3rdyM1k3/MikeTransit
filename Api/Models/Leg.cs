using System.Collections.Generic;

namespace Api.Models
{
    public class Leg
    {
    public List<Step> Steps { get; set; } = new();
    public DurationInfo? Duration { get; set; }
    public DistanceInfo? Distance { get; set; }
    public string StartAddress { get; set; } = string.Empty;
    public string EndAddress { get; set; } = string.Empty;
    }
}
