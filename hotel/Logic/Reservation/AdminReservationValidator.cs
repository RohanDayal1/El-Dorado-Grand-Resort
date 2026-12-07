public static class AdminReservationValidator
{
    public static List<AdminReservationErrors> ValidateEdit(
        ReservationModel? reservation, DateTime newCheckIn, DateTime newCheckOut, DateTime today)
    {
        List<AdminReservationErrors> errors = [];

        if (reservation == null) {errors.Add(AdminReservationErrors.ReservationNotFound); return errors;}
        if (reservation.Status == "cancelled") {errors.Add(AdminReservationErrors.ReservationCancelled);}
        if (newCheckIn < today || newCheckOut <= newCheckIn) {errors.Add(AdminReservationErrors.InvalidDates);}
        if (reservation.CheckOutDate < today)
        {
            errors.Add(AdminReservationErrors.ReservationAlreadyEnded);
        }
        return errors;
    }

    public static List<AdminReservationErrors> ValidateCancel(ReservationModel? reservation)
    {
        List<AdminReservationErrors> errors = [];

        if (reservation == null) {errors.Add(AdminReservationErrors.ReservationNotFound); return errors;}
        if (reservation.Status == "cancelled") {errors.Add(AdminReservationErrors.ReservationCancelled);}
        return errors;
    }
}