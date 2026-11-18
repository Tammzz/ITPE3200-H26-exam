namespace RoomBooking.ViewModels;

/* The email posted by Invite students on the Members tab ("Invite.Email"). Only the email comes from the form:
   the booking comes from the address and the organiser from the sign-in. BookingsController checks that the email
   is given and well formed; the participation service then checks everything else. */
public class InviteInput
{
    public string? Email { get; set; }
}
