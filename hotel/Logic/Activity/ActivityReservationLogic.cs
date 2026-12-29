using System.Globalization;

public class ActivityReservationLogic
{
    public List<ReservationModel> GetEligibleStays(
        AccountModel? account,
        ActivityModel activity,
        DateTime now
    )
    {
        if (account == null)
            return new List<ReservationModel>();

        return ReservationsAccess
            .GetByUserId(account.UserId)
            .Where(stay =>
                ActivityReservationValidator.CanBookStay(account, stay)
                && CalculateStartTime(activity, stay.CheckOutDate.Date.AddDays(-1)) >= now
            )
            .ToList();
    }

    public DateTime CalculateStartTime(ActivityModel activity, DateTime date)
    {
        TimeOnly departureTime = TimeOnly.ParseExact(
            activity.DepartureTime,
            "HH:mm",
            CultureInfo.InvariantCulture
        );
        return date.Date.Add(departureTime.ToTimeSpan());
    }

    public DateTime CalculateEndTime(DateTime startTime, int durationMinutes)
    {
        return startTime.AddMinutes(durationMinutes);
    }

    public int GetRemainingCapacity(ActivityModel activity, DateTime date)
    {
        var bookings = ActivityReservationsAccess.GetConfirmedByActivityAndDate(
            activity.ActivityId,
            date
        );
        return GetRemainingCapacity(activity, bookings, date);
    }

    public int GetRemainingCapacity(
        ActivityModel activity,
        List<ActivityReservationModel> bookings,
        DateTime date
    )
    {
        int bookedPlaces = bookings
            .Where(booking =>
                booking.ActivityId == activity.ActivityId
                && booking.ReservationDate.Date == date.Date
                && booking.Status == "confirmed"
            )
            .Sum(booking => booking.PartySize);
        return Math.Max(0, activity.Capacity - bookedPlaces);
    }

    public List<ActivityReservationErrors> ValidateDate(
        ReservationModel reservation,
        ActivityModel activity,
        DateTime date,
        DateTime now
    )
    {
        DateTime startTime = CalculateStartTime(activity, date);
        return ActivityReservationValidator.ValidateDate(reservation, startTime, now);
    }

    public List<ActivityReservationErrors> ValidatePartySize(
        int partySize,
        int adults,
        int children,
        int remainingCapacity
    )
    {
        return ActivityReservationValidator.ValidatePartySize(
            partySize,
            adults,
            children,
            remainingCapacity
        );
    }

    public List<ActivityReservationErrors> ValidateReservation(
        ReservationModel reservation,
        ActivityModel activity,
        DateTime date,
        int partySize,
        List<ActivityReservationModel> bookings,
        DateTime now
    )
    {
        var errors = ValidateDate(reservation, activity, date, now);
        int remainingCapacity = GetRemainingCapacity(activity, bookings, date);
        errors.AddRange(
            ValidatePartySize(
                partySize,
                reservation.Adults,
                reservation.Children,
                remainingCapacity
            )
        );
        return errors;
    }

    public (
        ActivityReservationModel? Reservation,
        List<ActivityReservationErrors> Errors
    ) ConfirmReservation(
        AccountModel? account,
        int reservationId,
        int activityId,
        DateTime date,
        int partySize,
        DateTime now
    )
    {
        if (account == null)
            return (null, new List<ActivityReservationErrors>());

        var stay = ReservationsAccess.GetById(reservationId);
        var activity = ActivitiesAccess.GetById(activityId);
        if (
            stay == null
            || activity == null
            || !ActivityReservationValidator.CanBookStay(account, stay)
        )
            return (null, new List<ActivityReservationErrors>());

        var bookings = ActivityReservationsAccess.GetConfirmedByActivityAndDate(activityId, date);
        var errors = ValidateReservation(stay, activity, date, partySize, bookings, now);
        if (errors.Count > 0)
            return (null, errors);

        DateTime startTime = CalculateStartTime(activity, date);
        var booking = new ActivityReservationModel
        {
            AccountId = account.Id,
            ReservationId = stay.ReservationId,
            ActivityId = activity.ActivityId,
            ReservationDate = date.Date,
            StartTime = startTime,
            EndTime = CalculateEndTime(startTime, activity.DurationMinutes),
            PartySize = partySize,
            Status = "confirmed",
            ActivityName = activity.Name,
            Location = activity.Location,
        };
        booking.ActivityReservationId = ActivityReservationsAccess.InsertReservation(booking);
        return (booking, errors);
    }

    public List<ActivityReservationModel> GetByUserId(int userId)
    {
        return ActivityReservationsAccess.GetByUserId(userId);
    }

    public List<ActivityReservationModel> GetByReservationId(int reservationId)
    {
        return ActivityReservationsAccess.GetByReservationId(reservationId);
    }
}
