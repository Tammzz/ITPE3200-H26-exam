namespace RoomBooking.Helpers;

//The equipment names used in the prototypes, in the order the filter checkboxes show them.
//Sample data and filters must use these exact strings, because Room.Equipment is matched by value.
public static class EquipmentOptions
{
    public const string Whiteboard = "Whiteboard";
    public const string Display = "Display";
    public const string PowerOutlets = "Power outlets";
    public const string Blackboard = "Blackboard";
    public const string Projector = "Projector";

    public static readonly IReadOnlyList<string> All = [Whiteboard, Display, PowerOutlets, Blackboard, Projector];

    //The icon for an equipment name in wwwroot/icons/sprite.svg: the name in lower case with hyphens ("Power outlets" -> "power-outlets").
    public static string IconId(string name) => name.ToLowerInvariant().Replace(' ', '-');
}
