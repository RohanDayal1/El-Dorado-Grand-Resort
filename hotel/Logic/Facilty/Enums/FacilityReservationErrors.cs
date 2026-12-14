public enum FacilityReservationErrors
{
    ReservationNotFound,
    ReservationNotConfirmed,
    FacilityNotFound,
    ServiceNotFound,
    ServiceNotForFacility,
    FacilityNotInReservationLocation,
    InvalidServiceDuration,
    OutsideStay,
    AppointmentInPast,
    StartTimeNotOnHour,
    OpeningHoursUnavailable,
    OutsideOpeningHours,
    PartySizeBelowOne,
    PartySizeExceedsGuestCount,
    InsufficientCapacity
}