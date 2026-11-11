namespace RoomBooking.Service;

//What is wrong with one invitee email on a new booking. The form shows it next to that email (spec 04).
public enum InviteeProblem
{
    NotRegistered, //No registered student has this email.
    Repeated,      //The same student is already earlier in the list, perhaps spelled differently.
    Organiser      //It is the organiser's own email. They are already a member.
}
