# Documentation guide

Where each document is, what it holds and which part of the project it belongs to.

How we work with them:
- **Plan first:** each phase starts with a plan that sets the scope, the owners and the quality gate.
- **One spec per task:** the owner writes down what was built and ticks each check as it is run.
- **Close the phase:** the team reviews the result against the gate. What we leave for later goes on the full project checklist, so it is not forgotten.

| Document | What it holds | Belongs to |
| --- | --- | --- |
| [README](../README.md) | How to run the app, the Figma links and the current status. | The whole project |
| [PRODUCT.md](PRODUCT.md) | What the product is for and what the current phase covers. | The whole project |
| [DESIGN.md](DESIGN.md), [DESIGN_REFERENCES.md](DESIGN_REFERENCES.md) | Design decisions and the Figma pages behind them. | The whole project |
| [HEURISTIC_EVALUATION.md](HEURISTIC_EVALUATION.md) | The app checked against Nielsen's ten usability heuristics, with a list of what needs fixing. | The whole project |
| [ACCESSIBILITY.md](ACCESSIBILITY.md), `lighthouse tests/` | What was done for accessibility, how it was checked and the Lighthouse reports. | The whole project |
| [phases/phase-01.md](phases/phase-01.md) | The plan, the delivery requirements, who owns what and the quality gate. | **Phase 01: Subapp 1 V1 · basic MVC** |
| [Specs 01 to 04](../specs/README.md), in `specs/phase-01/` | One per task: what was built and the checks that were run. | **Phase 01: Subapp 1 V1 · basic MVC** |
| [FULL_PROJECT_CHECKLIST.md](FULL_PROJECT_CHECKLIST.md) | Everything Subapp 1 V1 left for later. | The bridge between phases |

## How the phases are kept apart

- **Phase 01 is closed with the hand-in.** Its plan and specs are the record of that delivery and are not edited for later work.
- **The next phase gets its own documents:** a new phase plan and its own specs folder, created when its course brief and team allocation are confirmed.
- **Whole-project documents grow with the project.** They are updated in every phase.
- **The checklist connects the phases.** An item that is picked up moves into the new phase's spec and is ticked in the checklist.
- **Personal notes** (`my-*.md`) stay on each member's machine and are not in Git.
