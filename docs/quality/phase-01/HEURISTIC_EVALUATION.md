# Heuristic evaluation

An evaluation of Phase 01 — Subapp 1 · basic app against Jakob Nielsen's 10 usability heuristics. This was the early MVC progress delivery for TA feedback.

Use these findings when designing Phase 02's full MVC app and the shared design for Phase 03's React/API app. They are observations about the basic screens. Each proposed change still needs a decision in the relevant full-app spec.

## Method

Each page was walked through and every usability problem was noted and tagged with the heuristics it breaks. One problem can break several heuristics.

The findings come from reading the views and controllers, so each one should be confirmed in the running app.

The summary table at the end ranks the problems from most to least important. If a new issue emerges, add it wherever it best fits in the priority list.

## 1. Visibility of system status

The system should always show what is going on.

**Done well**

- The header marks the current section.
- A toast confirms "Changes saved" and "Booking deleted".
- "Nothing is reserved yet." tells the student that the booking is not saved until they confirm.
- Result counts and `Filters (2)` show what the list is filtered by.
- On desktop the selection bar shows the chosen room, date and time.

**Needs work**

- The booking flow has three steps (Add booking details, Check your booking, Room reserved) but no step indicator, so the student cannot see how far they are.
- On the desktop timeline the student's own bookings show as "Booked", the same as everyone else's.

## 2. Match between system and the real world

The system should use the user's words, not the system's.

**Done well**

- Page names are everyday phrases: "Book a room", "My bookings".
- Times are shown in campus time and the week runs Monday to Sunday.
- Booking details shows a floor plan as directions to the room.

**Needs work**

- "Booking draft unavailable" uses a system word. The student never created a "draft", they were filling in a form.
- The legend separates "Booked" from "Unavailable". To the student both mean the room cannot be booked, and the difference is not explained.

## 3. User control and freedom

Users need a clear way out of something they did by mistake.

**Done well**

- Every page below the dashboard has a back link.
- Cancel, Discard changes and Keep booking leave without saving.
- Escape and the browser's Back button close the delete dialog.
- Text typed on the booking form survives Change room and coming back.
- Clear search and Clear filters reset the list in one step.

**Needs work**

- A deleted booking cannot be restored. The dialog asks first, but there is no undo afterwards.
- A booking form left open for more than two hours loses what was typed when the student returns from Change room.

## 4. Consistency and standards

The same word or action should mean the same thing everywhere.

**Done well**

- One field template, one date and time validator, one booking card and one message panel serve every page.
- Add booking details and Edit booking share the same fields and layout.
- Text buttons look like links and primary buttons look the same on every page.

**Needs work**

- "Available", "free" and "Vacant" are used for the same thing on Book a room.
- The "Review booking" button opens a page called "Check your booking".
- Creating a booking has a review step; editing one saves straight away.

## 5. Error prevention

Preventing an error is better than a good error message.

**Done well**

- Date and time are dropdowns, so nothing can be mistyped.
- A room that is taken has no Select link.
- The review step shows the whole booking before it is saved.
- The delete dialog names the booking and says what deleting does.
- The room page checks that the room is free before the form opens.

**Needs work**

- The End dropdown still offers times before the chosen Start. The mistake is caught after submitting instead of being prevented.
- Edit booking saves without a review step, so a wrong time is only seen afterwards.

## 6. Recognition rather than recall

Users should not have to remember information from one page to the next.

**Done well**

- The selected room stays visible on the booking form.
- Check your booking repeats every value before confirming.
- The delete dialog repeats the booking's title, room, date and time.
- The search, tab and filters stay in the address, so a reload or a shared link shows the same list.

**Needs work**

- The opening hours (08:00–22:00) only appear in an error message.
- When an edit clashes with another booking, the form does not show which times are free.
- The student's own bookings are not marked on the timeline, so they have to remember them.

## 7. Flexibility and efficiency of use

Shortcuts should speed things up for frequent users.

**Done well**

- The Today button and the day stepper change the day in one click.
- The start time defaults to the next bookable time.
- My bookings has a search and a This week filter.
- The dashboard shows the next booking.
- Enter submits the forms.

**Needs work**

- Booking on mobile takes five screens: Book a room, the room page, Add booking details, Check your booking and Room reserved.
- A past booking cannot be booked again; the student starts from an empty form.

## 8. Aesthetic and minimalist design

Every extra piece of information competes with the information that matters.

**Done well**

- Mobile and tablet list only the rooms that are free.
- A booking without a description has no empty description row.
- Empty states have one title, one sentence and at most one button.

**Needs work**

- Check your booking says twice that nothing is reserved until the student confirms.
- Edit booking has two notes above its buttons that could be one.

## 9. Help users recognise, diagnose and recover from errors

Error messages should say in plain words what went wrong and how to fix it.

**Done well**

- Messages name the fix: "Choose an end time after 10:00.", "Choose today or a future date."
- Errors show in a banner and under the field, and the submitted values are kept.
- A clash changes the button to "Choose another room".
- The 404 and 500 pages offer a way back.

**Needs work**

- "Check the highlighted fields." does not name any problem.
- "Booking draft unavailable or has expired" does not say which, and the typed text is gone.
- The edit conflict says "choose another time" without showing which times are free.

## 10. Help and documentation

The system should be usable without help, but help should be there when it is needed.

**Done well**

- Each page has a one-line lead under its heading that says what to do.
- Empty states say what to try next.

**Needs work**

- There is no help page and no in-page hints.
- The legend's "Booked" and "Unavailable", and the opening hours, are not explained anywhere.

## Summary: what needs fixing

| #   | Problem                                                                                 | Where                                                                               | Heuristics |
| --- | --------------------------------------------------------------------------------------- | ----------------------------------------------------------------------------------- | ---------- |
| 1   | "Booking draft unavailable": a system word, no stated cause, and the typed text is lost | [DraftUnavailable.cshtml](../../../Subapp-1/Views/Bookings/DraftUnavailable.cshtml) | 2, 3, 9    |
| 2   | "Available", "free" and "Vacant" mean the same thing                                    | [Rooms/Index.cshtml](../../../Subapp-1/Views/Rooms/Index.cshtml)                    | 2, 4       |
| 3   | Create has a review step; Edit saves straight away                                      | [Edit.cshtml](../../../Subapp-1/Views/Bookings/Edit.cshtml)                         | 4, 5       |
| 4   | End can be set earlier than Start                                                       | [BookingTimeValidator.cs](../../../Subapp-1/Helpers/BookingTimeValidator.cs)        | 5          |
| 5   | Delete has no undo                                                                      | [BookingsController.cs](../../../Subapp-1/Controllers/BookingsController.cs)        | 3          |
| 6   | The edit conflict does not show which times are free                                    | [BookingTimeValidator.cs](../../../Subapp-1/Helpers/BookingTimeValidator.cs)        | 6, 9       |
| 7   | Own bookings show as "Booked" like everyone else's                                      | Desktop timeline                                                                    | 1, 6       |
| 8   | Booking on mobile takes five screens, and there is no "book again"                      | Create flow                                                                         | 7          |
| 9   | No step indicator in the booking flow                                                   | Create flow                                                                         | 1          |
| 10  | "Review booking" opens "Check your booking"                                             | [Create.cshtml](../../../Subapp-1/Views/Bookings/Create.cshtml)                     | 4          |
| 11  | "Booked" and "Unavailable" are not explained                                            | [_TimelineLegend.cshtml](../../../Subapp-1/Views/Shared/_TimelineLegend.cshtml)     | 2, 10      |
| 12  | Opening hours only appear in an error message                                           | Book a room, booking forms                                                          | 6, 10      |
| 13  | Check your booking repeats the same note twice                                          | [Review.cshtml](../../../Subapp-1/Views/Bookings/Review.cshtml)                     | 8          |
| 14  | "Check the highlighted fields." names no problem                                        | [BookingTimeValidator.cs](../../../Subapp-1/Helpers/BookingTimeValidator.cs)        | 9          |

Some of these are deliberate choices. The delete dialog is a page of its own so that it works without JavaScript, and Edit booking skips the review step to stay short. They are listed anyway, so that the choice is visible and can be argued for.
