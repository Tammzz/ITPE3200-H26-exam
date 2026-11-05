# Activity search and courses

Status: Approved

Specs: [01: Shared full-app Figma design](../../specs/phase-02/01-full-project-figma-tammzz.md), [05: Authentication and authorisation](../../specs/phase-02/05-authentication-authorisation-tammzz.md), [07: Activity discovery, joining and invitations](../../specs/phase-02/07-activity-discovery-joining-invitations-bhavan-tammzz.md)

Decision: [P02-D04](README.md#p02-d04)

Use the programme options, search rules and course list below for activities.

<a id="d04"></a>

## D04 · Activity search and courses

Spec tasks: [S01T06](../../specs/phase-02/01-full-project-figma-tammzz.md#s01t06), [S01T07](../../specs/phase-02/01-full-project-figma-tammzz.md#s01t07), [S05T06](../../specs/phase-02/05-authentication-authorisation-tammzz.md#s05t06), [S07T01](../../specs/phase-02/07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t01), [S07T05](../../specs/phase-02/07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t05)

### Search and preview

- Use the existing programmes: Bachelor in IT (BIT), MSc in Nursing (MSN) and BSc in Astrobiology
- Reuse Book a room's date/time, campus, building, floor, room-capacity and equipment filters. Add programme and course
- Search public bookings for signed-in students. “Vacant only” remains a room-search control
- Preview: activity title, room, time, course/programme and remaining places. Participant details and chat require membership
- The programme/course describes the activity, regardless of what its organiser studies

### Course options

Alderwick courses use fictional codes, based on real teaching topics.

| Programme           | Fictional code | Course                          |
| ------------------- | -------------- | ------------------------------- |
| Bachelor in IT      | IT2100         | Database Systems                |
| Bachelor in IT      | IT2200         | Web Applications                |
| Bachelor in IT      | IT2300         | Information Security            |
| MSc in Nursing      | NUR5100        | Evidence-Based Nursing          |
| MSc in Nursing      | NUR5200        | Clinical Assessment             |
| MSc in Nursing      | NUR5300        | Pharmacology and Patient Safety |
| BSc in Astrobiology | AST2100        | Origins of Life                 |
| BSc in Astrobiology | AST2200        | Planetary Habitability          |
| BSc in Astrobiology | AST2300        | Life in Extreme Environments    |

[Spec 07](../../specs/phase-02/07-activity-discovery-joining-invitations-bhavan-tammzz.md) covers activity data, discovery and MVC integration. Course data and Figma controls have not been updated.

### Research basis

- IT: [Østfold&#39;s information systems study plan](https://www.hiof.no/studier/programmer/itbinf-bachelorstudium-i-informasjonssystemer/studieplaner/h2026.html) covers databases, web applications and information security
- Nursing: [Southampton&#39;s MSc Adult Nursing](https://www.southampton.ac.uk/courses/nursing-adult-masters-msc) covers evidence-based practice, health assessment and pharmacology
- Astrobiology: [Edinburgh&#39;s undergraduate course outline](https://www.drps.ed.ac.uk/24-25/dpt/cxphys08051.htm) covers life's origins, planetary habitability and extreme environments
