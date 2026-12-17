public class ActivityReservationModel
{
    public int ActivityReservationId { get; set; }
    public int AccountId { get; set; }
    public int ReservationId { get; set; }
    public int ActivityId { get; set; }
    public DateTime ReservationDate { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public int PartySize { get; set; }
    public string Status { get; set; } = "confirmed";
    public string ActivityName { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
}
