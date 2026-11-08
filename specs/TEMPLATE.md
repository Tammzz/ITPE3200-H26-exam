# Spec NN: Spec name

Owner: @handle — [SNNT01](#snnt01), [SNNT02](#snnt02)

Status: Planned

Branches: Not created

Integration: Not merged to `main`

## Scope

State the outcome, phase and task boundary. Link to the phase allocation. For shared work, name each owner's part.

## Requirements and contracts

Describe behaviour, inputs/results and failure cases. Link to shared rules. Put cross-spec sequencing in the phase overview.

For backend changes, name affected files/classes, fields and types, operation inputs/results, queries and transaction boundaries. Explain migrations/backfills, repeated or simultaneous requests and server jobs where relevant. Identify each owner's part. Link missing choices to a review; do not present proposed fields as existing code.

## Work

- [ ] <a id="snnt01"></a> 🟢 **SNNT01** — First deliverable
- [ ] <a id="snnt02"></a> 🟠 **SNNT02** — Next deliverable

Add linked prerequisites in brackets where needed, for example `(depends on S03T02)`. Keep later integration dependencies in the phase overview.

Replace NN with the spec number. Number tasks consecutively from T01 in execution order and link them from the phase allocation. Use broad deliverables; keep revisions and implementation details within them. Set each readiness dot using the rules in [Specs](README.md#task-numbering).

Tick Work when the deliverable exists. Verify it under Checks.

## Checks

List observable acceptance checks. Record what ran, its result and any limitations. Distinguish code inspection from runtime testing.

- [ ] Verify the required behaviour and failure cases
- [ ] Independent owner review, testing and debugging

## Open decisions

Optional. Use decision IDs from the [review guide](../docs/reviews/README.md). Link each question to its proposal, or mark it Needs proposal. Remove resolved questions from this section and put the outcome in Requirements and contracts.

| Decision and review                        | Team response needed | Blocks        |
| ------------------------------------------ | -------------------- | ------------- |
| DNN · Question (link to review when ready) | @handle              | Affected work |

## References

Optional. Link supporting designs, course examples or related specs that are not already linked above.
