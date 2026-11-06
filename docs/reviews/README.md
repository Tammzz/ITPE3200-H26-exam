# Reviews and decisions

Reviews hold proposals and team decisions. Specs hold implementation requirements and progress.

Follow the [document authority rules](../README.md#which-document-owns-each-fact).

## How they connect

1. Add the question and its next decision ID to the register below
2. Write a proposal in `<topic>-review.md` or extend a related review. Include the current behaviour, proposed change and unanswered questions
3. Link it from the spec's Open decisions, naming who needs to respond and what is blocked
4. On approval, link the task IDs below the decision title using `Spec tasks:`. Update the requirements and allocation in the same commit, then remove the question from Open decisions

A review may cover several decisions or specs. Keep its IDs and outcomes.

IDs restart per phase: `D01`, or `P02-D01` across phases. Append new IDs; never renumber or reuse them. Decision headings use `D04 · Course options`. Implementation tasks use separate IDs, such as `S05T01`.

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

Specs: 04: Message and participant models

Decision: P02-D02
```

Link official spec titles and decision IDs. Keep `Specs` and `Decision` for any number of links, separated by commas. Put reviewer names and phase context afterwards.

For each approved decision, put its task links directly below the title. Use `Spec tasks:` for one or more IDs, separated by commas.

```markdown
## D02 · Invitations

Spec tasks: [S04T02](../../specs/phase-02/04-message-and-participants-bhavan.md#s04t02), [S01T08](../../specs/phase-02/01-full-project-figma-tammzz.md#s01t08)
```

Use a decision title even when the review covers one decision. Link other outcomes beneath their own topic titles. Label work that still needs a spec.

Use `##` for decision titles and `###` for sections within a decision.

## Review index

| Review                                                  | Status   |
| ------------------------------------------------------- | -------- |
| [Authentication](authentication-review.md)               | Approved |
| [Student profiles](student-profile-review.md)            | Approved |
| [Invitations and joining](invitations-joining-review.md) | Approved |
| [Activity search and courses](activity-search-review.md) | Approved |
| [Sample booking titles](sample-booking-titles-review.md) | Approved |
| [Booking deletion and early ending](booking-deletion-review.md) | Open |

## Phase 02 decisions

Keep resolved decisions in this register.

| ID                                 | Decision                                                                      | Status         | Review                                                      | Affected work                                                                                                                                                                                                                                             |
| ---------------------------------- | ----------------------------------------------------------------------------- | -------------- | ----------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| <a id="p02-d01"></a> **D01** | Registration feedback when an email is already used                           | Approved       | [Authentication](authentication-review.md#d01)               | [S05T02](../../specs/phase-02/05-authentication-authorisation-tammzz.md#s05t02), [S05T05](../../specs/phase-02/05-authentication-authorisation-tammzz.md#s05t05)                                                                                            |
| <a id="p02-d02"></a> **D02** | Invitation states, seat reservation and before-start expiry                   | Approved       | [Invitations and joining](invitations-joining-review.md#d02) | [S04T02](../../specs/phase-02/04-message-and-participants-bhavan.md#s04t02), [S01T06](../../specs/phase-02/01-full-project-figma-tammzz.md#s01t06), [S01T08](../../specs/phase-02/01-full-project-figma-tammzz.md#s01t08), [S07T04](../../specs/phase-02/07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t04), [S07T05](../../specs/phase-02/07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t05) |
| <a id="p02-d03"></a> **D03** | Joining capacity, overlapping bookings, repeated requests and cutoff          | Approved       | [Invitations and joining](invitations-joining-review.md#d03) | [S01T07](../../specs/phase-02/01-full-project-figma-tammzz.md#s01t07), [S05T06](../../specs/phase-02/05-authentication-authorisation-tammzz.md#s05t06), [S07T03](../../specs/phase-02/07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t03), [S07T05](../../specs/phase-02/07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t05) |
| <a id="p02-d04"></a> **D04** | Course options for activity labels and filtering                              | Approved       | [Activity search](activity-search-review.md#d04)             | [S01T06](../../specs/phase-02/01-full-project-figma-tammzz.md#s01t06), [S01T07](../../specs/phase-02/01-full-project-figma-tammzz.md#s01t07), [S07T01](../../specs/phase-02/07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t01), [S07T05](../../specs/phase-02/07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t05) |
| <a id="p02-d05"></a> **D05** | Replacement titles for the sample “Group study” bookings                    | Approved       | [Sample booking titles](sample-booking-titles-review.md#d05) | [S04T03](../../specs/phase-02/04-message-and-participants-bhavan.md#s04t03), [S01T06](../../specs/phase-02/01-full-project-figma-tammzz.md#s01t06), [S01T08](../../specs/phase-02/01-full-project-figma-tammzz.md#s01t08)                                    |
| <a id="p02-d06"></a> **D06** | Early/late check-in, re-entry and the initial two-member check                | Needs proposal | Not written                                                 | Spec 01; attendance implementation needs a spec                                                                                                                                                                                                           |
| <a id="p02-d07"></a> **D07** | Initial-window ending rules, release processing and displayed check-out times | Needs proposal | Not written                                                 | Spec 01 and [spec 07 integration](../../specs/phase-02/07-activity-discovery-joining-invitations-bhavan-tammzz.md#open-decisions); attendance/ending implementation needs a spec                                                                                                                                                                                                    |
| <a id="p02-d08"></a> **D08** | Organiser edits after other students join                                     | Needs proposal | Not written                                                 | Spec 01; booking management implementation needs a spec                                                                                                                                                                                                   |
| <a id="p02-d09"></a> **D09** | Booking cancellation versus deletion                                          | Open           | [Booking deletion and early ending](booking-deletion-review.md#d09) | Spec 01; booking management implementation needs a spec                                                                                                                                                                                                   |
| <a id="p02-d10"></a> **D10** | Whether My bookings search should match descriptions                          | Needs proposal | Not written                                                 | My bookings, carried over from Phase 01 spec 02                                                                                                                                                                                                           |
| <a id="p02-d11"></a> **D11** | Error-page wording when a save may have succeeded                             | Needs proposal | Not written                                                 | Shared error feedback, carried over from Phase 01 spec 04                                                                                                                                                                                                 |
| <a id="p02-d12"></a> **D12** | Student profile rules, deletion relationships and sample owners               | Approved       | [Student profiles](student-profile-review.md#d12)            | [Task links](student-profile-review.md#d12)                                                                                                                                                                                                                |
| <a id="p02-d13"></a> **D13** | Expiry for invitations sent at or after the booking starts                    | Approved       | [Invitations and joining](invitations-joining-review.md#d13) | [S04T02](../../specs/phase-02/04-message-and-participants-bhavan.md#s04t02), [S01T08](../../specs/phase-02/01-full-project-figma-tammzz.md#s01t08), [S07T04](../../specs/phase-02/07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t04), [S07T05](../../specs/phase-02/07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t05) |
| <a id="p02-d14"></a> **D14** | Whether messages can be blank, and their length limit                                       | Needs proposal | Not written                                                 | [S04T02](../../specs/phase-02/04-message-and-participants-bhavan.md#s04t02), [S01T09](../../specs/phase-02/01-full-project-figma-tammzz.md#s01t09)                                                                                                          |
| <a id="p02-d15"></a> **D15** | Required activity fields and existing-booking defaults | Needs proposal | Not written | [S07T01](../../specs/phase-02/07-activity-discovery-joining-invitations-bhavan-tammzz.md#s07t01), [S01T06](../../specs/phase-02/01-full-project-figma-tammzz.md#s01t06) |

See the [phase plan](../planning/phase-02.md#remaining-feature-decisions) for feature boundaries and the [spec overview](../../specs/phase-02/README.md) for task dependencies.
