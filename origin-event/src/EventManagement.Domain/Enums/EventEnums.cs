namespace EventManagement.Domain.Enums;

public enum EventStatus { Draft, Published, Cancelled, Completed }
public enum BookingStatus { Confirmed, Waitlisted, Cancelled, Attended }
public enum NotificationType { BookingConfirmation, Cancellation, Reminder, WaitlistPromotion, EventUpdate }
