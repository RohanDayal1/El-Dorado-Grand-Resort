public class DiscountCodeModel
{
    public int DiscountCodeId { get; set; }
    public string DiscountCode { get; set; } = string.Empty;
    public int Percentage { get; set; }
    public DateTime ExpirationDate { get; set; }
    public string Status { get; set; } = string.Empty;
}