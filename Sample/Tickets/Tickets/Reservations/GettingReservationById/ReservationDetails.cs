using Marten.Events.Aggregation;
using Tickets.Reservations.CancellingReservation;
using Tickets.Reservations.ChangingReservationSeat;
using Tickets.Reservations.ConfirmingReservation;
using Tickets.Reservations.CreatingTentativeReservation;

namespace Tickets.Reservations.GettingReservationById;

public class ReservationDetails
{
    public Guid Id { get; set; }

    public string Number { get; set; } = default!;

    public Guid SeatId { get; set; }

    public ReservationStatus Status { get; set; }

    public int Version { get; set; }
}

public class ReservationDetailsProjection: SingleStreamProjection<ReservationDetails, Guid>
{
    public void Apply(TentativeReservationCreated @event, ReservationDetails item)
    {
        item.Id = @event.ReservationId;
        item.SeatId = @event.SeatId;
        item.Number = @event.Number;
        item.Status = ReservationStatus.Tentative;
    }

    public void Apply(ReservationSeatChanged @event, ReservationDetails item)
    {
        item.SeatId = @event.SeatId;
    }

    public void Apply(ReservationConfirmed @event, ReservationDetails item)
    {
        item.Status = ReservationStatus.Confirmed;
    }

    public void Apply(ReservationCancelled @event, ReservationDetails item)
    {
        item.Status = ReservationStatus.Cancelled;
    }
}
