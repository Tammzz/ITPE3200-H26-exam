---
name: campus-room-booking
status: evolving
---

# Design

Shared design record for the website. Frontend design and tooling decisions belong to the frontend owner (@Tammzz) and are recorded here.

## Decisions
- A responsive task-based website. Prioritise easy room discovery, clear booking details and understandable forms.
- **Typeface: DM Sans**, in Figma and in the app.
- **Figma is the source of truth.** The Subapp 1 screens, the shared library and its variables (colour, space, radius, type) are reproduced pixel for pixel. Full-project screens are future context during Subapp 1.
- **Styling: Tailwind CSS v4** with the standalone CLI (no Node install). The Figma variables are copied into the Tailwind theme under the same names. Bootstrap is removed from the layout; jQuery and the validation scripts stay.
- **Responsive:** mobile-first, breakpoints at 768px (tablet) and 1024px (desktop). Design frames are 390, 768 and 1440px wide. Tablet uses the mobile layout with content capped at 600px.
- **Reuse:** repeated information, controls and icons are built once (Razor partials and shared classes) and reused across pages and states. Icons come from the library as one SVG sprite.

The full mapping from Figma to code (screens, routes, components, tokens, copy and validation) is in [spec 03](../specs/03-views-and-forms-tammzz.md).

The approved [step 6 design decisions](../specs/03-views-and-forms-tammzz.md#step-6-design-decisions) are applied to the library masters and linked screens. Room reserved has no back navigation on any viewport. Room unavailable has one room-change action; Try again goes through Review. Reuse existing spacing tokens for ticket geometry and radii; the only new variables are `size/selected-room-width` (320) and `size/success-badge` (56). The ticket's 6/4 dash pattern is an SVG geometry exception.

## Current implementation
The Tailwind setup is in place (spec 03, step 1). The theme holds only the Figma tokens, in rem; DM Sans is self-hosted in `wwwroot/fonts` (variable, weights 100–1000, SIL Open Font License, no third-party requests) at optical size 14. Supported browsers: current Chrome, Edge, Firefox and Safari (Tailwind v4 baseline). The layout, header, menu, back link, logo and icon sprite are built; the pages follow in later steps.

Source: [site.css](../Subapp-1/Styles/site.css) (the built file is `wwwroot/css/site.css`) and [shared layout](../Subapp-1/Views/Shared/_Layout.cshtml).

## Later decisions
Colour and type are grayscale placeholders for Subapp 1 v1. The branding pass changes the Figma variable values, and the Tailwind theme follows.

## States and verification
Check semantic structure, labels, keyboard focus, readable contrast and the required empty, invalid, error and success states. Forms keep submitted values on validation errors. Compare each page with its Figma frame at 390, 768 and 1440px and record the evidence in the task spec.

## Across phases
Carry these decisions forward unless deliberately revised. Update this document when the implemented system changes.
