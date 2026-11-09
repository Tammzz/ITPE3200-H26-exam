using RoomBooking.DAL;

namespace RoomBooking.Service;

//Activity discovery for Join a room (spec 05): search and previews. It only reads; joining and invitations are in IParticipationService.
public interface IActivityDiscoveryService
{
    Task<IReadOnlyList<ActivityPreview>> SearchActivities(ActivitySearch search, DateTime nowUtc);
}
