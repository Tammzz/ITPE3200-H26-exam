// Room texts shared by the room and booking pages, as Subapp 1 writes them.

// The sprite icon for an equipment name: lower case with hyphens ("Power outlets" -> "power-outlets").
export const equipmentIcon = (item: string) => item.toLowerCase().replaceAll(' ', '-')

export const seatsText = (seats: number) => `${seats} ${seats === 1 ? 'seat' : 'seats'}`

// "Willow Campus · Building A · Floor 2".
export const locationText = (room: { campus: string; building: string; floor: number }) =>
  `${room.campus} · ${room.building} · Floor ${room.floor}`
