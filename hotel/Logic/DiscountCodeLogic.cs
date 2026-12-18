public class DiscountCodeLogic
{
    public List<DiscountCodeModel> GetAllDiscountCodes()
    {
        List<DiscountCodeModel> allCodes = DiscountCodeAccess.GetAllDiscountCode();
        return allCodes;
    }

    public DiscountCodeModel? GetDiscountCode(string code)
    {
        DiscountCodeModel? discountcode = DiscountCodeAccess.GetDiscountCode(code);
        return discountcode;
    }

    public void SaveDiscountCode(DiscountCodeModel discount)
    {
        DiscountCodeAccess.SaveDiscountCode(discount);
    }

    public void EditDiscountCode(DiscountCodeModel discount)
    {
        DiscountCodeAccess.SaveEditDiscountCode(discount);
    }

    public void DeactivateDiscountCode(string discountcode)
    {
        DiscountCodeAccess.DeactivateDiscountCode(discountcode);
    }

    public void ActivateDiscountCode(string discountcode)
    {
        DiscountCodeAccess.ActivateDiscountCode(discountcode);
    }

    public List<DiscountCodeErrors> ValidateDiscountCode(DiscountCodeModel discountcode)
    {
        return DiscountCodeValidator.ValidateDiscountCode(discountcode);
    }

    public decimal CalculateCodeDiscount(decimal cost, int percentage)
    {
        decimal discountAmount = cost * percentage / 100m;
        return Math.Round(discountAmount, 2);
    }

    public List<DiscountCodeErrors> ValidateCodeForBooking(string code)
    {
        DiscountCodeModel? discountCode = GetDiscountCode(code);
        List<DiscountCodeErrors> errors = DiscountCodeValidator.ValidateCodeForBooking(discountCode);
        return errors;
    }
}