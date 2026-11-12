# Design references

All designs are in one Figma file (`ATUGcwwUfPj8JXYPEdyhM9`). The page links are in [Design](DESIGN.md#figma-pages).

Keep approval status on Explorations. Official page, section and journey labels use their names without Approved or Adopted prefixes.

Use `#12161D` for every new Figma page's canvas background. Prototype pages follow the basic-app layout: main journeys run left to right, with related variations and errors below. Section backgrounds are transparent so the canvas stays visible.

- **Shared · Design system & components** holds tokens, typography, icons, controls and generic model-card components. Read token values there rather than measuring screenshots. Model-card components do not constitute an approved ERD.
- **Screen masters** have separate basic-app and full-app pages for vetted designs. Approved reusable components live on the shared page. Draft sources stay on Explorations until review and explicit approval. Keep each source in one home and compose walkthroughs from linked instances.
- **Basic app** records the Phase 01 MVC delivery for TA feedback. Its Documentation page keeps the historical two-entity ERD and implementation rules. Mobile, tablet and desktop walkthroughs remain the milestone reference, with former canvas specimens retained beside them. [Spec 03](../../specs/phase-01/03-views-and-forms-tammzz.md#screen-map---figma-to-codebase) maps screens to nodes, routes and views. Page names use `Basic app · …`, without a phase-number prefix.
- **Full app · Documentation** contains the project guide, the prototype flow list, the sitemap and the full-app ERD. It serves Phase 02 MVC and Phase 03 React/API. **Full app · Screen masters** contains registration/sign-in, profile, guest-booking, Join a room and section 05 sources, headers and components, laid out as one row per journey with the three widths side by side. Booking continuation reuses the basic-app form, review and confirmation.
- **Full app · Mobile, Tablet and Desktop** hold linked prototype screens at 390, 768 and 1440px. Each page has sections 01–05 for the adopted journeys and section 06 for the Full app journey, with named starting points. Keep sources on the masters page rather than duplicating them here. Coverage is tracked in [spec 01](../../specs/phase-02/01-shared-design.md).
- **Explorations · Proposals** holds proposals, draft sources and prototypes until vetted. Current work comes first under Now. Parked work needs a reason and revisit trigger. After adoption, move sources to the relevant master/shared component page and runnable prototypes to the device pages. Keep a compact adoption note linking to them. The archive was removed. The outcomes of past explorations are recorded in the specs.

Don't copy presentation furniture (the mock browser bar, notes, annotations) into the website.

No exploration is in progress. Section 05 was the last journey adopted. Its adoption note on Explorations links to the device pages, and the [spec's section 05 record](../../specs/phase-02/01-shared-design.md#section-05-adoption) lists its sources.
