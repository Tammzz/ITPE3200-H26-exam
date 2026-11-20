using RoomBooking.Models;

namespace RoomBooking.Service;

//What a student sees about an activity before joining. No members, chat or description (spec 05).
public record ActivityPreview(int BookingId, string Title, string RoomName, string Campus, string Building, int Floor,
    DateTime StartUtc, DateTime EndUtc, string? ActivityProgramme, string? CourseCode, int SeatsReserved, int Capacity);

//The preview plus what the page needs to choose its action: this student's own status on the booking (null if none) and whether it is still open.
public record ActivityPreviewResult(ActivityPreview Preview, ParticipantStatus? StudentStatus, bool IsOpen);
