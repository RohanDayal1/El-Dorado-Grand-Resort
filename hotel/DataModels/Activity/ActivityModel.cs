public class ActivityModel
{
    public int ActivityId { get; set; }
    public int ResortLocationId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal PricePerPerson { get; set; }
    public int DurationMinutes { get; set; }
    public string Location { get; set; } = string.Empty;
}
