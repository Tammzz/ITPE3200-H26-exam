# Activity search and courses

Status: Approved

Specs: [01: Shared design](../../specs/phase-02/01-shared-design.md), [05: Participation and attendance](../../specs/phase-02/05-participation-attendance.md)

Decision: [P02-D04](README.md#p02-d04)

<a id="d04"></a>

## D04 · Activity search and courses

Concerns: @Bhavan, @Tammzz

Programme/course describes the activity rather than the organiser ([S05T01](../../specs/phase-02/05-participation-attendance.md#s05t01)). Use them when labelling a booking ([S01T06](../../specs/phase-02/01-shared-design.md#s01t06)) and filtering activities ([S01T07](../../specs/phase-02/01-shared-design.md#s01t07), [S05T08](../../specs/phase-02/05-participation-attendance.md#s05t08)). The [participation contract](../../specs/phase-02/05-participation-attendance.md#activity-data-and-discovery) owns filters, preview fields and access rules.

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

Activity fields and the course list are implemented in the backend. The design spec records current Figma coverage.

### Research basis

- IT: [Østfold&#39;s information systems study plan](https://www.hiof.no/studier/programmer/itbinf-bachelorstudium-i-informasjonssystemer/studieplaner/h2026.html) covers databases, web applications and information security
- Nursing: [Southampton&#39;s MSc Adult Nursing](https://www.southampton.ac.uk/courses/nursing-adult-masters-msc) covers evidence-based practice, health assessment and pharmacology
- Astrobiology: [Edinburgh&#39;s undergraduate course outline](https://www.drps.ed.ac.uk/24-25/dpt/cxphys08051.htm) covers life's origins, planetary habitability and extreme environments
