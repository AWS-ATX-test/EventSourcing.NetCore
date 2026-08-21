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
}

public class ReservationShortInfoProjection : SingleStreamProjection<ReservationShortInfo, Guid>
{
    public void Apply(TentativeReservationCreated @event, ReservationShortInfo item)
    {
        item.Id = @event.ReservationId;
        item.Number = @event.Number;
        item.Status = ReservationStatus.Tentative;
    }

    public void Apply(ReservationConfirmed @event, ReservationShortInfo item)
    {
        item.Status = ReservationStatus.Confirmed;
    }

    public bool ShouldDelete(ReservationCancelled @event) => true;
}
