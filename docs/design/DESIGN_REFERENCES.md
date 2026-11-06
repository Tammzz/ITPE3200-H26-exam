# Design references

All designs are in one Figma file (`ATUGcwwUfPj8JXYPEdyhM9`). The page links are in the [README](../../README.md#figma-pages).

Keep approval status on Explorations. Official page, section and journey labels use their names without Approved or Adopted prefixes.

Use `#12161D` for every new Figma page's canvas background. Prototype pages follow the basic-app layout: main journeys run left to right, with related variations and errors below. Section backgrounds are transparent so the canvas stays visible.

- **Shared · Design system & components** holds tokens, typography, icons, controls and generic model-card components. Read token values there rather than measuring screenshots. Model-card components do not constitute an approved ERD.
- **Screen masters** have separate basic-app and full-app pages for vetted designs. Approved reusable components live on the shared page. Draft sources stay on Explorations until review and explicit approval. Keep each source in one home and compose walkthroughs from linked instances.
- **Basic app** records the Phase 01 MVC delivery for TA feedback. Its Documentation page keeps the historical two-entity ERD and implementation rules. Mobile, tablet and desktop walkthroughs remain the milestone reference, with former canvas specimens retained beside them. [Spec 03](../../specs/phase-01/03-views-and-forms-tammzz.md#screen-map---figma-to-codebase) maps screens to nodes, routes and views. Page names use `Basic app · …`, without a phase-number prefix.
- **Full app · Documentation** contains the project guide, sitemap and flow notes, including open contracts. It serves Phase 02 MVC and Phase 03 React/API. **Full app · Screen masters** contains registration/sign-in, profile and guest-booking sources, headers and usage notes. Booking continuation reuses the basic-app form, review and confirmation.
- **Full app · Mobile, Tablet and Desktop** hold linked prototype screens at 390, 768 and 1440px. Each page has registration/sign-in, profile/password and guest-booking sections, with named starting points. Add remaining journeys as they are reviewed. Keep sources on the masters page rather than duplicating them here. Coverage is tracked in [spec 01](../../specs/phase-02/01-shared-design.md).
- **Explorations · Proposals & archive** holds proposals, draft sources and prototypes until vetted. Current work comes first under Now. Parked work needs a reason and revisit trigger. After adoption, move sources to the relevant master/shared component page and runnable prototypes to the device pages. Keep a compact adoption note linking to them. Archive preserves historical outcomes, alternatives and the complete legacy 408px mobile walkthrough. Archived layouts are references, not current designs.

Don't copy presentation furniture (the mock browser bar, notes, annotations) into the website.

Current exploration: [S01T07 · Join a room](https://www.figma.com/design/ATUGcwwUfPj8JXYPEdyhM9?node-id=1445-20187). The proposed sources and 390/768/1440px journeys stay on Explorations. Use the [spec's screen map](../../specs/phase-02/01-shared-design.md#join-a-room-exploration) rather than the archived full-app walkthrough.
