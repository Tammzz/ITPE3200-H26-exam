# Vision

Copy this file as `my-vision.md` and fill in your own details. The `my-*` files stay local and are Git-ignored.

## Long-term vision (beyond Subapp 1)

A responsive website for university students to reserve group rooms, join public bookings and coordinate activities before and after meeting. The two main routes are **Book a room** for an existing group and **Join a room** through a public booking.

Students can find a suitable room and time, reserve it immediately, and invite others without waiting for their replies. Public bookings offer available seats or a waitlist. At least two members must check in within 15 minutes of the start, or the room is released; the organiser does not have to be one of them. Afterwards, chat becomes read-only for authorised members, with optional contact sharing, personal statistics and Book again using a new date and fresh invitations.

The aim is to prevent conflicting or unused reservations and make group coordination easier. A management user maintains rooms, equipment and teaching/exam reservations. The prototype uses a fictional university and test student accounts.

Designs start with mobile layouts and will also cover tablets and desktop browsers. This is a website, with a header and hamburger menu on mobile.

Full-project designs: [Mobile wireframes & flows](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=286-5112), [Mobile walkthrough](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=106-2001) and [Sitemap](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=286-5114).

## Current direction

The [first phase](phases/phase-01.md) is a minimal MVC application for the first hand-in:

- ASP.NET Core 10 MVC with server-rendered Razor views.
- Exactly two entities: Room and Booking
- Room browsing and booking CRUD, implementing the agreed [Subapp 1 wireframes](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=0-1).
- **DM Sans for website headings and body**, revisable later. Lato remains the wireframe font.

Accounts, joining, invitations, attendance, chat, notifications and management features are outside this delivery. Subapp 1 has no authentication or User entity; the demo student is presentation data only. The scope above describes the team's delivery; each member works only on their assigned part.

## My role
My name: [name]

My role: [roles/tasks delegated to me by the team]

Other members handle: [their roles and tasks]

AI assistance should only cover my assigned work. Coordinate with the team if a change affects someone else's part.

## Where to continue
See my `docs/phases/my-phase-01.md` for progress and `specs/[task-file].md` for the current task. See the [AI workflow guide](ai-workflow-guide.md) for how to use these documents.
