# DMU Mits

DMU Mits is a Dalamud plugin for mitigation planning during DMU.

The plugin shows a compact list of upcoming DMU mechanics with mitigation callouts from a baked timeline.

Features:

- Phase-local timers with a once-per-second sync loop while inside DMU.
- Cast/status/object-table sync points to keep the active phase timer aligned.
- A compact upcoming-mechanic bar list sorted soonest first, including timeline-only mechanics with no assigned mitigation.
- A top mitigation callout based on the local player's assigned slot.
- Party slot assignment settings for MT, OT, healer jobs, and D1-D4, with auto-sort plus manual reassignment.
- Additional timeline-only mechanics are derived from the ACT/cactbot Dancing Mad timeline, with mitigation rows linked onto their matching mechanic timings.

## Local tank personal plans

The Ikuya Mitty plan uses the current public [Omnitank workbook](https://docs.google.com/spreadsheets/d/10C3ytfH3irHqkb45rchIq5oqdAs-v_OKTj57M-Twi3k). Ikuya+ uses the six tank-pair tabs in the [Improved Ikuya workbook](https://docs.google.com/spreadsheets/d/1Anntq-sI31lNMX7qxYuOj8LHiJ4Kbnx1JvlGsbaqyKQ). Personal calls are shown alongside MT/OT mitigation calls; LPDU is unchanged. The ACT timeline and phase transition logic are shared by all plans.

In a party, enter `/dmit mt chaos`, `/dmit mt exdeath`, `/dmit ot chaos`, or `/dmit ot exdeath` to set your local tank slot and P3 boss role. Tanks can also choose MT/OT and Chaos/Exdeath in settings and save the assignment there. `/dmit clear` clears only the P3 boss role. Bare `/dmit` and `/dmumits` open settings. The role is tied to the current tank pair and stops applying when that pair changes.

When Ikuya+ is active, Settings has an Exdeath centre/wall P3 plan option. It is saved independently of the selected mitigation sheet. The supplied wall subtable is consistent only for PLD/DRK; other pairs retain raid mitigation calls and show a warning instead of using PLD/DRK personal abilities. The centre subtable also assumes the boss assignments printed in each tank-pair tab; a reversed assignment shows a warning and no P3 personal calls. Generic invulnerability placeholders are hidden once a tank pair and role are configured, so they cannot point the wrong tank at an invulnerability.

When a tank enters DMU with Ikuya+ selected, or switches to Ikuya+ inside DMU, chat shows a one-time reminder to confirm the P3 strategy and set the tank assignment through `/dmit` or settings.

Personal tank notes from the selected source are available on the Mit Sheet tab in settings. The general Ikuya+ phase-sheet footnote bodies are not included in the public export.
