# Phase 02 spec overview

The task checklist and dependencies for the full MVC app. The [phase allocation](../../docs/planning/phase-02.md#task-allocation) groups tasks by owner and project area. Each checkbox below links to its spec, where requirements and evidence stay. Update the spec and this checklist together.

Use S05T01 within this phase, or P02-S05T01 when referring across phases. Task numbers follow their order within each spec. Update linked references whenever tasks are renumbered.

Open questions use separate decision IDs, such as D02. The [review guide](../../docs/reviews/README.md) links each decision to its proposal and affected work. Reviews hold team choices; this overview tracks implementation tasks.

## Connections between specs

The Work lists show each task's input dependencies. This table summarises cross-spec handovers. **Needs first** is the input to build against. **Later dependencies** can progress in parallel, but is needed for the complete journey. Where a linked task has several parts, the note names the part needed.

| Work | Needs first | Later dependencies and notes |
| --- | --- | --- |
| [S06T02](06-student-profile-backend-tara.md#s06t02) Student creation/validation | [S06T01](06-student-profile-backend-tara.md#s06t01), [S05T01](05-authentication-authorisation-tammzz.md#s05t01) | Owned by @Tammzz. Supplies registration's Student record |
| [S05T02](05-authentication-authorisation-tammzz.md#s05t02) Account operations | [S06T02](06-student-profile-backend-tara.md#s06t02) | Registration saves Identity and Student together |
| [S05T03](05-authentication-authorisation-tammzz.md#s05t03) Sessions/security | [S05T01](05-authentication-authorisation-tammzz.md#s05t01), [S06T01](06-student-profile-backend-tara.md#s06t01) | Can be built alongside account operations |
| [S05T04](05-authentication-authorisation-tammzz.md#s05t04) Demo account/profile seed | [S05T02](05-authentication-authorisation-tammzz.md#s05t02) | Owned by @Tammzz. Supplies the accounts used by [S04T03](04-message-and-participants-bhavan.md#s04t03) |
| [S04T02](04-message-and-participants-bhavan.md#s04t02) Domain relationships | [S04T01](04-message-and-participants-bhavan.md#s04t01), [S06T01](06-student-profile-backend-tara.md#s06t01) | Participant mapping can progress while [D14](../../docs/reviews/README.md#p02-d14) settles Message validation |
| [S04T03](04-message-and-participants-bhavan.md#s04t03) Migration and owner mapping | [S04T02](04-message-and-participants-bhavan.md#s04t02) | Migration can come first. Owner mapping waits for [S05T04](05-authentication-authorisation-tammzz.md#s05t04) |
| [S06T03](06-student-profile-backend-tara.md#s06t03) Profile reads/updates | [S06T02](06-student-profile-backend-tara.md#s06t02) | Signed-in profile journeys use [S05T02](05-authentication-authorisation-tammzz.md#s05t02) |
| [S06T04](06-student-profile-backend-tara.md#s06t04) Profile deletion | [S04T02](04-message-and-participants-bhavan.md#s04t02), [S05T03](05-authentication-authorisation-tammzz.md#s05t03), [S07T02](07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t02) | Needs the schema from [S04T03](04-message-and-participants-bhavan.md#s04t03) and Tara's attendance/ending work (spec needed) |
| [S05T05](05-authentication-authorisation-tammzz.md#s05t05) Auth MVC | [S01T02](01-full-project-figma-tammzz.md#s01t02), [S01T04](01-full-project-figma-tammzz.md#s01t04) | Connect [S05T02](05-authentication-authorisation-tammzz.md#s05t02), [S05T03](05-authentication-authorisation-tammzz.md#s05t03). Account-deletion screens also need [S01T11](01-full-project-figma-tammzz.md#s01t11), [S06T04](06-student-profile-backend-tara.md#s06t04) |
| [S05T06](05-authentication-authorisation-tammzz.md#s05t06) Feature permissions | [S05T02](05-authentication-authorisation-tammzz.md#s05t02), [S05T03](05-authentication-authorisation-tammzz.md#s05t03) | Connect organiser/membership checks as [S04T03](04-message-and-participants-bhavan.md#s04t03), [S07T03](07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t03), [S07T04](07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t04) become available |
| [S07T01](07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t01) Activity data/search | [S02T03](02-database-migrations-bhavan.md#s02t03) and [D15](../../docs/reviews/README.md#p02-d15) | Seat counts use [S07T02](07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t02) |
| [S07T02](07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t02) Participant repository | [S04T02](04-message-and-participants-bhavan.md#s04t02) | Persisted queries need the migration in [S04T03](04-message-and-participants-bhavan.md#s04t03) |
| [S07T03](07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t03) Public joining | [S07T01](07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t01), [S07T02](07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t02) | Release checks use [D07](../../docs/reviews/README.md#p02-d07) and Tara's attendance/ending work (spec needed) |
| [S07T04](07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t04) Invitations | [S07T02](07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t02) | Shares seat/conflict checks with [S07T03](07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t03). Early-release expiry needs Tara's attendance/ending work |
| [S07T05](07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t05) Activity/invitation MVC | [S01T06](01-full-project-figma-tammzz.md#s01t06), [S01T07](01-full-project-figma-tammzz.md#s01t07), [S01T08](01-full-project-figma-tammzz.md#s01t08), [S05T02](05-authentication-authorisation-tammzz.md#s05t02), [S05T03](05-authentication-authorisation-tammzz.md#s05t03) | Connect the backend from [S07T01](07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t01), [S07T03](07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t03), [S07T04](07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t04) |
| [S05T07](05-authentication-authorisation-tammzz.md#s05t07) Auth verification | [S05T02](05-authentication-authorisation-tammzz.md#s05t02), [S05T03](05-authentication-authorisation-tammzz.md#s05t03), [S05T04](05-authentication-authorisation-tammzz.md#s05t04), [S05T05](05-authentication-authorisation-tammzz.md#s05t05) | Feature-permission cases also need [S05T06](05-authentication-authorisation-tammzz.md#s05t06) and the relevant feature operations |
| [S07T06](07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t06) Feature verification | [S07T05](07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t05) | Release/expiry cases need Tara's attendance/ending implementation |

Use model contracts for the ERD; backend implementation need not be finished first. Attendance/ending and chat still need specs.

Startup order: migrations, room/booking seed, account/profile seed, then booking-owner mapping. Both account/profile seeding and owner mapping must run when rooms already exist. One author changes the EF model/snapshot at a time.

## Checklist

Each task is a deliverable. Revisions, corrections and implementation details stay within that task. Specs can progress in parallel where their dependencies allow it.

### Database foundation - @Bhavan

- [X] [S02T01](02-database-migrations-bhavan.md#s02t01) - Set up EF migration tooling and usage instructions
- [X] [S02T02](02-database-migrations-bhavan.md#s02t02) - Create the initial database migration
- [X] [S02T03](02-database-migrations-bhavan.md#s02t03) - Apply migrations and seed sample data at startup

### Booking service - @Bhavan

- [X] [S03T01](03-booking-service-bhavan.md#s03t01) - Implement the booking service and its repository contract
- [X] [S03T02](03-booking-service-bhavan.md#s03t02) - Connect booking creation and editing to the service
- [X] [S03T03](03-booking-service-bhavan.md#s03t03) - Handle booking saves within transactions

### Student profiles - @Tara: storage, @Tammzz: registration, remaining owners pending

- [X] [S06T01](06-student-profile-backend-tara.md#s06t01) - Implement the Student/Identity storage foundation
- [ ] [S06T02](06-student-profile-backend-tara.md#s06t02) - Implement Student creation and validation for registration
- [ ] [S06T03](06-student-profile-backend-tara.md#s06t03) - Implement profile reads and updates
- [ ] [S06T04](06-student-profile-backend-tara.md#s06t04) - Implement profile deletion while preserving shared history

### Shared design - @Tammzz

- [X] [S01T01](01-full-project-figma-tammzz.md#s01t01) - Inventory the reusable components and design tokens
- [X] [S01T02](01-full-project-figma-tammzz.md#s01t02) - Design registration and sign-in
- [X] [S01T03](01-full-project-figma-tammzz.md#s01t03) - Design profile viewing, editing and password changes
- [X] [S01T04](01-full-project-figma-tammzz.md#s01t04) - Design guest booking and sign-in entry points
- [X] [S01T05](01-full-project-figma-tammzz.md#s01t05) - Organise the Figma workspace
- [ ] [S01T06](01-full-project-figma-tammzz.md#s01t06) - Design booking creation and confirmation
- [ ] [S01T07](01-full-project-figma-tammzz.md#s01t07) - Design activity discovery and joining
- [ ] [S01T08](01-full-project-figma-tammzz.md#s01t08) - Design My bookings and invitation responses
- [ ] [S01T09](01-full-project-figma-tammzz.md#s01t09) - Design chat and message management
- [ ] [S01T10](01-full-project-figma-tammzz.md#s01t10) - Design attendance and session ending
- [ ] [S01T11](01-full-project-figma-tammzz.md#s01t11) - Design account/profile deletion
- [ ] [S01T12](01-full-project-figma-tammzz.md#s01t12) - Maintain the sitemap, user flows and device walkthroughs
- [ ] [S01T13](01-full-project-figma-tammzz.md#s01t13) - Design the full-app ERD
- [ ] [S01T14](01-full-project-figma-tammzz.md#s01t14) - Verify the designs and prepare the MVC handoff

### Domain relationships - @Bhavan

- [X] [S04T01](04-message-and-participants-bhavan.md#s04t01) - Draft the Message and BookingParticipant models
- [ ] [S04T02](04-message-and-participants-bhavan.md#s04t02) - Implement domain relationships, keys and deletion behaviour
- [ ] [S04T03](04-message-and-participants-bhavan.md#s04t03) - Add the domain migration and map sample booking owners

### Authentication and authorisation - @Tammzz

- [X] [S05T01](05-authentication-authorisation-tammzz.md#s05t01) - Define authentication behaviour and security rules
- [ ] [S05T02](05-authentication-authorisation-tammzz.md#s05t02) - Implement registration, sign-in and password-change operations
- [ ] [S05T03](05-authentication-authorisation-tammzz.md#s05t03) - Implement session management and account security
- [ ] [S05T04](05-authentication-authorisation-tammzz.md#s05t04) - Seed demo accounts and Student profiles
- [ ] [S05T05](05-authentication-authorisation-tammzz.md#s05t05) - Build the authentication forms and controllers
- [ ] [S05T06](05-authentication-authorisation-tammzz.md#s05t06) - Connect identity and permissions to feature controllers
- [ ] [S05T07](05-authentication-authorisation-tammzz.md#s05t07) - Verify authentication and prepare the implementation handoff

### Activity discovery, joining and invitations - @Bhavan / @Tammzz

- [ ] [S07T01](07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t01) - Implement activity fields, search filters and previews
- [ ] [S07T02](07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t02) - Implement participant data access and coordinated transactions
- [ ] [S07T03](07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t03) - Implement public joining, capacity and conflict checks
- [ ] [S07T04](07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t04) - Implement invitations, responses and expiry
- [ ] [S07T05](07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t05) - Build feature views/controllers and connect them to the backend
- [ ] [S07T06](07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t06) - Verify the completed journeys and failure cases
