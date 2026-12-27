namespace HotelTesting;

[TestClass]
public class ActivityReservationTest
{
    private readonly ActivityReservationLogic logic = new ActivityReservationLogic();
    private readonly AccountModel account = new AccountModel { Id = 1, UserId = 1 };
    private readonly ReservationModel stay = new ReservationModel
    {
        ReservationId = 1,
        ReservationCode = "A1",
        UserId = 1,
        CheckInDate = new DateTime(2027, 3, 10),
        CheckOutDate = new DateTime(2027, 3, 13),
        Adults = 2,
        Children = 2,
        Status = "confirmed",
    };
    private readonly ActivityModel activity = new ActivityModel
    {
        ActivityId = 1,
        Name = "Old Dubai Walking Tour",
        Category = "Guided tours",
        PricePerPerson = 25m,
        DurationMinutes = 120,
        Capacity = 20,
        DepartureTime = "08:00",
        Location = "Hotel lobby",
    };
    private readonly DateTime now = new DateTime(2027, 3, 10, 7, 0, 0);

    // One person can depart on the check-in date at the fixed daily time.
    [TestMethod]
    public void H3aValidateReservation_OnePersonOnCheckIn_NoError()
    {
        DateTime date = new DateTime(2027, 3, 10);

        var errors = logic.ValidateReservation(
            stay, activity, date, 1, new List<ActivityReservationModel>(), now);

        Assert.IsEmpty(errors);
        Assert.AreEqual(new DateTime(2027, 3, 10, 8, 0, 0),
            logic.CalculateStartTime(activity, date));
    }

    // All four hotel guests can depart on the last day before checkout.
    [TestMethod]
    public void H3bValidateReservation_FourPeopleBeforeCheckout_NoError()
    {
        DateTime date = new DateTime(2027, 3, 12);

        var errors = logic.ValidateReservation(
            stay, activity, date, 4, new List<ActivityReservationModel>(), now);

        Assert.IsEmpty(errors);
    }

    // A departure exactly equal to now is not in the past.
    [TestMethod]
    public void H3cValidateReservation_ExactlyAtDeparture_NoError()
    {
        DateTime date = new DateTime(2027, 3, 11);
        DateTime currentTime = new DateTime(2027, 3, 11, 8, 0, 0);

        var errors = logic.ValidateReservation(
            stay, activity, date, 1, new List<ActivityReservationModel>(), currentTime);

        Assert.IsEmpty(errors);
    }

    // A group of two exactly fills the two remaining places.
    [TestMethod]
    public void H4aValidateReservation_ExactlyRemainingCapacity_NoError()
    {
        DateTime date = new DateTime(2027, 3, 11);
        var bookings = new List<ActivityReservationModel>
        {
            new ActivityReservationModel
            {
                ActivityId = activity.ActivityId,
                ReservationDate = date,
                PartySize = 18,
                Status = "confirmed",
            },
        };

        int remainingCapacity = logic.GetRemainingCapacity(activity, bookings, date);
        var errors = logic.ValidateReservation(stay, activity, date, 2, bookings, now);
        bookings.Add(new ActivityReservationModel
        {
            ActivityId = activity.ActivityId,
            ReservationDate = date,
            PartySize = 2,
            Status = "confirmed",
        });

        Assert.AreEqual(2, remainingCapacity);
        Assert.IsEmpty(errors);
        Assert.AreEqual(0, logic.GetRemainingCapacity(activity, bookings, date));
    }

    // Only confirmed parties for the same activity and date use its capacity.
    [TestMethod]
    public void H4bGetRemainingCapacity_OtherDatesActivitiesAndCancelledBookings_NotCounted()
    {
        DateTime date = new DateTime(2027, 3, 11);
        var bookings = new List<ActivityReservationModel>
        {
            new ActivityReservationModel
            {
                ActivityId = activity.ActivityId,
                ReservationDate = date,
                PartySize = 8,
                Status = "confirmed",
            },
            new ActivityReservationModel
            {
                ActivityId = activity.ActivityId,
                ReservationDate = date,
                PartySize = 7,
                Status = "confirmed",
            },
            new ActivityReservationModel
            {
                ActivityId = activity.ActivityId,
                ReservationDate = date,
                PartySize = 10,
                Status = "cancelled",
            },
            new ActivityReservationModel
            {
                ActivityId = 2,
                ReservationDate = date,
                PartySize = 7,
                Status = "confirmed",
            },
            new ActivityReservationModel
            {
                ActivityId = activity.ActivityId,
                ReservationDate = new DateTime(2027, 3, 12),
                PartySize = 9,
                Status = "confirmed",
            },
        };

        int remainingCapacity = logic.GetRemainingCapacity(activity, bookings, date);
        var errors = logic.ValidateReservation(stay, activity, date, 4, bookings, now);
        bookings.Add(new ActivityReservationModel
        {
            ActivityId = activity.ActivityId,
            ReservationDate = date,
            PartySize = 4,
            Status = "confirmed",
        });

        Assert.AreEqual(5, remainingCapacity);
        Assert.IsEmpty(errors);
        Assert.AreEqual(1, logic.GetRemainingCapacity(activity, bookings, date));
    }

    // An account without a hotel reservation cannot use a stay for booking.
    [TestMethod]
    public void S2aCanBookStay_NoHotelReservation_ReturnsFalse()
    {
        bool canBook = ActivityReservationValidator.CanBookStay(account, null);

        Assert.IsFalse(canBook);
    }

    // A cancelled hotel reservation cannot be used.
    [TestMethod]
    public void S2bCanBookStay_CancelledStay_ReturnsFalse()
    {
        stay.Status = "cancelled";

        bool canBook = ActivityReservationValidator.CanBookStay(account, stay);

        Assert.IsFalse(canBook);
    }

    // In a one-night stay, the only departure has already passed.
    [TestMethod]
    public void S2cValidateDate_LastDeparturePassed_AppointmentInPastError()
    {
        stay.CheckOutDate = new DateTime(2027, 3, 11);
        DateTime date = new DateTime(2027, 3, 10);
        DateTime currentTime = new DateTime(2027, 3, 10, 8, 1, 0);

        var errors = logic.ValidateDate(stay, activity, date, currentTime);

        Assert.IsTrue(ActivityReservationValidator.CanBookStay(account, stay));
        CollectionAssert.AreEqual(
            new[] { ActivityReservationErrors.AppointmentInPast }, errors);
    }

    // Account A cannot use a confirmed stay belonging to account B.
    [TestMethod]
    public void S2dCanBookStay_OtherUsersStay_ReturnsFalse()
    {
        stay.UserId = 2;

        bool canBook = ActivityReservationValidator.CanBookStay(account, stay);

        Assert.IsFalse(canBook);
    }

    // The requested departure is in the future but before check-in.
    [TestMethod]
    public void S3aValidateDate_BeforeCheckIn_OutsideStayError()
    {
        DateTime date = new DateTime(2027, 3, 9);
        DateTime currentTime = new DateTime(2027, 3, 8, 7, 0, 0);

        var errors = logic.ValidateDate(stay, activity, date, currentTime);

        CollectionAssert.AreEqual(
            new[] { ActivityReservationErrors.OutsideStay }, errors);
    }

    // Checkout day is excluded from the permitted activity dates.
    [TestMethod]
    public void S3bValidateDate_OnCheckout_OutsideStayError()
    {
        DateTime date = new DateTime(2027, 3, 13);

        var errors = logic.ValidateDate(stay, activity, date, now);

        CollectionAssert.AreEqual(
            new[] { ActivityReservationErrors.OutsideStay }, errors);
    }

    // A previous day's departure is rejected even when it falls within the stay.
    [TestMethod]
    public void S4aValidateReservation_PastDay_AppointmentInPastError()
    {
        DateTime date = new DateTime(2027, 3, 11);
        DateTime currentTime = new DateTime(2027, 3, 12, 7, 0, 0);

        var errors = logic.ValidateReservation(
            stay, activity, date, 1, new List<ActivityReservationModel>(), currentTime);

        CollectionAssert.AreEqual(
            new[] { ActivityReservationErrors.AppointmentInPast }, errors);
    }

    // Today's fixed departure has passed; the next day's departure is still valid.
    [TestMethod]
    public void S4bValidateReservation_PastDepartureThenNextDay_AppointmentInPastError()
    {
        DateTime pastDate = new DateTime(2027, 3, 11);
        DateTime futureDate = new DateTime(2027, 3, 12);
        DateTime currentTime = new DateTime(2027, 3, 11, 8, 1, 0);
        var bookings = new List<ActivityReservationModel>();

        var pastErrors = logic.ValidateReservation(
            stay, activity, pastDate, 1, bookings, currentTime);
        var futureErrors = logic.ValidateReservation(
            stay, activity, futureDate, 1, bookings, currentTime);

        CollectionAssert.AreEqual(
            new[] { ActivityReservationErrors.AppointmentInPast }, pastErrors);
        Assert.IsEmpty(futureErrors);
        Assert.AreEqual(new DateTime(2027, 3, 12, 8, 0, 0),
            logic.CalculateStartTime(activity, futureDate));
    }

    // Reject zero people, then accept one person.
    [TestMethod]
    public void S5aValidatePartySize_ZeroThenOne_PartySizeBelowOneError()
    {
        var invalidErrors = logic.ValidatePartySize(0, stay.Adults, stay.Children, 20);
        var validErrors = logic.ValidatePartySize(1, stay.Adults, stay.Children, 20);

        CollectionAssert.AreEqual(
            new[] { ActivityReservationErrors.PartySizeBelowOne }, invalidErrors);
        Assert.IsEmpty(validErrors);
    }

    // Reject a negative group size, then accept one person.
    [TestMethod]
    public void S5bValidatePartySize_NegativeThenOne_PartySizeBelowOneError()
    {
        var invalidErrors = logic.ValidatePartySize(-1, stay.Adults, stay.Children, 20);
        var validErrors = logic.ValidatePartySize(1, stay.Adults, stay.Children, 20);

        CollectionAssert.AreEqual(
            new[] { ActivityReservationErrors.PartySizeBelowOne }, invalidErrors);
        Assert.IsEmpty(validErrors);
    }

    // Two adults and two children allow at most four people.
    [TestMethod]
    public void S5cValidatePartySize_FiveThenFour_PartySizeExceedsGuestCountError()
    {
        var invalidErrors = logic.ValidatePartySize(5, stay.Adults, stay.Children, 20);
        var validErrors = logic.ValidatePartySize(4, stay.Adults, stay.Children, 20);

        CollectionAssert.AreEqual(
            new[] { ActivityReservationErrors.PartySizeExceedsGuestCount }, invalidErrors);
        Assert.IsEmpty(validErrors);
    }

    // Two people do not fit in the one remaining place, but one person does.
    [TestMethod]
    public void S6aValidateReservation_OnePlaceLeft_InsufficientCapacityError()
    {
        DateTime date = new DateTime(2027, 3, 11);
        var bookings = new List<ActivityReservationModel>
        {
            new ActivityReservationModel
            {
                ActivityId = activity.ActivityId,
                ReservationDate = date,
                PartySize = 19,
                Status = "confirmed",
            },
        };

        int remainingCapacity = logic.GetRemainingCapacity(activity, bookings, date);
        var invalidErrors = logic.ValidateReservation(stay, activity, date, 2, bookings, now);
        var validErrors = logic.ValidateReservation(stay, activity, date, 1, bookings, now);

        Assert.AreEqual(1, remainingCapacity);
        CollectionAssert.AreEqual(
            new[] { ActivityReservationErrors.InsufficientCapacity }, invalidErrors);
        Assert.IsEmpty(validErrors);
    }

    // A fully booked departure has no places; the next date still has capacity.
    [TestMethod]
    public void S6bValidateReservation_FullDepartureThenNextDate_InsufficientCapacityError()
    {
        DateTime fullDate = new DateTime(2027, 3, 11);
        DateTime availableDate = new DateTime(2027, 3, 12);
        var bookings = new List<ActivityReservationModel>
        {
            new ActivityReservationModel
            {
                ActivityId = activity.ActivityId,
                ReservationDate = fullDate,
                PartySize = 20,
                Status = "confirmed",
            },
        };

        var invalidErrors = logic.ValidateReservation(stay, activity, fullDate, 1, bookings, now);
        var validErrors = logic.ValidateReservation(stay, activity, availableDate, 1, bookings, now);

        Assert.AreEqual(0, logic.GetRemainingCapacity(activity, bookings, fullDate));
        Assert.AreEqual(20, logic.GetRemainingCapacity(activity, bookings, availableDate));
        CollectionAssert.AreEqual(
            new[] { ActivityReservationErrors.InsufficientCapacity }, invalidErrors);
        Assert.IsEmpty(validErrors);
    }
}
