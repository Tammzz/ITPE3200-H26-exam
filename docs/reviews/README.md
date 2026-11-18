# Reviews and decisions

Reviews hold proposals, outcomes and reasons. Specs own current requirements and progress. After approval, link to the implementing tasks instead of keeping a second full contract. Keep sample bookings in the [single booking table](student-profile-review.md#sample-bookings); other reviews link to it.

Follow the [document authority rules](../README.md#which-document-owns-each-fact).

## How they connect

1. Add the question and its next decision ID to the register below
2. Write a proposal in `<topic>-review.md` or extend a related review. Include current behaviour, the proposed change and its backend work: fields, operations, queries, transactions, migrations and failures. Name owners and unresolved choices
3. Link it from the spec's Open decisions, naming who needs to respond and what is blocked
4. On approval, cite task IDs beside the behaviour or deliverable they cover. Update the requirements and allocation in the same commit, then remove the question from Open decisions

A review may cover several decisions or specs. Keep its IDs and outcomes.

Check the current code before proposing changes. Explain how each new rule would be stored and enforced, including repeated/simultaneous requests and changes to existing data. UI behaviour alone is not a backend contract. Keep technical proposals visibly separate from approved product rules; approval of one does not imply approval of the other. Omit unaffected areas and leave private helper names to implementation.

IDs restart per phase: `D01`, or `P02-D01` across phases. Append new IDs; never renumber or reuse them. Decision headings use `D04 · Course options`. Implementation tasks use separate IDs, such as `S03T02`.

## Preparation statuses

Use these five statuses for preparation docs and decision entries:

| Status         | Meaning                                |
| -------------- | -------------------------------------- |
| Needs proposal | Question listed, no proposal yet       |
| Open           | In review or awaiting a response       |
| Approved       | Accepted and linked to spec tasks      |
| Deferred       | Parked with a reason and revisit point |
| Rejected       | Final no, with no revisit planned      |

Needs proposal belongs in the register until a review exists. Label approved parts, but keep the review Open while other included proposals await a response. Approval does not mean implementation; specs use their own [statuses](../../specs/README.md#spec-format).

## Review header template

Keep these fields in order:

```text
Status: Approved

Specs: 05: Participation and attendance

Decision: P02-D02
```

Link official spec titles and decision IDs. Keep `Specs` and `Decision` for any number of links, separated by commas. Put reviewer names and phase context afterwards.

Keep the text about product behaviour. Add linked task IDs in brackets beside the sentence they support. Do not rewrite it as “S05T04 implements…” or add paragraphs just to explain task assignments. Use `###` subheadings only when the topic needs them. Keep task lists in the register, not below decision titles.

State rules directly, such as “Use one Check out action for both roles”. Avoid “the team chose” or “we agreed” framing; the status already records the decision.

```markdown
## D03 · Joining and seat limits

Public joining is first come, first served for free seats ([S01T07](../../specs/phase-02/01-shared-design.md#s01t07), [S05T08](../../specs/phase-02/05-participation-attendance.md#s05t08)). Repeated requests do not add another membership or seat ([S05T04](../../specs/phase-02/05-participation-attendance.md#s05t04)).
```

Use a decision title even when the review covers one decision. Keep its task citations within that decision. Proposals may cite intended tasks, but must stay marked Open until accepted. Label work that still needs a spec.

Use `##` for decision titles and `###` for sections within a decision. Under each decision title, and each `###` section with its own status, add `Concerns:` naming the owners of the tasks it cites, after any `Status:` line. Keep names out of headings so their links stay valid.

## Review index

| Review                                                                          | Status   |
| ------------------------------------------------------------------------------- | -------- |
| [Authentication](authentication-review.md)                                      | Approved |
| [Student profiles and sample bookings](student-profile-review.md)               | Open     |
| [Invitations and joining](invitations-joining-review.md)                        | Approved |
| [Activity search and courses](activity-search-review.md)                        | Approved |
| [Booking cancellation](booking-deletion-review.md)                              | Approved |
| [Attendance](attendance-review.md)                                              | Approved |
| [Activity fields, search times and release](activity-discovery-rules-review.md) | Approved |
| [My bookings search](booking-search-review.md)                                  | Approved |
| [Booking edits after others join](booking-edits-review.md)                      | Approved |
| [Chat messages](chat-messages-review.md)                                        | Approved |
| [Backend implementation details](backend-contracts-review.md)                   | Approved |
| [Overlapping bookings for the organiser](booking-overlap-review.md)             | Approved |
| [Student suggestions under Invite students](student-suggestions-review.md)      | Approved |

## Phase 02 decisions

Keep resolved decisions in this register. Concerns names the owners of the tasks the decision affects or its review cites. Leave it blank when those tasks are unassigned.

| ID                           | Decision                                                                       | Status   | Concerns                | Review                                                                                                            | Affected work                                                                                                                                                                                                                                                                                                                                     |
| ---------------------------- | ------------------------------------------------------------------------------ | -------- | ----------------------- | ----------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| <a id="p02-d01"></a> **D01** | Registration feedback when an email is already used                            | Approved | @Bhavan, @Tammzz        | [Authentication](authentication-review.md#d01)                                                                    | [S03T04](../../specs/phase-02/03-accounts-profiles.md#s03t04), [S03T08](../../specs/phase-02/03-accounts-profiles.md#s03t08)                                                                                                                                                                                                                      |
| <a id="p02-d02"></a> **D02** | Invitation states, seat reservation and before-start expiry                    | Approved | @Bhavan, @Tammzz, @Tara | [Invitations and joining](invitations-joining-review.md#d02)                                                      | [S02T05](../../specs/phase-02/02-data-foundation.md#s02t05), [S01T06](../../specs/phase-02/01-shared-design.md#s01t06), [S01T08](../../specs/phase-02/01-shared-design.md#s01t08), [S05T05](../../specs/phase-02/05-participation-attendance.md#s05t05), [S05T08](../../specs/phase-02/05-participation-attendance.md#s05t08)                     |
| <a id="p02-d03"></a> **D03** | Joining capacity, overlapping bookings, repeated requests and cutoff           | Approved | @Bhavan, @Tammzz        | [Invitations and joining](invitations-joining-review.md#d03)                                                      | [S01T07](../../specs/phase-02/01-shared-design.md#s01t07), [S03T10](../../specs/phase-02/03-accounts-profiles.md#s03t10), [S05T04](../../specs/phase-02/05-participation-attendance.md#s05t04), [S05T08](../../specs/phase-02/05-participation-attendance.md#s05t08)                                                                              |
| <a id="p02-d04"></a> **D04** | Course options for activity labels and filtering                               | Approved | @Bhavan, @Tammzz        | [Activity search](activity-search-review.md#d04)                                                                  | [S01T06](../../specs/phase-02/01-shared-design.md#s01t06), [S01T07](../../specs/phase-02/01-shared-design.md#s01t07), [S05T01](../../specs/phase-02/05-participation-attendance.md#s05t01), [S05T08](../../specs/phase-02/05-participation-attendance.md#s05t08)                                                                                  |
| <a id="p02-d05"></a> **D05** | Replacement titles for the sample “Group study” bookings                       | Approved | @Bhavan, @Tammzz        | [Student profiles and sample bookings](student-profile-review.md#d05)                                             | [S02T06](../../specs/phase-02/02-data-foundation.md#s02t06), [S01T06](../../specs/phase-02/01-shared-design.md#s01t06), [S01T08](../../specs/phase-02/01-shared-design.md#s01t08)                                                                                                                                                                 |
| <a id="p02-d06"></a> **D06** | Attendance, re-entry and automatic organiser handover                          | Approved | @Bhavan, @Tammzz, @Tara | [Attendance](attendance-review.md#d06)                                                                            | [Task links](attendance-review.md#d06)                                                                                                                                                                                                                                                                                                            |
| <a id="p02-d07"></a> **D07** | Initial-window ending rules, release processing and displayed check-out times  | Approved | @Bhavan, @Tammzz, @Tara | [Activity discovery rules](activity-discovery-rules-review.md#d07)                                                | [S05T07](../../specs/phase-02/05-participation-attendance.md#s05t07), [S05T09](../../specs/phase-02/05-participation-attendance.md#s05t09), [S05T04](../../specs/phase-02/05-participation-attendance.md#s05t04), [S05T05](../../specs/phase-02/05-participation-attendance.md#s05t05)                                                            |
| <a id="p02-d08"></a> **D08** | Organiser edits after other students join                                      | Approved | @Bhavan, @Tammzz        | [Booking edits](booking-edits-review.md#d08)                                                                      | [S04T04](../../specs/phase-02/04-booking-management.md#s04t04), [S04T07](../../specs/phase-02/04-booking-management.md#s04t07), [S01T08](../../specs/phase-02/01-shared-design.md#s01t08)                                                                                                                                                         |
| <a id="p02-d09"></a> **D09** | Cancel before start, deleting the booking and its child records for everyone   | Approved | @Bhavan, @Tammzz, @Tara | [Booking cancellation](booking-deletion-review.md#d09)                                                            | [Task links](booking-deletion-review.md#d09)                                                                                                                                                                                                                                                                                                      |
| <a id="p02-d10"></a> **D10** | Whether My bookings search should match descriptions                           | Approved | @Bhavan                 | [My bookings search](booking-search-review.md#d10)                                                                | [S04T06](../../specs/phase-02/04-booking-management.md#s04t06)                                                                                                                                                                                                                                                                                    |
| <a id="p02-d11"></a> **D11** | Error-page wording when a save may have succeeded                              | Approved | @Tammzz, @Tara          | No review. Recorded in [spec 04](../../specs/phase-02/04-booking-management.md#cancellation-and-failure-feedback) | [S04T07](../../specs/phase-02/04-booking-management.md#s04t07), [S04T08](../../specs/phase-02/04-booking-management.md#s04t08). Reuse the result in other feature feedback                                                                                                                                                                        |
| <a id="p02-d12"></a> **D12** | Student profile rules, deletion relationships and sample owners                | Approved | @Bhavan, @Tammzz, @Tara | [Student profiles](student-profile-review.md#d12)                                                                 | [Task links](student-profile-review.md#d12)                                                                                                                                                                                                                                                                                                       |
| <a id="p02-d13"></a> **D13** | Expiry for invitations sent at or after the booking starts                     | Approved | @Bhavan, @Tammzz, @Tara | [Invitations and joining](invitations-joining-review.md#d13)                                                      | [S02T05](../../specs/phase-02/02-data-foundation.md#s02t05), [S01T08](../../specs/phase-02/01-shared-design.md#s01t08), [S05T05](../../specs/phase-02/05-participation-attendance.md#s05t05), [S05T08](../../specs/phase-02/05-participation-attendance.md#s05t08)                                                                                |
| <a id="p02-d14"></a> **D14** | Whether messages can be blank, and their length limit                          | Approved | @Bhavan, @Tammzz        | [Chat messages](chat-messages-review.md#d14)                                                                      | [S06T01](../../specs/phase-02/06-booking-chat.md#s06t01), [S01T09](../../specs/phase-02/01-shared-design.md#s01t09)                                                                                                                                                                                                                               |
| <a id="p02-d15"></a> **D15** | Required activity fields and existing-booking defaults                         | Approved | @Bhavan, @Tammzz        | [Activity discovery rules](activity-discovery-rules-review.md#d15)                                                | [S05T01](../../specs/phase-02/05-participation-attendance.md#s05t01), [S01T06](../../specs/phase-02/01-shared-design.md#s01t06)                                                                                                                                                                                                                   |
| <a id="p02-d16"></a> **D16** | How an activity search matches a selected time window                          | Approved | @Bhavan, @Tammzz        | [Activity discovery rules](activity-discovery-rules-review.md#d16)                                                | [S01T07](../../specs/phase-02/01-shared-design.md#s01t07), [S05T01](../../specs/phase-02/05-participation-attendance.md#s05t01), [S05T08](../../specs/phase-02/05-participation-attendance.md#s05t08)                                                                                                                                             |
| <a id="p02-d17"></a> **D17** | Separate attendance records linked to one participation record                 | Approved | @Bhavan, @Tammzz, @Tara | [Attendance](attendance-review.md#d17)                                                                            | [S05T02](../../specs/phase-02/05-participation-attendance.md#s05t02), [S05T03](../../specs/phase-02/05-participation-attendance.md#s05t03), [S05T06](../../specs/phase-02/05-participation-attendance.md#s05t06), [S05T11](../../specs/phase-02/05-participation-attendance.md#s05t11), [S01T13](../../specs/phase-02/01-shared-design.md#s01t13) |
| <a id="p02-d18"></a> **D18** | Remaining backend fields, operations and transaction details                   | Approved | @Bhavan, @Tammzz, @Tara | [Backend implementation details](backend-contracts-review.md#d18)                                                 | [Task links](backend-contracts-review.md#d18). The rules are recorded in specs 03–06                                                                                                                                                                                                                                                              |
| <a id="p02-d19"></a> **D19** | Sample members, invitations and messages for the seeded bookings               | Approved | @Bhavan, @Tammzz        | [Student profiles and sample bookings](student-profile-review.md#d19)                                             | [S02T07](../../specs/phase-02/02-data-foundation.md#s02t07)                                                                                                                                                                                                                                                                                       |
| <a id="p02-d20"></a> **D20** | Refusing a new booking when the organiser is already in an overlapping booking | Approved | @Bhavan, @Tammzz        | [Booking overlap](booking-overlap-review.md#d20)                                                                  | [S04T09](../../specs/phase-02/04-booking-management.md#s04t09), [S04T07](../../specs/phase-02/04-booking-management.md#s04t07), a new spec 01 design state                                                                                                                                                                                        |
| <a id="p02-d21"></a> **D21** | Suggesting students by the start of their email under Invite students          | Approved | @Bhavan, @Tammzz        | [Student suggestions](student-suggestions-review.md#d21)                                                          | [S05T12](../../specs/phase-02/05-participation-attendance.md#s05t12), [S05T13](../../specs/phase-02/05-participation-attendance.md#s05t13)                                                                                                                                                                                                        |

See the [phase plan](../planning/phase-02.md#remaining-feature-decisions) for feature boundaries and the [spec overview](../../specs/phase-02/README.md) for task dependencies.
