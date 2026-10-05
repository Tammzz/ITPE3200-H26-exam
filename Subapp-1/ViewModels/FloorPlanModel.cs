namespace RoomBooking.ViewModels;

// Model for the _FloorPlan partial (Figma Booking / Directions / Mock floor plan), shared by Room reserved
// and Booking details. Location is "Willow Campus · Building A · Floor 2". FloorPlan is the map's file name
// without ".svg" (Helpers/FloorPlans), or null for a room that has no illustration.
public record FloorPlanModel(string RoomName, string Location, string? FloorPlan);
