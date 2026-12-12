public class BookingDto
{
    public int Booking_ID { get; set; }
    public int Property_ID { get; set; }
    public string Property_Title { get; set; } = string.Empty;
    public string Property_Location { get; set; } = string.Empty;
    public DateTime Visit_Date { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Notes { get; set; }
}