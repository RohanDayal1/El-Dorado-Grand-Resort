public static class DiscountCodeValidator
{
    public static List<DiscountCodeErrors> ValidateDiscountCode(DiscountCodeModel discountcode)
    {
        List<DiscountCodeErrors> errors = [];
        if (!ValidateCode(discountcode.DiscountCode)) {errors.Add(DiscountCodeErrors.InvalidNewCode);}
        if (!ValidatePercentage(discountcode.Percentage)) {errors.Add(DiscountCodeErrors.InvalidPercentage);}
        if (!ValidateExpirationDate(discountcode.ExpirationDate)) {errors.Add(DiscountCodeErrors.InvalidDate);}
        return errors;
    }
    public static bool ValidateCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            return false;
        
        if (code.Length < 3 || code.Length > 20)
            return false;
        
        return true;
    }

    public static bool ValidatePercentage(int percentage)
    {
        return percentage >= 1 && percentage <= 25;
    }

    public static bool ValidateExpirationDate(DateTime expirationDate)
    {
        return expirationDate > DateTime.Today;
    }
}