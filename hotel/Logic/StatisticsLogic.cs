public class StatisticsLogic
{
    public ResortStatisticsModel GetResortStatistics(
        DateTime? today = null, DateTime? startDate = null, DateTime? endDate = null, int? resortLocationId = null)
    {
        DateTime reportDate = (today ?? DateTime.Today).Date;
        var data = StatisticsAccess.GetResortStatisticsData(resortLocationId);
        var reservationsById = data.Reservations.ToDictionary(item => item.ReservationId);
        var allConfirmedReservations = data.Reservations
            .Where(item => HasStatus(item.Status, "confirmed"))
            .ToList();
        var periodReservations = data.Reservations
            .Where(item => IsInPeriod(item.CheckInDate, startDate, endDate))
            .ToList();
        var confirmedReservations = periodReservations
            .Where(item => HasStatus(item.Status, "confirmed"))
            .ToList();
        var periodReviews = data.Reviews
            .Where(review => IsInPeriod(review.CreatedAt, startDate, endDate))
            .ToList();
        var activeRoomIds = data.Rooms
            .Where(room => HasStatus(room.Status, "active"))
            .Select(room => room.RoomId)
            .Distinct()
            .ToList();
        var occupiedRoomIds = data.ReservationRooms
            .Where(assignment =>
                activeRoomIds.Contains(assignment.RoomId)
                && reservationsById.TryGetValue(assignment.ReservationId, out var reservation)
                && HasStatus(reservation.Status, "confirmed")
                && IsStayingOn(reservation, reportDate)
            )
            .Select(assignment => assignment.RoomId)
            .Distinct()
            .ToList();
        var confirmedFacilityBookings = data.FacilityReservations
            .Where(booking =>
                HasStatus(booking.Status, "confirmed")
                && IsInPeriod(booking.ReservationDate, startDate, endDate)
                && reservationsById.TryGetValue(booking.ReservationId, out var reservation)
                && HasStatus(reservation.Status, "confirmed")
            )
            .ToList();

        int totalReservations = periodReservations.Count;
        int cancelledReservations = periodReservations.Count(
            item => HasStatus(item.Status, "cancelled"));
        int totalReviews = periodReviews.Count;
        decimal confirmedBookingValue = confirmedReservations.Sum(item => item.TotalCost);
        var serviceNames = data.FacilityServices.ToDictionary(
            service => service.FacilityServiceId,
            service => service.Name
        );
        var mostBookedService = confirmedFacilityBookings
            .GroupBy(booking => booking.FacilityServiceId)
            .Select(group => new
            {
                Name = serviceNames[group.Key],
                Count = group.Count(),
            })
            .OrderByDescending(service => service.Count)
            .ThenBy(service => service.Name, StringComparer.Ordinal)
            .FirstOrDefault();

        return new ResortStatisticsModel
        {
            StartDate = startDate,
            EndDate = endDate,
            TotalReservations = totalReservations,
            ConfirmedReservations = confirmedReservations.Count,
            CancelledReservations = cancelledReservations,
            RegisteredGuests = data.Accounts.Count(account => HasStatus(account.Role, "guest")),
            ActiveRooms = activeRoomIds.Count,
            OccupiedRoomsToday = occupiedRoomIds.Count,
            AvailableRoomsToday = Math.Max(0, activeRoomIds.Count - occupiedRoomIds.Count),
            OccupancyPercentage = activeRoomIds.Count == 0
                ? 0
                : occupiedRoomIds.Count * 100m / activeRoomIds.Count,
            GuestsStayingToday = allConfirmedReservations
                .Where(reservation => IsStayingOn(reservation, reportDate))
                .Sum(GetGuestCount),
            ArrivingGuestsToday = allConfirmedReservations
                .Where(reservation => reservation.CheckInDate.Date == reportDate)
                .Sum(GetGuestCount),
            DepartingGuestsToday = allConfirmedReservations
                .Where(reservation => reservation.CheckOutDate.Date == reportDate)
                .Sum(GetGuestCount),
            CancellationPercentage = totalReservations == 0
                ? 0
                : cancelledReservations * 100m / totalReservations,
            ConfirmedBookingValue = confirmedBookingValue,
            AverageConfirmedBookingValue = confirmedReservations.Count == 0
                ? 0
                : confirmedBookingValue / confirmedReservations.Count,
            TotalReviews = totalReviews,
            AverageReviewRating = totalReviews == 0
                ? 0
                : (decimal)periodReviews.Average(review => review.Rating),
            ConfirmedFacilityBookings = confirmedFacilityBookings.Count,
            MostBookedServiceName = mostBookedService?.Name,
            MostBookedServiceCount = mostBookedService?.Count ?? 0,
            ReviewsByRating = Enumerable.Range(1, 5)
                .Select(rating => new RatingStatistics
                {
                    Rating = rating,
                    ReviewCount = periodReviews.Count(review => review.Rating == rating),
                })
                .ToList(),
            BookingsByFacility = data.Facilities
                .Select(facility => new FacilityBookingStatistics
                {
                    FacilityName = facility.Name,
                    ConfirmedBookings = confirmedFacilityBookings.Count(
                        booking => booking.FacilityId == facility.FacilityId
                    ),
                })
                .OrderBy(facility => facility.FacilityName)
                .ToList(),
        };
    }

    public (DateTime StartDate, DateTime EndDate, string? Error) ValidateDateRange(
        string startInput, string endInput)
    {
        if (!DateTime.TryParseExact(startInput.Trim(), "yyyy-MM-dd", null,
                System.Globalization.DateTimeStyles.None, out DateTime startDate))
            return (startDate, startDate, "Invalid start date. Use the format yyyy-MM-dd.");

        if (!DateTime.TryParseExact(endInput.Trim(), "yyyy-MM-dd", null,
                System.Globalization.DateTimeStyles.None, out DateTime endDate))
            return (startDate, endDate, "Invalid end date. Use the format yyyy-MM-dd.");

        if (endDate < startDate)
            return (startDate, endDate, "The end date cannot be before the start date.");

        return (startDate, endDate, null);
    }

    public static bool IsInPeriod(DateTime date, DateTime? startDate, DateTime? endDate)
    {
        if (startDate == null || endDate == null)
            return true;

        return date.Date >= startDate.Value.Date && date.Date <= endDate.Value.Date;
    }

    private static bool HasStatus(string? actual, string expected)
    {
        return string.Equals(actual, expected, StringComparison.OrdinalIgnoreCase);
    }

    private static int GetGuestCount(ReservationModel reservation)
    {
        return reservation.Adults + reservation.Children;
    }

    private static bool IsStayingOn(ReservationModel reservation, DateTime date)
    {
        return reservation.CheckInDate.Date <= date && reservation.CheckOutDate.Date > date;
    }
}
