namespace HotelTesting;

[TestClass]

public class AdminReservationTests
{
    private readonly List<ReservationModel> room1reservations =
    [
        // first stay: 1 – 5 Dec
        new ReservationModel { ReservationId = 1, Status = "confirmed",
            CheckInDate = new DateTime(2026, 12, 1), CheckOutDate = new DateTime(2026, 12, 5) },

        // second stay: 10 – 15 Dec
        new ReservationModel { ReservationId = 2, Status = "confirmed",
            CheckInDate = new DateTime(2026, 12, 10), CheckOutDate = new DateTime(2026, 12, 15) },

        // cancelled stay: 20 – 25 Dec
        new ReservationModel { ReservationId = 3, Status = "cancelled",
            CheckInDate = new DateTime(2026, 12, 20), CheckOutDate = new DateTime(2026, 12, 25) },

        // stay being edited: 16 – 19 Dec
        new ReservationModel { ReservationId = 4, Status = "confirmed",
            CheckInDate = new DateTime(2026, 12, 16), CheckOutDate = new DateTime(2026, 12, 19) },
    ];

    private readonly DateTime today = new DateTime(2026, 12, 1);

    // a confirmed reservation: 10 – 15 Dec
    private readonly ReservationModel confirmedReservation = new ReservationModel
    {
        ReservationId = 1,
        Status = "confirmed",
        CheckInDate = new DateTime(2026, 12, 10),
        CheckOutDate = new DateTime(2026, 12, 15),
    };

    // (H5A) room is free with no reservation on those dates
    [TestMethod]
    public void IsRoomFree_Between2Stays_ReturnsTrue()
    {
        bool result = new AdminLogic().IsRoomFree(room1reservations, 
            new DateTime(2026, 12, 6), 
            new DateTime(2026, 12, 9), 4);

        Assert.IsTrue(result);
    }

    // (H5B) checking in and out on the same day as other guests is allowed
    [TestMethod]
    public void IsRoomFree_CheckInOnCheckOutDay_ReturnsTrue()
    {
        bool result = new AdminLogic().IsRoomFree(room1reservations, 
            new DateTime(2026, 12, 5), 
            new DateTime(2026, 12, 10), 4);

        Assert.IsTrue(result);
    }

    // (H5C) room is free on cancelled reservation dates
    [TestMethod]
    public void IsRoomFree_DuringCancelledReservationDates_ReturnsTrue()
    {
        bool result = new AdminLogic().IsRoomFree(room1reservations, 
            new DateTime(2026, 12, 23), 
            new DateTime(2026, 12, 24), 4);

        Assert.IsTrue(result);
    }

    // (H5D) room is free during own reservation dates
    [TestMethod]
    public void IsRoomFree_DuringOwnReservationDates_ReturnsTrue()
    {
        bool result = new AdminLogic().IsRoomFree(room1reservations, 
            new DateTime(2026, 12, 18), 
            new DateTime(2026, 12, 19), 4);

        Assert.IsTrue(result);
    }

    // (H5E) room is free on the room with no reservation
    [TestMethod]
    public void IsRoomFree_NoReservations_ReturnsTrue()
    {
        bool result = new AdminLogic().IsRoomFree(new List<ReservationModel>(), 
            new DateTime(2026, 12, 01), 
            new DateTime(2026, 12, 20), 4);

        Assert.IsTrue(result);
    }

    // (S5A) room is not free on those dates which has reservation
    [TestMethod]
    public void IsRoomFree_DuringOtherReservationStay_ReturnsFalse()
    {
        bool result = new AdminLogic().IsRoomFree(room1reservations, 
            new DateTime(2026, 12, 11), 
            new DateTime(2026, 12, 14), 4);

        Assert.IsFalse(result);
    }

    // (H8) valid new dates for a confirmed reservation that hasn't ended
    [TestMethod]
    public void ValidateEdit_ValidReservationAndDates_NoErrors()
    {
        List<AdminReservationErrors> errors = new AdminLogic().ValidateEdit(confirmedReservation, 
            new DateTime(2026, 12, 10), new DateTime(2026, 12, 20), today);

        Assert.IsEmpty(errors);
    }

    // (H7A) a confirmed reservation cancelled
    [TestMethod]
    public void ValidateCancel_ValidReservation_NoErrors()
    {
        List<AdminReservationErrors> errors = new AdminLogic().ValidateCancel(confirmedReservation);

        Assert.IsEmpty(errors);
    }


    // (S3) reservation doesn't exist
    [TestMethod]
    public void ValidateEdit_ReservationIsNull_ReservationNotFoundError()
    {
        List<AdminReservationErrors> errors = new AdminLogic().ValidateEdit(null, 
            new DateTime(2026, 12, 5), new DateTime(2026, 12, 8), today);

        Assert.AreEqual(AdminReservationErrors.ReservationNotFound, errors[0]);
    }

    // (S6) a reservation whose stay is over can't be edited
    [TestMethod]
    public void ValidateEdit_StayAlreadyOver_ReservationAlreadyEndedError()
    {
        confirmedReservation.CheckInDate = new DateTime(2026, 11, 20);
        confirmedReservation.CheckOutDate = new DateTime(2026, 11, 25);

        List<AdminReservationErrors> errors = new AdminLogic().ValidateEdit(confirmedReservation,
            new DateTime(2026, 12, 10), new DateTime(2026, 12, 20), today);
        
        Assert.AreEqual(AdminReservationErrors.ReservationAlreadyEnded, errors[0]);
    }
}