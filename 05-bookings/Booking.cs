using Project.Domain.Common;
using Project.Domain.Enums;
using Project.Domain.Exceptions;

namespace Project.Domain.Entities;

public class Booking : BaseEntity
{
    public Guid ClientId { get; set; }
    public Guid CoachId { get; set; }
    public Guid? CoachPackageId { get; set; }
    public Guid? GymId { get; set; }

    public DateTimeOffset StartAt { get; set; }
    public DateTimeOffset EndAt { get; set; }
    public BookingStatus Status { get; private set; } = BookingStatus.Requested;

    public string? ClientNote { get; set; }
    public string? CoachNote { get; set; }

    // Snapshots. The coach can change the package later, but not what this client agreed to.
    // The currency has no default, so nobody can forget to copy it from the package.
    public string? PackageTitleSnapshot { get; set; }
    public decimal PriceSnapshotAmount { get; set; }
    public required Currency CurrencySnapshotCode { get; set; }
    public int? SessionsCountSnapshot { get; set; }
    public int? DurationDaysSnapshot { get; set; }

    public Client Client { get; set; } = default!;
    public Coach Coach { get; set; } = default!;
    public CoachPackage? Package { get; set; }
    public Gym? Gym { get; set; }

    public Review? Review { get; set; }

    /// <summary>
    /// Creates a new request and copies the price and details from the package.
    /// The package must be loaded together with its service.
    /// </summary>
    public static Booking Request(
        Client client,
        CoachPackage package,
        DateTimeOffset startAt,
        DateTimeOffset endAt,
        string? clientNote = null)
    {
        if (endAt <= startAt)
        {
            throw new BusinessRuleException("A booking must end after it starts.");
        }

        return new Booking
        {
            ClientId = client.Id,
            CoachId = package.Service.CoachId,
            CoachPackageId = package.Id,
            StartAt = startAt,
            EndAt = endAt,
            ClientNote = clientNote,
            PackageTitleSnapshot = package.Service.Title,
            PriceSnapshotAmount = package.PriceAmount,
            CurrencySnapshotCode = package.CurrencyCode,
            SessionsCountSnapshot = package.SessionsCount,
            DurationDaysSnapshot = package.DurationDays
        };
    }

    public void Confirm() => ChangeStatus(BookingStatus.Confirmed, BookingStatus.Requested);

    // The client can cancel before and after the coach confirms.
    public void Cancel() => ChangeStatus(BookingStatus.Canceled, BookingStatus.Requested, BookingStatus.Confirmed);

    public void Complete() => ChangeStatus(BookingStatus.Completed, BookingStatus.Confirmed);

    public void MarkNoShow() => ChangeStatus(BookingStatus.NoShow, BookingStatus.Confirmed);

    // The only place where the status changes, so a canceled booking cannot be confirmed by mistake.
    // The entity only says which rule is broken. GlobalExceptionHandler turns that into a ProblemDetails response.
    private void ChangeStatus(BookingStatus next, params BookingStatus[] allowedFrom)
    {
        if (!allowedFrom.Contains(Status))
        {
            throw new BusinessRuleException($"A booking cannot go from {Status} to {next}.");
        }

        Status = next;
    }
}
