public class LoyaltyLogic
{
    public int GetPointBalance(List<ReservationModel> reservations, DateTime today)
    {
        int earned = 0;
        int used = 0;

        foreach (ReservationModel reservation in reservations)
        {
            if (reservation.Status == "confirmed" && today > reservation.CheckOutDate)
            {
                earned += (int)reservation.TotalCost / 10;
            }

            if (reservation.Status == "confirmed")
            {
                used += reservation.PointsUsed;
            }
        }
        int balance = earned - used;
        return balance;
    }

    public List<ReservationModel> GetReservationsForUser(int userid)
    {
        return ReservationsAccess.GetByUserId(userid).ToList();
    }

    public decimal CalculatePointsDiscount(int pointsUsed)
    {
        return pointsUsed / 10m;
    }

    public int LimitPointsToCost(int pointsUsed, decimal cost)
    {
        int maxPoint = (int)(cost * 10);
        if (pointsUsed > maxPoint)
        {
            pointsUsed = maxPoint;
        }
        return pointsUsed;
    }
}