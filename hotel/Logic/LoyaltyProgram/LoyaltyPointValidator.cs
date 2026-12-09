public static class LoyaltyPointValidator
{
    public static List<LoyaltyErrors> ValidatePointsToUse(int points, int balance, decimal totalcost)
    {
        List<LoyaltyErrors> errors = new();

        if (points < 0) {errors.Add(LoyaltyErrors.NegativePoints);}
        if (points > balance) {errors.Add(LoyaltyErrors.NotEnoughPoints);}
        if (points > totalcost * 10) {errors.Add(LoyaltyErrors.PointsExceedTotalCost);}

        return errors;
    }
}