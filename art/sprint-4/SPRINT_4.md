# Sprint 4 · Load the ship and chart the voyage

**For Programmer B and Claude Code** · A Phoenician Journey · Unity 6000.6.8f1 · Harbor2D · 17 December 2026

## Start here

> Read the repository's AGENTS.md and HANDOFF.md first. Check git status and confirm that your branch contains Sprint 3 commit fa15ae6 or equivalent carpentry changes. Review this plan and open ART.html. Compare the proposed decisions below with the project owner's latest instructions. Report discrepancies and obtain approval for open choices before implementation. Work only on Sprint 4. Preserve unrelated changes. Run the tests and report results, outstanding issues and the exact files changed. Update the handoff with the actual work. Get explicit permission before committing or pushing.

The portable folder contains design materials only. It assumes access to the game repository. The base is [the completed carpentry branch](https://github.com/alyaafifi/a-phoenician-journey/tree/codex/sprint-3-carpentry). If main lacks the repair, coordinate the base with Programmer A. Do not reset a developer's checkout. Check Git LFS materialization and open the unity/ folder. Use the current branch rules and avoid unrelated scene, package or project-setting changes.

**Goal** — A student who decoded the order can use it to load two workshop products, secure the rest of the crew's cargo, work out who ordered each product and plan a voyage. The player sees each delivery happen before the ship heads home.

## What comes from the designer

- [Cargo Canva brief](https://canva.link/4fm13rv5mnm13w2), especially the introduction, map rules, proposed route, merchant cards and product list. Load one item at a time, tie cargo down, match one product type per destination, then score the itinerary. The designer leaves error handling open. [The other Canva deck](https://canva.link/a2sh1plhqk7jojt) and MINIGAME_3 are carpentry references.
- SCREENS SEQUENCE F.pdf pages 48–62 supply the ship, worker, goods, map and return direction. Page 63 starts the storm. Leave the storm, classroom and credits to Sprint 5.
- LetterScreen.cs lines of dialogue 3–6 set the quantities, stowage and first two destinations. Preserve all eight lines, Phoenician spellings, glossary highlights, walkthrough and existing audio. The foreman gives two jobs to the student. The crew supplies three additional consignments.
- Read GAME_VISION.md, TECHNICAL_DECISIONS.md, LETTER_TRANSLATION.md, SOURCES.md and CARGO_RESEARCH.md. The Sprint 2 wine-to-Egypt sample conflicts with this story. Keep it confined to its original demo.

## Decisions for approval

The design baseline uses all five deliveries. Two alone would omit the merchant deduction puzzle. Proposed defaults are a ship preview at any time, loading after both workshops, reversible mistakes, a separate 2D screen and three stars. Confirm these and the proposed slots and route scoring with the owner. If partial loading is preferred, unlock the three crew lots immediately and each workshop product on its own completion. Preserve loaded pieces across visits and keep dispatch gated on both workshops. All quantities beyond the decoded order are game units.

## Cargo contract and draft merchant dialogue

| Product | Physical pieces | Where the player puts it | Destination | Merchant clue |
|---|---|---|---|---|
| Purple cloth | Two separately draggable rolls, one order | Dry stern locker, two spaces | Kition, Cyprus | “My customers want the rich purple your dyers make.” |
| Cedar boards | One tied bundle | Low amidships, lash it across the hold | Egypt, Nile Delta | “Our shipbuilders need long, strong boards.” |
| Wine | One secured pair of jars | Padded forward jar rack | Carthage, North Africa | “We have cups for the feast. Bring what the vintners pressed from grapes.” |
| Olive oil | One crate of jars | Separate braced jar rack | Caere, Etruria | “The lamps are running low. Send us the pressings of the olive harvest.” |
| Glass beads | One small box | Protected compartment away from heavy jars | Gadir, Iberia | “Our jewellers want tiny coloured pieces they can thread onto necklaces.” |

There are **six pieces, five product types, five deliveries, and one origin**. Byblos never accepts a delivery. Use Gadir consistently, correcting the Canva typo. Label the map schematic. Treat the requests, slots, route and quantities as fictional teaching choices. Caere is the market destination, with a coastal approach in the animation. Use the designer's locations as labels, never as coordinates for geographical distances. Keep historical interpretation separate from merchant dialogue. Validate new historical text against primary or museum sources and add claim, URL, date, evidence and limits to SOURCES.md before publishing. In particular, evidence of trade in a region does not document this single voyage.

## Playthrough and screen transitions

1. **Approach.** Retain the current center hotspot, white silhouette, zoom, small label and focus behavior. No rectangular hover panels over the artwork. If a job is missing, show the relevant action, “Visit the dyer” or “Finish the repair”, plus Read letter, Explore map and Back. A cut plank alone is insufficient. Route the actions through existing workshop handlers.
2. **Briefing.** Use poses 48 → 49 → 50 on player input. “You fixed the hull, and the dyer sent both rolls. See those other goods? The crew promised them to three more merchants.” Then “Load one parcel at a time. Tie everything down before we raise sail.” Offer Start loading and Read letter. Allow skipping on repeat visits. Keep harbor ambience and stop earlier speech. No new paid audio dependency.
3. **Stow.** Use the empty deck on 58. Prompt “Drag one roll or crate from the quay onto the ship. Select it to see where it belongs.” A press shows its name and a short clue. Hover or focus a zone to reveal its name. Keep the letter and a loaded count visible through compact controls. Snap correct items into position and increment once. An invalid drop returns only that piece. Example hint, “Spray reaches the bow. Where does the letter say to keep the cloth dry?” Provide tap item → tap target and keyboard equivalents. Allow undo before dispatch.
4. **Secure.** After the sixth placement, show “Pull the rope from the first ring across the cargo to the matching ring.” Use one pair per cargo group. Both rolls share one lashing. Start with a demonstrated arc. Draw a live cord to the pointer, snap to the opposite eye and leave the visible tie. A wrong endpoint retracts only the live cord. Count five secured groups. A packaging cord on a sprite does not secure it to the hull. Moving a parcel invalidates its group tie. Provide a select-start/select-end alternative.
5. **Match.** Return briefly to pose 50. “The foreman wrote down two buyers. Ask the other merchants what they need. One kind of cargo for each stop.” Use map 52 with selectable dots. Open a small merchant card on the opposite side of the map. Show place, request and assigned good. Drag a product icon to a dot or select the port and then a product. Use one icon for both rolls with a ×2 badge. Reassignment must be explicit and reversible. Duplicate assignments explain the conflict. Opening the decoded letter preserves selection and progress. Let the player check the manifest, correct only mismatches and keep valid matches. Hints refer to the letter or merchant clue. Avoid leaking the solution before an attempt.
6. **Plan.** Clear assignment controls while retaining the verified manifest. Pin Byblos as step zero. “Choose the order of the five stops. See how much sailing your route takes.” Each new port adds a number and a dashed line. Offer Undo last, Clear route, Review orders, and Set sail. Show the current cost and allow revision before confirmation. No duplicate stops and no departure until all five appear exactly once.
7. **Deliver and return.** Freeze the validated itinerary at confirmation. Animate vessel.png on map 52 between selected stops. Mark each delivery in sequence. Give a short receipt such as “Kition received both rolls.” Support reduced motion and Skip voyage through the same delivery logic. After delivery five, show results and “Head home”. Start the return toward Byblos before yielding control to Sprint 5. With no ending installed, show a return summary and Back to harbor. Never replay the translation or mark deliveries twice.

## Proposed scoring and fairness

Award one gold star for a fully stowed and secured ship, one for matching all five on the first complete manifest check and one for an efficient submitted voyage. Count deliberate full checks only. Reading hints, dragging outside a zone, map exploration, cancellations and changing an unsubmitted answer cost nothing. Require correct matches before sailing. Wrong guesses can lose a bonus but never strand the player. Result text explains each star. Reuse the illustrated star painter used by CarpentryScreen and DyeScreen.

Use the designer's preferred order **Byblos → Kition → Egypt → Carthage → Caere → Gadir** as the baseline. One simple proposed efficiency rule assigns each point its index 0–5. Sum absolute index differences on the five outbound legs. The target is 5. A detour through Carthage before Kition, then Egypt, Caere and Gadir costs 9. Explain this as backtracking along the game's trade corridor. Exclude the return. Show “Extra sailing” as cost minus 5. Avoid claiming nautical miles or the fastest historical route. For a more geographic alternative, get approval for a weighted sea-lane graph and recompute the minimum over all 120 permutations. Never measure the illustrated map in pixels to grade a player.

## Engineering plan in dependency order

Paths below are relative to unity/Assets. Proposed types are new unless described as existing.

### 1 · Model and tests first

- Add Scripts/Trade/VoyageOrder.cs and VoyageSession.cs. Keep rules independent of VisualElement and frame timing. Use stable IDs for cargo, slot, port and piece. Represent ClothA and ClothB separately. Use an immutable order table containing product, required quantity, valid slots, destination, clue and optional source line numbers. Expose read-only snapshots. Do not parse English or Phoenician strings.
- Reuse Shipment.Check only for the final quantity, stowage and destination validation if sharing the existing enums. Append new ProductId, DestinationId and HoldPositionId values without changing old numeric IDs. Supply a complete plan and availability dictionary keyed by all five products for the new order. Keep Shipment.SampleOrder, EmptyPlan(), TradeState.Available, HoldOrder and DestinationOrder unchanged for 3D. Audit enum iteration before extension. If introducing independent IDs instead, isolate the five-product validator and cover it directly. Avoid passing new IDs to incomplete TradeCatalog dictionaries or the legacy DockworkerMessage.
- Keep one session per HarborStory lifetime. Read trade.DyeTaskComplete and carpentry.Repaired on entry. A successful dye batch authorizes exactly two rolls even though the old demo offers four. Repair releases one separate export bundle. Never load the plank just installed. Crew cargo is fixed and repeat workshop completions never duplicate stock.
- Suggested actions are TryPlace(piece,slot), UndoPlacement, TrySecure(group,start,end), TryAssign(product,port), CheckManifest, AppendStop, UndoStop, TryDispatch and CompleteLeg. Return typed failure reasons for UI hints. Reject wrong phase, unknown IDs, reused pieces, occupied slots, repeated stops and mutation after dispatch. A failed action leaves state intact except an explicit failed manifest check. Validate again inside TryDispatch, even when UI buttons look disabled.
- Keep assignments independent from stop order. On change, invalidate the relevant verification flag. Store phase, placements, secured groups, assignments, first-check result, itinerary, delivered set, score and completion guard. Snapshot the submitted route. Keep progress in memory across closing and reopening the overlay. On a new story start create a new session. Store no static player data.

### 2 · Harbor integration

- In Scripts/UI/HarborStory.cs isolate the new 2D path. Replace the 2D CargoScreen field and initialization with VoyageScreen(frame, session). Update ShowShip, ShowLetter, ShowRoutes, OpenCargo and the ShowHarbor banner. Preserve controls.SetEnabled behavior, restore focus to the ship on close, and retain workshop callbacks. Avoid reusing TradeState.Shared from HarborGame.cs. The legacy CargoScreen and Harbor.unity remain playable.
- Extract the eight existing letter pairs into one shared read-only source or expose a read-only English projection in LetterScreen. Reuse it in a dismissible, scrollable order overlay. Mark lines 3–4 and 5–6 as relevant. Read letter must return to the exact prior view. Calling SetFrame here clears controls and can discard UI state. Keep crew requests separate from the foreman's text.
- Use Scripts/UI/VoyageScreen.cs for lifecycle and view switching, with loading and map partials if useful. Scope selectors under .voyage in UI/Harbor.uss. Use UI Toolkit like CarpentryScreen. Reuse DyeScreen.DrawStar and the existing palette, cursor, focus behavior and fitted 16:9 stage. No new scene or external packages needed.
- Proposed transitions run Preview → Briefing → Stow → Secure → Match → Route → Sailing → Results → Returning. Letter and merchant dialogs are temporary overlays. Escape dismisses the top overlay first, then cancels active input, then exits a reversible phase. During sailing allow skip or resume from the last completed leg. Release pointer capture, stop scheduled animation and remove handlers on close, detach or cancel. Ignore stale callbacks after re-entry.
- Call trade.MarkShipmentSent() once on confirmed departure. Track deliveries independently. Expose an immutable VoyageResult containing ordered stops, receipts, stars and return origin. Raise ReturnStarted(result) exactly once when the player heads home after the last receipt. The ending owner connects that event later. Do not start the storm on dispatch.

### 3 · Artwork and coordinates

Open [the visual index](ART.html). Copy only active assets into Resources/Harbor2D/Voyage during implementation. Import as sRGB textures with alpha, clamp, bilinear sampling, no mipmaps, maximum size 2048 and no read/write unless needed. Use extensionless Resources.Load paths. Preserve Unity-generated .meta files and LFS tracking. All Designer files are numbered by original PDF page, 1366 × 768. Cargo files are cropped transparent PNGs.

| Files | Purpose |
|---|---|
| Designer/48–50 | Crew introduction and map handoff |
| Designer/58 | Empty deck plus clear quay, usable throughout interactive loading |
| Designer/59 and 51 | Placement reference and alternate overhead composition. Baked goods and different camera angles make them unsuitable for live state swaps. |
| Designer/52 | Unmarked route map with place names. Render all lines with UI Toolkit. |
| Designer/60 and 62 | Outbound and inbound reference paths. Their printed arrows assume one order. |
| Designer/53–57 and 61 | Original merchandise icons and ship. Trimmed copies in Cargo begin with icon- or use vessel.png. |
| Cargo/cloth, cedar, wine, oil, beads | Five generated PNGs for movable units. Duplicate cloth only. Use jar-based wine art in gameplay. The original barrel icon is retained as a reference. These are illustrations pending art review. |

Use normalized percentages of the fitted image rectangle, measured from top left. Convert panel pointer position via WorldToLocal on that rectangle, excluding letterbox margins. Capture one pointer on the stable work surface. Set drag ghosts to PickingMode.Ignore. Recompute positions on GeometryChangedEvent. Dragging outside and releasing must never place an item. Keep keyboard and tap commands on the same model actions.

**Starting layout on page 58** — quay centers for cloth A/B (15,75) and (15,87), oil (33,84), boards (51,76), beads (68,85), wine (82,76). Target centers for cloth (86,17) and (86,27), oil (36,43), boards (66,39) over the hatch, beads (76,29), wine (46,40). The bow points left. Fit pieces to roughly 7–10% stage width, with a wider board bundle. Keep hit areas disjoint, enlarge small targets using the nearest eligible center and test on both monitor sizes. Place prompts in a collapsible strip clear of the active piece. Indicate below-deck stowage with a brief hatch highlight and smaller cargo marker. Use the existing Carpentry/cord texture or draw a curved hemp line with Painter2D and two circular anchors.

**Map centers on page 52** — Byblos (91.2,38.5), Kition (78.3,50.7), Egypt (78.3,69.4), Carthage (40.2,55.2), Caere (49.2,44.5), Gadir (8.7,51.0). Validate against the supplied dots. Keep labels readable when the ship arrives. Use authored water waypoints per leg with reversible paths. For a compact implementation connect successive ports of the preferred corridor with sea polylines, then concatenate intervening segments for detours. Passing a port never delivers cargo until it is the selected stop. Hand-check crossings against page 52. Reverse the corridor from the actual final port for the return. Drive the icon by cumulative path length and unscaled time, with one delivery callback at each selected endpoint.

### 4 · Acceptance checks

| Test | Required result |
|---|---|
| Edit Mode rules | Six unique placements, five ties, five unique assignments. Verify both cloth orders of placement. Invalid drops, missing prerequisites, duplicate endpoints and repeated dispatch leave counts intact. |
| Route enumeration | Exercise all 120 permutations. Baseline cost 5, detour example 9. Reject partial, repeated and origin-containing itineraries. No score for return distance. |
| Perfect play | Complete both workshops in either order. Stow six units, secure five groups, assign all products correctly, select preferred order. Three gold stars and five receipts, return callback once. |
| Recovery | Drop cloth on hatch, cancel a rope, inspect letter, close and reopen. Fix a wrong wine/oil assignment after Check and submit a detour. Completion remains possible with one star under the proposed rules. |
| Lifecycle | Escape, capture loss, double-click, skip mid-leg, reopen, repeated workshop completion and fresh story. No stuck controls, duplicated events, extra inventory or replayed deliveries. |
| UI review | Check 1280×720, 1920×1080 and letterboxed 4:3, mouse and keyboard. Verify the last letter line, port labels, no boxed hover overlays, no wrong-direction arrows or baked-in duplicate goods. |
| Regression | Run existing EditMode TradeTests and PlayMode LetterHighlightTests, CarpentryTests and HarborLoopTests plus new VoyageTests and VoyageScreenTests. Record the existing 3D grounded-test issue separately if reproduced. |

Use Unity Test Runner or the repository's isolated Unity test procedure. Record editor version, counts and failures. Deliver a clean playthrough and a correction playthrough with screenshots of loading, ties, assignments, route and return. Include exact integration instructions for Sprint 5 and unresolved art or historical review notes in HANDOFF.md. Keep generated output, recordings, recovery files and secrets out of commits.
