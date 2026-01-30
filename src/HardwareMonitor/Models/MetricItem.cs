namespace HardwareMonitor.Models;

/// <summary>
/// Represents an individual metric value with metadata for display
/// </summary>
public class MetricItem
{
    public string Id { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public float? Value { get; init; }
    public string Unit { get; init; } = string.Empty;
    public string FormattedValue => Value.HasValue ? $"{Value:F1} {Unit}".Trim() : "N/A";
    
    // For overlay display
    public bool IsEnabled { get; set; } = true;
    public int DisplayOrder { get; set; }
    public string FormatString { get; set; } = "{0:F1}";
    
    public string GetDisplayString()
    {
        if (!Value.HasValue) return $"{Name}: N/A";
        return $"{Name}: {string.Format(FormatString, Value)} {Unit}".Trim();
    }
}
