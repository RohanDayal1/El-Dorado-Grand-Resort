public static class ActivityReservationValidator
{
    public static bool CanBookStay(AccountModel? account, ReservationModel? reservation)
    {
        return account != null
            && reservation != null
            && reservation.UserId == account.UserId
            && reservation.Status == "confirmed";
    }

    public static List<ActivityReservationErrors> ValidateDate(
        ReservationModel reservation,
        DateTime startTime,
        DateTime now
    )
    {
        var errors = new List<ActivityReservationErrors>();
        if (
            startTime.Date < reservation.CheckInDate.Date
            || startTime.Date >= reservation.CheckOutDate.Date
        )
            errors.Add(ActivityReservationErrors.OutsideStay);
        if (startTime < now)
            errors.Add(ActivityReservationErrors.AppointmentInPast);
        return errors;
    }

    public static List<ActivityReservationErrors> ValidatePartySize(
        int partySize,
        int adults,
        int children,
        int remainingCapacity
    )
    {
        var errors = new List<ActivityReservationErrors>();
        if (partySize < 1)
            errors.Add(ActivityReservationErrors.PartySizeBelowOne);
        if (partySize > adults + children)
            errors.Add(ActivityReservationErrors.PartySizeExceedsGuestCount);
        if (partySize > remainingCapacity)
            errors.Add(ActivityReservationErrors.InsufficientCapacity);
        return errors;
    }
}
