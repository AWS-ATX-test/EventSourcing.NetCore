using Marten.Events.Aggregation;
using Tickets.Reservations.CancellingReservation;
using Tickets.Reservations.ConfirmingReservation;
using Tickets.Reservations.CreatingTentativeReservation;

namespace Tickets.Reservations.GettingReservations;

public class ReservationShortInfo
{
    public Guid Id { get; set; }

    public string Number { get; set; } = default!;

    public ReservationStatus Status { get; set; }

    public void Apply(TentativeReservationCreated @event)
    {
        Id = @event.ReservationId;
        Number = @event.Number;
        Status = ReservationStatus.Tentative;
    }

    public void Apply(ReservationConfirmed @event)
    {
        Status = ReservationStatus.Confirmed;
    }
}

public class ReservationShortInfoProjection : SingleStreamProjection<ReservationShortInfo, Guid>
{
    public ReservationShortInfo Apply(TentativeReservationCreated @event, ReservationShortInfo current)
    {
        current.Apply(@event);
        return current;
    }

    public ReservationShortInfo Apply(ReservationConfirmed @event, ReservationShortInfo current)
    {
        current.Apply(@event);
        return current;
    }

    public bool ShouldDelete(ReservationCancelled @event) => true;
}
