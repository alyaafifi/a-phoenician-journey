# Project handoff

## Rules for every human and AI contributor

1. Read this file and check the working tree before starting. Use the most recent entries to see what changed, what was verified, and what still needs attention.
2. Before **every** commit, add or finalize one entry that describes exactly what is going into that commit. Stage `HANDOFF.md` with the change and review the staged diff against the entry. If the staged scope changes, update the entry before committing.
3. Record who did the work, including the AI assistant or human contributor, who requested or approved it, and the actual Git author and committer if they differ. Use the name from Git for Git attribution. Keep AI assistance separate from Git authorship.
4. Record when the entry was prepared and the Git author date and time in ISO 8601 with a time zone offset. While work is pending, mark the Git author date and identity as pending. When the commit is authorized, choose the author timestamp before staging the final entry and use that same timestamp with `git commit --date`. Git records the committer timestamp and commit hash when it creates the commit. Use the commit subject and author timestamp to find the entry in Git.
5. Explain the purpose, changed files, technical behavior, decisions and rationale, and any meaningful tradeoffs. State what was verified, how it was verified, and the result. Note any remaining limitations or follow-up with enough detail for the next contributor to resume.
6. Preserve earlier entries. Add new entries above them. Keep passwords, tokens, private keys, and environment variable values out of the log.
7. Obtain explicit user authorization before committing or pushing. When authorization is pending, leave the entry marked **Pending** and the changes in the working tree.

## Entry template

```markdown
### Proposed or final commit subject

- Status: Pending / Ready for this commit
- Recorded at: YYYY-MM-DDTHH:MM:SS±HH:MM
- Work by: Human contributor(s) and AI assistant(s)
- Requested or approved by: Name or role and approved scope
- Git author: Configured name, or pending
- Git committer: Configured name if different, or pending
- Git author date: ISO 8601 with offset, or pending
- Purpose: What prompted the change and what the commit delivers
- Changes: Files, implementation details, and behavior
- Decisions: Choices, rationale, and meaningful tradeoffs
- Verification: Commands or manual steps, results, and gaps
- Follow-up: Remaining work, risks, or decisions
```

## Entries

### Add the final A Phoenician Journey poster

- **Status** Ready for this commit. Recorded at 2026-12-26T17:56:28+02:00. Codex prepared the handoff and packaged the user's final PowerPoint. The user requested removal of the earlier version and authorized committing and pushing to main.
- **Git author and committer** anthonymerhy. Git author date 2026-12-26T17:56:28+02:00.
- **Changes** Use `output/poster-2026/final/A_Phoenician_Journey_Final_Poster.pptx` for the final poster. The file comes directly from the user's attachment. The superseded local A1 draft and its identical working copy were never tracked.
- **Verification** Compared the poster byte for byte with the attachment and checked the single-slide PowerPoint archive with `unzip -tq`. Both checks passed. No game files changed.

### Build the 2D story for itch.io

- **Status** Ready for this commit. Recorded at 2026-12-22T12:25:03+02:00. Work by Codex at the user's request. The user approved committing and pushing to main.
- **Git author and committer** anthonymerhy. Git author date 2026-12-22T12:45:03+02:00.
- **Changes** Installed Unity 6000.6.8f1 Web Build Support locally. Added BuildWebStory in `unity/Assets/Editor/BuildScript.cs` targeting Harbor2D in Builds/WebStory. Shared the existing gzip and fallback settings with the 3D command, keeping separate outputs. Updated `UNITY_MIGRATION.md` with build and packaging instructions.
- **Verification** Built from an isolated copy of 9c91f1f with the new build command. The 63 MB archive in `unity/Builds/Itch/a-phoenician-journey-9c91f1f.zip` passed unzip integrity checks. Tested the extracted ZIP over local HTTP through title, harbor and dyer instructions. Play Mode had 27 passes, 3 explicit skips and a repeatable failure in the separate 3D PlayerSettlesOnTheGroundAtSpawn test.
- **Publication** The user authorized publishing A Phoenician Journey on itch.io. Uploaded the archive as a free in-browser game, enabled unlisted search and browse, and hid the project in the profile editor. Use the creator dashboard to retrieve the unlisted link. Verified the hosted Unity title controls, persisted settings and published status. Requests without cookies returned the game page with Run game and noindex, and no game link on the profile. Full hosted playthrough and audio remain untested.

### Louder lightning strike and a longer POW in the ending

- **Status** Ready for this commit. The user authorized commit and push.
- **Recorded at** 2026-12-22T11:40:00+02:00
- **Work by** Claude Code at the request of Programmer B (alyaafifi). Git author and committer alyaafifi. Git author date 2026-12-22T11:40:00+02:00.
- **Purpose** The user asked for a louder lightning sound in the ending, and said the teacher's POW frame did not appear.
- **Changes**
  - `effects-cues.json` adds `thunder-strike` (5.0 s), a close thunder crack with wood splintering, made with ElevenLabs sound effects. `HarborStory.Ending.cs` plays it at full volume on page 65, on top of Programmer A's `squall.wav`, which is unchanged.
  - Page 68 (POW!) now holds for 1.8 s instead of 1.1 s, which makes the ending 0.7 s longer.
  - `AUDIO_CUES.md` notes the thunder strike.
- **Decisions**
  - The thunder in `squall.wav` sits under the rain and waves. A separate strike makes the lightning louder without also making the rain louder.
  - A temporary Play Mode probe captured the `EndingMotion` surface on pages 65–69. It showed that POW renders correctly, fully visible, for its whole beat. It was only on screen briefly, right after the 0.55 s slam. The probe was removed before this commit.
- **Security** The key was entered at a hidden prompt in a temporary script outside the repository and cleared afterwards. No key is in the repository.
- **Verification** Unity 6000.6.8f1 batch runs on 22 December 2026.
  - Edit Mode: 41 of 41 passed.
  - Play Mode: 28 of 28 passed, with the 3 explicit screenshot captures skipped. The run included `EndingTests` and the 10-second storm check.
  - The Windows 2D story build succeeded (255 MB).
- **Follow-up**
  - Listen to the strike's level against the storm and the "Hold on!" line.
  - If POW still feels missed, consider a punch-in on page 68 in `EndingMotion.shader`.

### Keep cargo drop locations visible while loading

- **Status** Ready for this commit. Recorded at 2026-12-22T00:29:08+02:00. Work by Codex at the user's request. The user approved committing and pushing to main.
- **Git author and committer** anthonymerhy. Git author date 2026-12-22T00:33:14+02:00.
- **Changes** In `VoyageScreen.Deck.cs` and `Harbor.uss`, the loading prompt points players toward six gold outlines. Empty spots show location names and brighten on hover or focus. Occupied spots dim and hide their labels so cargo remains visible. Undo restores the label.
- **Decision** The user chose location names to help players find targets while keeping the cargo matching puzzle intact. Labels ignore pointer events.
- **Verification** Added visibility and undo coverage in `VoyageScreenTests.cs`. All 10 Unity Play Mode voyage tests and captures passed in an isolated copy. Reviewed loading at 1024×768, 1280×720 and 1920×1080. Mac build succeeded in `unity/Builds/CargoTargets`. The standalone app has not been playtested.

### Voice the dyer, add dyeing sounds, and celebrate two- and three-star results

- **Status** Ready for this commit. The user authorized commit and push.
- **Recorded at** 2026-12-21T10:10:00+02:00
- **Work by** Claude Code at the request of Programmer B (alyaafifi). Git author and committer alyaafifi. Git author date 2026-12-21T10:10:00+02:00.
- **Purpose** After carpentry and loading were voiced, the user asked for the purple dye minigame to get a voice and real sounds too. The user then asked for sparkles and cheerful sounds when one of the three harbor minigames ends with two or three stars.
- **Changes**
  - `tools/audio/dye-cues.json` adds 7 lines for the dyer: the murex intro, the dipping instructions and one line per result. The dyer uses Bill (premade, `pqHfZKP75CvOlQylNhV4`), a voice used nowhere else. The WAVs are in `Resources/Audio/Dialogue`.
  - `effects-cues.json` adds `cloth-rustle`, `dye-dip`, `dye-soak` (a loop) and `dye-lift` to `Resources/Audio/Effects`.
  - `StoryAudio` adds a looping effect channel (`StartEffectLoop`, `StopEffectLoop`, `EffectLoop` for tests), which `StopAll` also stops.
  - `DyeScreen` takes an optional `StoryAudio`, which `HarborStory` passes in.
    - The dyer speaks the intro when the stall opens, and the instructions on the first attempt of each visit only.
    - The dyer speaks the result line that matches the on-screen text.
    - Grabbing the cloak rustles. Dipping it splashes and starts the soak loop.
    - Lifting it stops the loop and plays the drip. Leaving the stall stops the voice and the loop.
  - `StoryAudioTests` adds a test that follows the dyer's lines and the bath sounds through a too-soon attempt and a retry.
  - `StarCelebration` (new, `Scripts/UI`) handles two- and three-star results.
    - It sends gold four-pointed sparkles out from the star row and pulses each earned star.
    - It plays `stars-good` for two stars, and `stars-great` with about twice as many sparkles for three.
    - One star or none stays quiet.
    - The sparkles run on the UI scheduler with unscaled time and remove themselves after 1.3 s.
    - `DyeScreen.ShowResult`, `CarpentryScreen.Result` and the voyage results call it. The voyage results celebrate once per run, not every time the card is reopened.
  - `effects-cues.json` adds `stars-good` and `stars-great`. These are short lyre chimes, made with ElevenLabs sound effects.
  - `StoryAudioTests` adds a test that one star stays quiet, and that two and three stars sparkle and cheer, with more sparkles for three.
  - `AUDIO_CUES.md` lists the cues with lengths.
- **Decisions**
  - Celebrations are limited to the three harbor minigames, at the user's request. The classroom and the ending are unchanged.
  - The dyer is never shown in the art, so the dyer uses an older voice that is easy to tell apart from the shipwright and the foreman.
  - Retries don't repeat the instructions.
  - The first generation run checked the voice list, found the guessed voice ID was wrong and stopped before generating anything. The ID in the cue sheet comes from the user's account.
- **Security** The key was entered at a hidden prompt in a temporary script outside the repository and cleared afterwards. No key is in the repository.
- **Verification** Unity 6000.6.8f1 batch runs on 21 December 2026.
  - Edit Mode: 41 of 41 passed.
  - Play Mode: 26 of 27 passed, with the 3 explicit screenshot captures skipped. The one failure was the flaky 3D `HarborLoopTests.PlayerSettlesOnTheGroundAtSpawn`, which is unrelated to this change. Every 2D story test passed, including the dye audio and celebration tests.
  - The Windows 2D story build succeeded (255 MB).
- **Follow-up**
  - Listen in the game, and check that the `dye-soak` loop is seamless and not too loud under the voice.
  - Watch a two-star and a three-star result in each minigame. Check that the sparkles aren't clipped by the card, and that the cheer doesn't cover the result line.
  - Clips were made on the ElevenLabs free plan, so credit ElevenLabs.

### Animate the homeward finale and extend the storm to ten seconds

- **Status** Ready for this commit. The user authorized the commit, merge and push to main, then chose the ten-second storm before publication.
- **Recorded at** 2026-12-20T21:22:09+02:00. Git author and committer are anthonymerhy. Git author date is 2026-12-20T21:22:09+02:00.
- **Work by** Codex at the user's request. The user chose a cinematic storm, gentle classroom movement, the existing paintings and a ten-second storm with the classroom pacing preserved.
- **Changes** HarborStory.Ending.cs renders a non-interactive EndingMotion layer under the controls using the new EndingMotion.shader and Unity metadata. Pages 63–65 run for 5.6, 2.9 and 1.5 seconds, bringing the ending to about 31.25 seconds. The new squall.wav starts on page 63. AUDIO_CUES.md documents the mix. Voices retain their original speed. Rain at two depths, waves, sail and cloak movement, camera roll and a lightning wash lead into the raised book. The desk impact settles into the painted POW frame. Classroom poses use brief dissolves, focus recovery, dust and restrained camera moves. Pages 72–73 close a continuous eyelid mask over page 71. Page 74 fades up the original page 75 lettering. Reduced motion and unsupported graphics retain the original stills. HarborStory releases the layer on disable, Skip and completion.
- **Tradeoffs** The original facial poses and book poses remain illustrations. No generated replacement art or lip sync. Mask coordinates depend on the original layout. Recheck after artwork changes.
- **Verification** On macOS Unity 6000.6.8f1 all seven EndingTests and StoryAudioTests passed, including a ten-second timing assertion, replay, Skip, cleanup, reduced motion, restart and harbor return. The initial cinematic render check sampled three moments per beat. Both updated Mac builds are in unity/Builds/CinematicStorm. Only the local preview bypasses the story. Windows and hardware performance remain untested.

### Slow the homeward finale and show finished cedar joints after carpentry

- **Status** Ready for this commit on main. The user authorized the handoff, commit and push before work on the cinematic ending.
- **Recorded at** 2026-12-20T21:09:25+02:00
- **Work by** Codex at the user's request. Git author and committer are anthonymerhy. Git author date is 2026-12-20T21:09:25+02:00.
- **Scope** The two development notes below cover HarborStory.Ending.cs, CarpentryScreen.Joints.cs and CarpentryTests.cs. They explain the pacing and artwork decisions. The combined version retains the voice, effects and cursor changes from c038c05.
- **Checks** Unity Play Mode ran both EndingTests and CarpentryTests on the combined main checkout on macOS. All tests passed. Windows remains untested. Local builds and recovery files stay outside Git.

### Show the finished cedar joints in both shipwright result frames

- **Status** Included in the commit above.
- **Recorded at** 2026-12-20T18:52:15+02:00
- **Work by** Codex at the user's request. The user chose matching cedar and four visible wooden peg ends.
- **Changes** CarpentryScreen.Joints.cs draws a non-interactive Painter2D overlay on inspect and approval after hammering. It closes both painted slots and places a pair of flush pegs across each seam. The workbench clears it on replay or exit. The paintings, scoring, and repair state are unchanged. Recheck the coordinates if either illustration changes.
- **Verification** Inspected both Unity renders at 1366 × 768. All five CarpentryTests passed, including checks for the overlay on each result frame and cleanup on replay. Mac build and preview images in unity/Builds/FinishedHull include the slower ending. Windows untested.

### Slow the homeward storm and classroom ending

- **Status** Included in the commit above.
- **Recorded at** 2026-12-20T18:36:49+02:00
- **Work by** Codex at the user's request for slower ending frames. Codex selected a 27-second sequence.
- **Changes** HarborStory.Ending.cs holds pages 63–74 longer, with at least half a second after each spoken line. The 3.48-second squall starts at the warning on page 64, 3.5 seconds before the desk impact. Voice playback speed, captions, Skip and end actions are unchanged.
- **Checks** Both ending Play Mode tests passed in an isolated Unity copy. Temporary timing instrumentation measured 27.19 seconds from page 63 to 75. The Mac build succeeded in unity/Builds/SlowerEnding. Windows untested.

### Voice the shipwright and loading briefing, add action sounds, and use the gold arrow cursor

- **Status** Ready for this commit. The user tried the build and authorized commit and push.
- **Recorded at** 2026-12-20T19:25:00+02:00
- **Work by** Claude Code at the request of Programmer B (alyaafifi). Git author and committer alyaafifi. Git author date 2026-12-20T19:25:00+02:00.
- **Purpose** The user asked for the carpentry minigame to be voiced and for real-life sounds when sawing, tying ropes, hammering and the other actions. After listening, the user asked for loading to open with a voice like carpentry does, and for the designed gold arrow in the harbor to actually be usable.
- **Changes**
  - `tools/audio/carpentry-cues.json` adds 17 shipwright lines (Callum, as in `shipwright-demo`). Each step's on-screen line is voiced, or a short spoken version of the instruction. The WAVs are in `Resources/Audio/Dialogue` (24 kHz mono, LFS).
  - `tools/audio/effects-cues.json` adds 15 action sounds in the new `Resources/Audio/Effects` folder (48 kHz, LFS).
  - `StoryAudio.PlayEffect(cue, volume)` plays an effect as a one-shot without cutting the voice, and records `LastEffect` for tests.
  - `CarpentryScreen.Paint` speaks each step once per visit (`carpentry-<step>`). It skips the demo, which has its own timed line, the bench intro and the inspect pause. Closing the screen now stops any line. Sounds play on the cord reaching the mark, each saw stroke, each awl mark, tenon and peg seated, each chisel strike (and the demo's first blow), the fit result and each mallet tap.
  - `VoyageScreen` plays a thud or knock when stowing, rope when a load is tied, coins on a match, sail and waves on Set sail, and a bell at each port.
  - `voyage-cues.json` adds `voyage-briefing-1` to `-3`, Chris reading the three loading briefing frames. `VoyageScreen` plays each frame's line once as the player clicks Continue, and resets when the briefing reopens.
  - `HarborStory.Cursor.cs` makes the gold arrow (`Harbor2D/pointer-icon`) the mouse cursor while the 2D story runs, and restores the system cursor when it ends. It makes a 40 px readable copy on the GPU, so the artwork's import settings are unchanged. The hover badge that showed the same arrow in a hotspot's corner, which looked clickable but wasn't, is removed from `HarborStory.AddHotspot` and `Harbor.uss`.
  - `StoryAudioTests` adds a test that every new line and sound loads. The voyage voice test now checks the three briefing lines.
  - `AUDIO_CUES.md` lists both cue sheets with clip lengths and triggers.
- **Decisions**
  - Programmer A's carpentry files get only small single-line hooks, so they are easy to merge. The synthesized bow-drill scrape is kept.
  - Voice lines play when a step opens, not on every retry hint, so they don't repeat while the player tries again.
- **Security** The key was entered at a hidden prompt in a temporary script outside the repository and cleared afterwards. No key is in the repository.
- **Verification** Unity 6000.6.8f1 batch runs on 20 December 2026.
  - Edit Mode: 41 of 41 passed.
  - Play Mode: 25 of 25 passed, with the 3 explicit screenshot captures skipped.
  - The Windows 2D story build succeeded (254 MB) with the briefing voice and cursor.
  - The user listened to the carpentry and action sounds, then tried the briefing voice and the cursor in the game, and approved both.
- **Follow-up**
  - Check the arrow cursor's size on a high-resolution screen. Batch tests cannot show the hardware cursor.
  - All clips were made on the ElevenLabs free plan, so credit ElevenLabs and keep use non-commercial.

### Voice the ending, shipwright and voyage, and let a dropped cargo swap merchants

- **Status** Ready for this commit. The user authorized commit and push.
- **Recorded at** 2026-12-19T22:45:00+02:00
- **Work by** Claude Code at the request of Programmer B (alyaafifi). It covers Programmer A's ElevenLabs handoff, plus voices for the Sprint 4 loading and voyage that the user asked for after play-testing it silent. Git author and committer alyaafifi. Git author date 2026-12-19T22:45:00+02:00.
- **Purpose** Voice the six spoken ending frames and the shipwright's chisel demonstration, using playback code that was already on main (`StoryAudio.PlayDialogue`, `HarborStory.Ending.cs`, `CarpentryScreen.Joints.cs`). Give the loading and voyage a spoken instruction at each step, so the player hears what to do. The user got stuck at the route step without it.
- **Changes**
  - `Resources/Audio/Dialogue` holds 19 WAVs (24 kHz mono, LFS) with their Unity metadata and the folder's `Dialogue.meta`: 7 lines from Programmer A's `dialogue-cues.json`, plus 12 from the new `tools/audio/voyage-cues.json`.
  - `dialogue-cues.json` now uses Will (`bIHbv24MWmeRgasZH58o`) as the student.
  - `VoyageScreen` takes an optional `StoryAudio`, which `HarborStory` passes in. The foreman (Chris) speaks once when loading, tie-down, matching, route planning and results open, when the fifth stop is chosen, and on Head home. Each merchant speaks their request when their card opens. Sailing and closing the screen stop speech.
  - `VoyageScreenTests` adds a test for which line plays at each step.
  - Matching fix: once all five ports had a cargo, a wrong match could only be fixed through a merchant card's Remove button, and the user could not find it. `VoyageSession.Reassign` now lets a cargo dropped (or tapped) on a taken port swap with that port's cargo. If the dropped cargo had no port, the other one goes back to the tray. `TryAssign` still refuses taken ports. The mismatch hint now says to click a red port and drag the right cargo onto it. A new edit-mode test covers the swap, and the mistakes play test fixes both wrong ports with one swap.
  - `AUDIO_CUES.md` lists both casts with clip lengths.
- **Decisions**
  - The user found the proposed Charlie too old for the student after one test take and chose a younger premade voice. Only that line was regenerated, and Liam stays the young harbor worker.
  - Only the main instruction of each step is voiced, not every hint, so lines don't repeat while the player retries. The merchants have five distinct premade voices (Matilda, George, Roger, Sarah, Lily).
  - Imported clips use the same settings as the existing harbor and ending audio.
- **Security** Each key was entered at a hidden prompt in a temporary script outside the repository and cleared afterwards. One key was pasted at a normal shell prompt by mistake. The user was asked to delete it and created a new one, and the line was removed from the local PowerShell history. A later key was lost when the laptop shut down, and the user was asked to delete it in the ElevenLabs dashboard. No key is in the repository.
- **Verification** Unity 6000.6.8f1 batch runs on 19 December 2026.
  - Edit Mode: 41 of 41 passed.
  - Play Mode: 24 of 24 passed, with the 3 explicit screenshot captures skipped. The suites included the new voice test, VoyageScreenTests 6/6, EndingTests 4/4, CarpentryTests 5/5, LetterHighlightTests 4/4 and StoryAudioTests 2/2.
  - The 3D `HarborLoopTests.PlayerSettlesOnTheGroundAtSpawn` passed in this final run but failed in the run before it, so it is flaky and unrelated to this change.
  - A temporary probe confirmed all seven ending and shipwright clips load and play.
  - The Windows 2D story build succeeded (252 MB) before the swap fix, which changes only scripts.
- **Follow-up**
  - No one has listened yet in the editor. Check the ending frame timing, that "Hold on!" is audible over the storm, and that speech stops on Skip ending and when leaving the shipwright demo or the voyage. Also check how Byblos and Kition are pronounced.
  - All clips were made on the ElevenLabs free plan, recorded in `AUDIO_CUES.md`. The free plan requires crediting ElevenLabs and allows only non-commercial use, so add the credit to the game's credits or the presentation.
  - `Assets/_Recovery/0.unity` is a Unity crash backup from the shutdown and is not part of this change.

### Animate Byblos harbor and match the missing hull plank to the carpentry repair

- **Status** Ready for this commit. The user authorized committing Sprint 6.1 and merging it into main for publication.
- **Recorded at** 2026-12-19T20:30:25+02:00
- **Work by** Codex at the user's request. Git author and committer are anthonymerhy. Git author date is 2026-12-19T20:30:25+02:00.
- **Scope** HarborBreeze.shader, HarborMotion, HullDamage and their Unity metadata, HarborStory, CarpentryScreen and its Joints partial, CarpentryTests, EndingTests and this handoff. The three work notes below document development in reverse order. The square-ended upper opening and opaque bottom card supersede the earlier splintered gap and top card.
- **Purpose** Keep the original harbor illustrations and hover feedback while adding ambient motion and showing the actual repair from the harbor through measurement. The fourth peg restores the intact ship in the harbor and ship detail.
- **Verification** The final seven targeted Play Mode tests passed on macOS and the standalone build succeeded. Earlier test runs and visual checks are detailed below. Windows remains untested. Recheck the shader masks and plank alignment if the illustrations change. Builds, recordings, output and recovery files stay local.

### Align the missing plank with the carpentry repair

- **Status** Sprint 6.1 development note. See the final entry above.
- **Recorded at** 2026-12-19T20:29:02+02:00
- **Work by** Codex at the user's request. The user selected the square-ended opening with ribs and two sockets across all views.
- **Changes** HullDamage projects one upper plank opening above the decorative band in the harbor, ship hover and detail. CarpentryScreen uses it between the measuring marks beneath the hands and cord. The sockets share the joint centers used to fit and drill the replacement in CarpentryScreen.Joints. HarborStory restores the lower ship dialogue position and uses an opaque card to cover the embedded caption. The original paintings are unchanged.
- **Checks** Seven selected Unity Play Mode tests passed, including CarpentryTests coverage of measuring through the overlay and moving on to timber selection. Inspected the harbor, hover, detail and measurement renders. The updated Mac preview is in unity/Builds/Sprint6.1-Plank. Windows not tested.

### Show the missing cedar plank until the hull repair is complete

- **Status** Sprint 6.1 development note. See the final entry above.
- **Recorded at** 2026-12-19T20:23:17+02:00
- **Work by** Codex at the user's request. The user selected one missing plank with exposed ribs and splintered ends.
- **Changes** HullDamage.cs and metadata add a non-interactive Painter2D layer. HarborMotion adjusts the seam for ship hover. HarborStory puts the ship card above the damaged hull and uses the original intact views once CarpentryScreen.Repaired is true after the fourth peg. A new story resets the workshop. No original images modified.
- **Checks** Nine EndingTests and CarpentryTests passed in Unity Play Mode, including a new test simulating repair by setting the workshop score. Inspected isolated renders of the harbor, hover and ship detail. Mac build succeeded in unity/Builds/Sprint6.1-Repair. Windows untested.
- **Follow-up** The original ship close-up has a baked-in AI GENERATED ZOOM IN caption near the bottom, now visible with the panel above. A clean source image would help. Keep the three seam placements aligned if the artwork changes.

### Animate the Harbor2D workshop selection screen (Sprint 6.1)

- **Status** Sprint 6.1 development note. See the final entry above.
- **Recorded at** 2026-12-19T20:16:08+02:00
- **Work by** Codex at the user's request. The user chose natural movement on the original illustrations and occasional distant birds.
- **Changes** HarborStory routes the idle and three highlighted paintings through HarborMotion. The non-interactive UI Toolkit layer reuses a 1366 × 768 render texture, schedules updates about every 33 ms while attached, skips disabled controls and falls back to still artwork without shader support. HarborBreeze.shader animates sea reflections, clouds, awning, foliage, sail and hanging cloth and draws three gulls on a 22-second cycle. Includes Unity metadata. No paintings, hotspot bounds or other scenes changed.
- **Tradeoffs** Masks follow this particular composition, including the enlarged ship. Recheck the masks if the designer changes the layout. The hull rests on supports.
- **Verification** Isolated Unity 6000.6.8f1 Mac run passed all 19 selected Play Mode tests across EndingTests, CarpentryTests, VoyageScreenTests, LetterHighlightTests and StoryAudioTests. New EndingTests coverage samples the moving sea, sail and cloth, checks the stationary hull, switches all highlights and leaves and reopens the harbor. Inspected the rendered surface. Standalone Mac build succeeded in unity/Builds/Sprint6.1 (ignored).
- **Follow-up** Review motion in the standalone player via Skip to harbor and test Windows.

### Complete the Harbor2D finale, add translation skip and prepare ElevenLabs dialogue

- **Status** Ready for this commit on main. The user authorized committing and pushing the pre-animation work.
- **Recorded at** 2026-12-19T20:08:57+02:00
- **Work by** Codex at the project user's request. Git author and committer are anthonymerhy. Git author date is 2026-12-19T20:08:57+02:00.
- **Scope** This commit includes the three work notes below, including the earlier Sprint 4 planning archive in art/sprint-4. The merged voyage supersedes the archive's proposals. The later speech integration supersedes the caption-only ending notes. The Mac app was rebuilt after the translation and timing changes. Local builds, portable ZIPs, recordings and recovery files are excluded.
- **Checks** See the dated verification notes. The final Play Mode run passed 20 tests with three explicit screenshots skipped and the existing 3D ground failure. ElevenLabs recordings remain with Programmer B.

### Add the translation shortcut and pace the shipwright demonstration for speech

- **Status** Included in the pre-animation commit dated 2026-12-19T20:08:57+02:00.
- **Recorded at** 2026-12-19T19:44:06+02:00
- **Work by** Codex at the user's request. The user selected English review before the harbor, a slower automatic demonstration, and ElevenLabs dialogue for the ending and demonstration. Programmer B holds the key.
- **Changes** LetterScreen offers Skip translation during the guide, tip and puzzle. It stops narration and reuses VoyageScreen's English order with Enter harbor. Normal completion retains Look around. CarpentryScreen and its Joints partial now show four demonstration frames for at least 1.2 seconds each, extending automatically to fit the shipwright. HarborStory supplies StoryAudio. HarborStory.Ending holds each spoken frame for its clip plus 0.15 seconds or the existing minimum.
- **Audio handoff** [ELEVENLABS_HANDOFF.md](ELEVENLABS_HANDOFF.md) and tools/audio/dialogue-cues.json specify seven clips and private generation instructions. The portable ZIP is in output/ElevenLabs-Claude.zip. No new voice recordings are included. Generate into unity/Assets/Resources/Audio/Dialogue, audition them, bring along Unity metadata, and rebuild after import. Keep existing classroom and storm effects.
- **Verification** Checked all seven texts and IDs against source and verified the ZIP. Unity Play Mode in isolation passed 20 tests including LetterHighlightTests, CarpentryTests and EndingTests. Three explicit screenshots skipped. The known 3D ground assertion failed again. Voice duration and pronunciation with the final WAVs remain unverified.

### Complete the Harbor2D return voyage and classroom ending

- **Status** Included in the pre-animation commit dated 2026-12-19T20:08:57+02:00.
- **Recorded at** 2026-12-19T19:25:24+02:00
- **Work by** Codex for the project user, who approved a timed storm, captions, Skip, replay, a fresh story and a harbor revisit.
- **Changes** VoyageScreen and VoyageScreen.Map accept an ending callback from HarborStory. Head home still raises ReturnStarted once at departure. The UI cuts to the ending 55% along the return path, or immediately on map skip or reduced motion. Reopening a returning voyage resumes the trip from its final stop. The standalone voyage UI keeps its summary fallback.
- **Presentation** HarborStory.Ending plays SCREENS SEQUENCE F pages 63–75 (Resources/Harbor2D/Ending) using unscaled timing. VoyageArtImporter preserves full frame resolution. StoryAudio plays original synthesized storm and desk impact WAVs under Resources/Audio/Ending and existing classroom ambience. Dialogue is caption-only. Harbor.uss styles captions and end controls. Skip ending and Escape reach the end card. Replay and Revisit harbor preserve deliveries. New story recreates the workshops, trade and voyage sessions.
- **Verification** Isolated Unity 6000.6.8f1 run. 40/40 Edit Mode passed. 18 Play Mode passed including both new EndingTests exercising Harbor2D, all frames, replay, skip, revisit, restart and reduced motion. Three explicit screenshot cases skipped. The separate 3D HarborLoopTests.PlayerSettlesOnTheGroundAtSpawn failed its previously intermittent grounded assertion. Git diff whitespace check passed.
- **Build** Built the single Harbor2D scene with a temporary editor helper targeting StandaloneOSX. Local ignored app under unity/Builds/MacStory launched headlessly for seven seconds with no logged exceptions. Manual visual and sound review and Windows build remain unverified.

### Add the Sprint 4 voyage: load, tie down, match merchants and sail five deliveries

- **Status** Ready for this commit on `sprint-4-voyage`, a branch from `origin/codex/sprint-3-carpentry` (fa15ae6). The user authorized the commit and push. Merging into `main` waits for a decision with Programmer A. One merge of this branch brings in both Sprint 3 and Sprint 4.
- **Recorded at** 2026-12-18T18:14:00+02:00
- **Work by** Claude Code at the request of Programmer B (alyaafifi), following the Sprint 4 brief and art index from the team's zip. The user chose the brief's defaults: all five deliveries, loading unlocked after both workshops, reversible mistakes, a separate 2D screen, three stars, and index-based route scoring.
- **Git author** alyaafifi. **Git committer** alyaafifi. **Git author date** 2026-12-18T18:14:00+02:00
- **Purpose** Sprint 4 turns the cargo order into the main 2D activity after the dye and carpentry workshops. The player stows six pieces, ties them down, matches five goods to five merchants and plans the route Byblos → Kition → Egypt → Carthage → Caere → Gadir.
- **Changes**
  - `Scripts/Trade/VoyageOrder.cs` is the order table, with stable IDs for goods, pieces, slots, ports and rings. Two separate cloth pieces go to Kition (letter lines 3–4), cedar to Egypt (lines 5–6), wine to Carthage, oil to Caere and beads to Gadir. Route cost is the sum of index steps along the corridor. The best is 5.
  - `Scripts/Trade/VoyageSession.cs` holds the rules, with no UI or frame timing. Phases run Locked → Stow → Secure → Match → Route → Sailing → Delivered → Returning. Every step can be undone. A dispatch rechecks everything.
  - `Scripts/UI/VoyageScreen.cs`, `.Deck.cs` and `.Map.cs` draw it with UI Toolkit in the 1366×768 designer frame. The screens are briefing (designer pages 48–50), deck stowing by drag or tap, rope tying between rings, merchant matching on the map (page 52), route planning, the sailing animation, results and the return. Read letter opens an overlay with lines 3–6 highlighted and returns to the same view. Escape closes the overlay first, then the selection, then the screen.
  - `HarborStory.cs` (Anthony's file) now opens VoyageScreen from the ship instead of the old CargoScreen, adds Read letter and Explore map, and updates the harbor banner. CargoScreen stays for the 3D scene. `LetterScreen.cs` exposes a read-only `EnglishLines` list.
  - `Editor/VoyageArtImporter.cs` imports `Resources/Harbor2D/Voyage` (15 PNGs from the zip, tracked by LFS) with no mipmaps, clamped and uncompressed. `Harbor.uss` gains the `.voyage` styles.
  - `SOURCES.md` has a new "Sprint 4 voyage" section. `CARGO_RESEARCH.md` has a per-delivery evidence table and open questions.
- **Decisions**
  - Stars: one for a correct load, one for matching all five on the first complete check, and one for a route with no extra sailing. Mistakes cost only the star.
  - Route scoring never measures the illustrated map. The lines drawn on the map follow hand-placed sea lanes so they stay on water.
  - On the map, the cargo icons sit to the right of each port dot, and the docked ship sits away from the printed name. This keeps them from covering the names.
  - Merchant requests, slots, quantities and the single voyage are labelled as fictional teaching choices in the research files.
  - The cloth rings sit above and below the two rolls, so the one rope runs across both of them. This change came from the user's play test.
  - After a correct check, the route step tells the player to click the five ports in order and counts the stops chosen. A play test showed the next step was unclear.
  - A drag needs the stage to capture the pointer, because a Button captures it first. A tap is then sent back to the button as a submit event.
- **Technical skills used** C# and UI Toolkit (Painter2D, pointer capture, USS), Unity Test Framework in batch mode, AssetPostprocessor import settings, Git LFS, and primary-source research.
- **Verification** Unity 6000.6.8f1 batch runs on 18 December 2026. Edit Mode: 40 of 40 passed, including 17 new VoyageTests covering all 120 route orders. Play Mode: 17 of 17 passed and 3 skipped. The skipped ones are the explicit `VoyageScreenshots` review fixture. The 5 new VoyageScreenTests cover perfect play, recoverable mistakes, drag drops, Escape order and resuming the voyage. `HarborLoopTests.PlayerSettlesOnTheGroundAtSpawn` passed in this run but failed in earlier ones, so treat it as unreliable. `VoyageScreenshots` rendered 19 steps at 1280×720, 1920×1080 and 1024×768 into the git-ignored `unity/Logs/VoyageScreenshots`. Those images were reviewed. `BuildScript.BuildWindowsStory` succeeded (201.8 MB) and the build ran 20 seconds with no errors in Player.log. `git diff --check` was clean.
- **Sprint 5 integration** Subscribe to `VoyageSession.ReturnStarted` (`Action<VoyageResult>`). It fires once, when the player chooses Head home. `VoyageResult` gives `Stops`, `Receipts`, `Stars`, the three star flags, `RouteCost` and `ExtraSailing`. HarborStory creates the session in `OnEnable`, so the ending scene should hook in there. The return currently ends on a "Homeward bound" summary.
- **Follow-up**
  - No one has played the whole voyage by hand in the built game yet. In particular, drag feel on a touchpad has not been checked.
  - Programmer A should review the historical notes, especially the oil to Caere evidence (the Ekron source is Philistine, and the Pyrgi tablets date to about 500 BCE).
  - The 3D ground test should be investigated separately.

### Prepare Sprint 4 ship loading and trade routes for Programmer B

- **Status** Included in the pre-animation commit dated 2026-12-19T20:08:57+02:00.
- **Recorded at** 2026-12-17T22:24:01+02:00
- **Work by** Codex at the project user's request for an implementation plan and missing artwork to share with Programmer B's Claude.
- **Scope** See [the Sprint 4 brief](art/sprint-4/SPRINT_4.md) and [visual index](art/sprint-4/ART.html). Designer contains SCREENS SEQUENCE F pages 48–62. Cargo contains six trimmed designer assets and five ImageGen concepts for individually movable goods. Based on the cargo Canva brief and decoded letter. Proposed scoring, workshop gating, slots and 2D integration are for approval. Preserve the separate 3D sample and reserve the storm for Sprint 5.
- **Verification** Reviewed both Canva references, checked PDF exports, sprite alpha margins, index paths and portable ZIP integrity. No gameplay or Unity import changes. No new Unity tests run. Art approval, historical review of merchant text and implementation remain open.

### Add the Sprint 3 cedar carpentry minigame with manual bow drilling

- **Status** Ready for this commit on `codex/sprint-3-carpentry`
- **Recorded at** 2026-12-17T22:16:03+02:00
- **Work by** Codex at the project user's request. User approved stepped carving with undo, new matching tool art and per-joint scoring. User authorized commit and push. Git author and committer are anthonymerhy. Git author date is 2026-12-17T22:16:03+02:00.
- **Changes** HarborStory opens CarpentryScreen from the Harbor2D cedar hotspot. CarpentryScreen.Joints handles the second half. Harbor.uss styles the overlay. DyeScreen exposes its illustrated star painter internally for reuse. Resources/Harbor2D/Carpentry contains 25 exports from the designer's SCREENS SEQUENCE F (pages 19–20, 24–28, 30–37, 39–41, 44, 46–47), plus an ImageGen bow, spindle and peg based on the designer's hand tools. The drill is an illustrative reconstruction.
- **Gameplay** Stretch the cord, avoid splits and knots, then make six alternating vertical strokes per cut. Mark both centers with the awl, place the tenons and watch the chisel demonstration. Widen and deepen each pocket, undo and retest by dragging the upper plank down. Drill four holes, insert four pegs and tap them flush. The fourth peg records completion. Each joint without a failed fit, overcut, undo or drilling overshoot earns another star. Best score lasts for this harbor session. Export timber remains separate from the repair and no cargo changes were made.
- **Bow drill** User approved replacing the motor-like sound and automatic drilling. CarpentryScreen.Drill pins the spindle to a ring. Horizontal bow strokes grow the hole over 42% cumulative work surface width with 6% travel each side. Motion triggers a synthesized wood scrape that fades at rest. Release within half a second of green. Early releases retain progress. Overruns flash red and reset only that hole, losing the affected joint's bonus once.
- **Verification** All five updated carpentry Play Mode tests passed in an isolated Unity project, including stationary pauses, stroke progress, early release, overshoot and final scores. Manual sound and visual review pending. Before timed drilling, all four CarpentryTests passed in an isolated Unity 6 Play Mode run including cancellation and one-, two- and three-star repairs. Overall 10 of 11 passed. The previously failing 3D HarborLoopTests.PlayerSettlesOnTheGroundAtSpawn still failed its grounded assertion. Git diff whitespace check passed.
- **Follow-up** Manual visual review of the new late stages is pending. Offcuts are shaded. Cargo progression remains Sprint 4 work.

### Hide the rectangular hover frame on harbor minigames

- **Status:** Ready for this commit
- **Recorded at:** 2026-11-13T12:04:39+01:00
- **Work by:** Codex
- **Requested or approved by:** Project user requested removal of the rectangular hover frame while preserving the white artwork outlines and pointer, then authorized the handoff update, commit, and push.
- **Git author:** anthonymerhy
- **Git committer:** anthonymerhy
- **Git author date:** 2026-11-13T12:13:40+01:00
- **Changes:** `Harbor.uss` keeps harbor hotspot borders and backgrounds transparent on hover and focus. The clickable regions, artwork highlights, and pointer rules are preserved.
- **Verification:** Reviewed the stylesheet diff and hotspot handlers and ran `git diff --check`. Manual Game view verification remains open.

### Finalize the dyeing handoff

- **Status:** Ready for this commit
- **Recorded at:** 2026-11-13T11:34:39+01:00
- **Work by:** Codex
- **Requested or approved by:** Project user requested the drag-and-dip instructions, a handoff update, and a push.
- **Git author:** anthonymerhy
- **Git committer:** anthonymerhy
- **Git author date:** 2026-11-13T11:34:39+01:00
- **Changes:** Finalizes the handoff for `f969cbe`, pushed with Git author date 2026-11-13T11:34:12+01:00. The dye stall now shows a numbered mouse guide on entry and during the dip, with the guide shown again on retry. The same commit includes the enlarged cloak, clean vat artwork, timed scoring, gold stars, and trade-loop test changes.
- **Verification:** Two Unity Play Mode tests passed after the pull. A Harbor2D smoke test checked the opening guide, drag input, and all seven scoring bands. The trade-loop test verified cargo delivery. Manual Game view review of the new instructions remains open.

### Make the purple dye stall a timed cloak dip

- **Status:** Shipped in `f969cbe`
- **Recorded at:** 2026-11-13T11:19:33+01:00
- **Work by:** Codex
- **Requested or approved by:** Project user requested mouse dragging, a Phoenician-style cape, a seven-zone timing meter, retry on red, and lighter or darker purple depending on the lift time.
- **Git author:** anthonymerhy
- **Git committer:** anthonymerhy
- **Git author date:** 2026-11-13T11:34:12+01:00
- **Changes:** `DyeScreen.cs` and `Harbor.uss` add a mouse-draggable wool cloak, vat entry and lift detection, instructions, the timing meter, and seven results. The opening instructions use the clean vat backdrop with the enlarged cloak already visible beside the basket. Three illustrated stars show the current rating in gold and hold that rating on the result. A successful result still unlocks the existing purple cloth shipment. `HarborLoopTests.cs` covers a failed dip, a successful dip, and repeat play through the trade loop.
- **Decisions:** The five-second sweep uses a cosine easing curve with its highest speed in the center. Red, orange, yellow, and green use 24%, 14%, 9%, and 6% of the bar respectively on each applicable side. Lifting the cloak or releasing the mouse stops the meter. Reaching the end automatically fails the attempt. The cloak is a simple wool mantle inspired by the setting.
- **Artwork:** ImageGen edited the existing vat scene to replace the hand, sleeve, and wool swatch with matching wood grain. It also generated a separate transparent sprite of a plain wool shoulder cloak with broad folds and a small bronze clasp in the same 2D style. The two assets are `dye-vat.png` and `dye-cloak.png`.
- **Verification:** The Unity Play Mode trade loop passed, including a red result, a successful early lift, and cargo delivery. An isolated Harbor2D Play Mode smoke test used synthetic pointer events to pick up, dip, and lift the cloak and verified scores for all seven bands. A follow-up run passed both tests and checked the opening cloak layout and earned star states for every score. Manual Game view playtesting remains open.

### Add an optional Highlights toggle and tip to the letter puzzle

- **Status:** Ready for this commit
- **Recorded at:** 2026-11-13T12:09:03+02:00
- **Work by:** alyaafifi (Programmer B) with Claude Code (Claude Opus 5.5)
- **Requested or approved by:** alyaafifi asked to make the glossary highlights optional with a button at the top left, so players can choose the difficulty, and to show a tip pointing at the button and highlighting it at the end of the reading guide and facts. alyaafifi authorized the commit and push to `main`.
- **Git author:** alyaafifi
- **Git committer:** alyaafifi
- **Git author date:** 2026-11-13T12:09:03+02:00
- **Purpose:** Programmer A's glossary highlights (`fd8e41c`) make the letter puzzle easier. This lets players turn them off for a harder challenge and tells them the option exists.
- **Changes:**
  - `unity/Assets/Scripts/UI/LetterScreen.cs` (Programmer A's file):
    - **The toggle:** a **Highlights: On / Off** button (`letter-highlight-toggle`) at the top left, on by default. It sits on the screen rather than in `content`, so it stays active when `content` is disabled. Turning it off adds `letter-highlights-off` to the screen and updates the glossary note.
    - **The tip:** `ShowHighlightTip()` dims the screen, brings the button to the front with a pulsing border (class toggled every 550 ms), and shows a "Tip · Highlights" panel with a pointer arrow and **Got it**.
    - **When the tip shows:** after **Start decoding** on the facts popup, so after the opening guide and after every full replay of **Reading guide**. Opening **Alphabet facts** on its own doesn't show it.
  - `unity/Assets/UI/Harbor.uss` adds the toggle styles (gold when on, muted when off) and an off rule that removes the gold background and underline from `.letter-glossary-word`. It also adds the dimmed tip backdrop, the panel below the button, a rotated-square arrow, and the spotlight and pulse states.
  - `unity/Assets/Scripts/AssemblyInfo.cs` lets the play-mode test assembly use internal classes such as `LetterScreen`.
  - `unity/Assets/Tests/PlayMode/LetterHighlightTests.cs` adds two tests. The first checks that the tip appears only after the four guide pages and the facts, spotlights the button above the backdrop, and closes with Got it. The second checks that the toggle changes the label and screen class, and that the marks go from gold (alpha 1) to transparent and back, using the real `Harbor.uss`.
- **Decisions:**
  - Highlights default to on, so the puzzle plays as before unless the player chooses the harder mode.
  - The preference isn't saved between sessions, so the next player at a shared presentation machine starts with help on.
  - The glossary itself stays available when highlights are off; only the marks on the parchment are hidden.
  - The tip has no narration, because there's no generated clip for it. The subtitle text carries it.
  - The player can try the toggle while the tip is open.
- **Verification:**
  - Batch-mode tests with Unity 6000.6.8f1: edit-mode 24/24 and play-mode 7/7, including the two new tests.
  - The 2D story Windows build succeeded at 138.8 MB and launched with no errors in its player log.
  - The first run failed with exit code 198 ("No valid Unity Editor license found") because the Unity Hub sign-in had expired. It passed after alyaafifi signed in again.
  - Gaps: the placement over the background art and the strength of the pulse were reviewed by alyaafifi in the build, not on the presentation screen size.
- **Technical skills needed to continue this work:**
  - UI Toolkit: building elements in code, `EnableInClassList` and `ToggleInClassList`, `BringToFront`, `schedule.Execute().Every()`, `SetEnabled` and how it greys out child elements, and USS specificity, `rotate`, `scale` and transitions.
  - Game UX for optional difficulty settings and onboarding tips.
  - C# assembly visibility with `InternalsVisibleTo` and assembly definitions.
  - Unity Test Framework play-mode tests with a runtime `UIDocument` and `PanelSettings`, sending `NavigationSubmitEvent` to press buttons, and checking `resolvedStyle`.
  - Unity licensing for batch mode (Hub sign-in and Personal license).
- **Follow-up:**
  - Programmer A should review the change to `LetterScreen.cs`.
  - Optionally generate a narrator line for the tip with `tools/audio/harbor-cues.json`.
  - Check the button position and the tip on the presentation display.
  - Decide whether the tip should show on every full guide replay or only the first time.

### Keep the final parchment line above the English tiles

- **Status:** Pending
- **Recorded at:** 2026-11-13T10:59:12+01:00
- **Work by:** Codex
- **Requested or approved by:** Project user approved reducing tile padding and preventing the tile bank from covering the end of the parchment.
- **Git author:** Pending
- **Git committer:** Pending
- **Git author date:** Pending
- **Purpose:** Keep the final line's drop box reachable at the bottom of the letter.
- **Changes:** `LetterScreen.cs` updates the parchment's bottom inset when the English tile bank is laid out. `Harbor.uss` reduces vertical tile padding while keeping the text size.
- **Verification:** A Unity Play Mode smoke test checked the gap between panels and the final drop box after scrolling at 1366- and 800-unit widths. The test also completed the letter puzzle.
- **Follow-up:** Check the layout and mouse dragging in the Unity Game view.

### Add the student's hand-grab frame

- **Status:** Ready for this commit
- **Recorded at:** 2026-11-13T10:53:04+01:00
- **Work by:** Codex
- **Requested or approved by:** Project user requested the missing frame from the supplied storyboard and asked to match the student's clothing across the scene. The project user authorized the commit and push.
- **Git author:** anthonymerhy
- **Git committer:** anthonymerhy
- **Git author date:** 2026-11-13T10:53:04+01:00
- **Purpose:** Show the student actually taking the worker's hand before the standing crew shot.
- **Changes:** `HarborStory.cs` shows `hand-grab.jpg` after **Take his hand**, then **Continue** advances to the standing crew and resumes the dockworker's dialogue. The frame uses page 11 of the supplied storyboard as its base, with an ImageGen edit to match the student's dark navy sweatshirt and ribbed cuff from the bottle shot.
- **Verification:** Inspected the original page and the wardrobe edit. An isolated Unity Play Mode smoke test passed the transition from the offered hand to the hand grab and then the standing crew. Checked the working diff.

### Highlight glossary terms on the Phoenician letter

- **Status:** Ready for this commit
- **Recorded at:** 2026-11-13T10:48:21+01:00
- **Work by:** Codex
- **Requested or approved by:** Project user requested highlights for glossary terms in the letter minigame, requested exact glossary matches, and authorized the commit and push.
- **Git author:** anthonymerhy
- **Git committer:** anthonymerhy
- **Git author date:** 2026-11-13T10:48:21+01:00
- **Purpose:** Help players identify which words they can look up.
- **Changes:** `LetterScreen.cs` groups the right-to-left glyphs by word and highlights matches from the existing glossary, including the exact glossary stems in four prefixed forms. The attached letters stay visible outside the highlight. `Harbor.uss` gives matches a gold background and dark underline.
- **Verification:** The isolated Unity Play Mode test verified that every highlighted glyph sequence exactly matches a glossary entry and that the attached letter on the ship term sits outside the highlight. The test also completed the walkthrough and puzzle. Checked the working diff.
- **Follow-up:** Review highlight contrast and line wrapping in the Unity Game view.

### Generate the harbor voice-overs and fix stereo classroom effects

- **Status:** Ready for this commit
- **Recorded at:** 2026-11-12T15:49:43+02:00
- **Work by:** alyaafifi (Programmer B) with Claude Code (Claude Opus 5.5)
- **Requested or approved by:** alyaafifi asked to follow `HARBOR_VOICES.md` and fix the harbor voice-overs, generate them all with ElevenLabs, run the result, and commit and push to `main`.
- **Git author:** alyaafifi
- **Git committer:** alyaafifi
- **Git author date:** 2026-11-12T15:49:43+02:00
- **Purpose:** Replace the subtitle-only harbor dialogue and letter tutorial with real voices, as Programmer A asked in `HARBOR_VOICES.md`, and fix a playback bug in the classroom effects.
- **Changes:**
  - `tools/audio/harbor-cues.json` recasts all four voices with ElevenLabs **premade** voices, which the free API plan allows:
    - **Liam** (`TX3LPaxmHKxFdv7VOQHJ`, young and energetic) as the young worker;
    - **Callum** (`N2lVS1w4EtoT3dr4eOWO`, husky, middle-aged) as the dockworker;
    - **Chris** (`iP95p4xoKVk53GoZ742B`, down-to-earth) as the harbor worker;
    - **Brian** (`nPczCjzI2devNBz1zQrb`, deep and comforting) as the narrator.

    The text, models and voice settings are unchanged. The earlier Voice Library voices returned `HTTP 402 paid_plan_required`, and the dockworker ID had 19 characters, one short.
  - `unity/Assets/Resources/Audio/Harbor/` adds the ten speech clips with their `.meta` files, 24 kHz mono WAV in Git LFS: `young-worker` 2.9 s, `dockworker` 4.8 s, `foreman-aside` 2.6 s, `foreman-address` 5.9 s, `foreman-offer` 4.3 s, `guide-1` 9.1 s, `guide-2` 20.7 s, `guide-3` 12.3 s, `guide-4` 12.8 s, `guide-facts` 23.6 s. The existing `waves` and `birds` were left as they were.
  - `unity/Assets/Resources/Audio/Classroom/clock.wav`, `traffic.wav` and `yawn.wav` get corrected WAV headers: **24 kHz stereo**, where earlier versions had 24 kHz mono and then 48 kHz mono. The audio samples are unchanged. Sample-pair analysis showed interleaved stereo. The traffic's two channels differ, so as mono it played as hiss. The lengths are still exactly 10, 15 and 3 s. Programmer A's generator already detects stereo effects for future runs.
  - `unity/Assets/Editor/BuildScript.cs` adds **Tools ▸ Phoenician Journey ▸ Build Windows (2D story)** (`BuildWindowsStory`), which builds `Assets/Scenes/Harbor2D.unity` to `Builds/WindowsStory/APhoenicianJourney.exe`. `Build()` now takes an optional scene. The 3D `Build Windows` is unchanged.
  - `AUDIO_CUES.md`, `HARBOR_VOICES.md` and `SOURCES.md` name the generated cast, drop the note that harbor speech was unavailable, and record the stereo finding.
- **Decisions:**
  - Premade voices instead of Voice Library voices, so a free account can generate and regenerate every line. Each voice was matched to the direction in `HARBOR_VOICES.md`, and all four sound different from each other and from Alice, the teacher.
  - Fixed the classroom headers locally instead of regenerating, so no credits were spent.
  - Added a separate 2D build instead of switching the default build, so the 3D build stays available, as decided on 12 November.
- **Verification:**
  - Checked every clip's sample rate, length, peak and RMS.
  - The stereo diagnosis compared differences between left/right sample pairs and neighbouring frames, for all five effect files.
  - Batch-mode tests with Unity 6000.6.8f1: edit-mode 24/24 and play-mode 5/5.
  - The 2D story Windows build succeeded at 137.5 MB and launched in a window with no errors in its player log. alyaafifi played it.
  - Gaps: the mix wasn't fine-tuned against `HARBOR_VOICES.md`'s checks (aside clarity, the move to clear speech, ambience level) beyond the play-through.
- **Technical skills needed to continue this work:**
  - ElevenLabs voice types (premade, Voice Library and cloned) and which ones each plan can use through the API, plus listing voices and choosing settings.
  - PCM and WAV structure: channels, sample rate, byte rate, block align, interleaved stereo, and checking an audio file's format from its data.
  - Unity audio import, `AudioSource` mixing and low-pass filtering in `StoryAudio`.
  - Unity build pipeline: `BuildPlayerOptions`, scene lists, and `MenuItem` editor scripts.
  - Node.js for the generator, plus terminal environment variables for the API key.
- **Follow-up:**
  - Tune the aside volume (0.47) and low-pass (1800 Hz), and the wave and bird levels in `StoryAudio.cs`, after listening.
  - Decide whether `Harbor2D` should become the default build scene.
  - Delete the ElevenLabs API key that was exposed in a terminal on 12 November, and create a new one.
  - Record the ElevenLabs plan and attribution in `AUDIO_CUES.md` before the presentation.

### Document the harbor voice direction for Programmer B

- **Status:** Ready for this commit
- **Recorded at:** 2026-11-12T14:37:51+01:00
- **Work by:** Codex
- **Requested or approved by:** Project user requested a Programmer B voice brief based on the prior harbor and narrator direction, and authorized the commit and push.
- **Git author:** anthonymerhy
- **Git committer:** anthonymerhy
- **Git author date:** 2026-11-12T14:37:51+01:00
- **Purpose:** Give Programmer B the creative and technical details needed to produce shareable harbor dialogue and tutorial narration.
- **Changes:** `HARBOR_VOICES.md` documents the wake-up soundscape, three worker voices, aside-to-direct transition, original narrator, ten speech cues, generation and import workflow, and Unity listening checks.
- **Decisions:** Reuse the existing cue sheet, ambience loops, and runtime mixing. Try a single speech cue before generating the full set.
- **Verification:** Checked the brief against the runtime and cue sheet, verified all ten speech cue IDs and repository links, and checked the staged diff for whitespace.
- **Follow-up:** Programmer B can choose accessible voices, generate shareable speech, and verify the mix in Unity.

### Play the illustrated purple dye sequence from the Byblos stall

- **Status:** Ready for this commit
- **Recorded at:** 2026-11-12T14:35:48+01:00
- **Work by:** Codex
- **Requested or approved by:** Project user approved the five-step flow and asked to wire it to the harbor’s purple dye area. Project user authorized the commit and push.
- **Git author:** anthonymerhy
- **Git committer:** anthonymerhy
- **Git author date:** 2026-11-12T14:35:48+01:00
- **Purpose:** Let players learn the source and value of purple dye while helping the Byblos dyer test a prepared bath.
- **Changes:** The left hotspot in `HarborStory.cs` now covers the shell basket. `DyeScreen.cs` and `Harbor.uss` show a dyer’s card over five ImageGen frames in `Assets/Resources/Harbor2D`: murex, plain wool, selected wool, dipped wool, and purple reveal. The existing completion callback still unlocks the prepared cloth batch. The 3D harbor uses the same screen, and its trade-loop test now advances through the murex introduction.
- **Decisions:** Reuse the five reviewed frames and keep controls and dialogue in UI Toolkit. The dialogue places the player at a prepared bath and explains the source, labor, and value without staging a recipe. Preserve each texture’s proportions during import.
- **Verification:** In an isolated Unity 6000.6.8f1 copy, the 2D smoke test verified the basket hotspot bounds, cancellation and reopen, the artwork and control at each stage, and the cloth-ready banner. The 3D trade loop and station discovery passed. The 3D spawn grounding assertion varied at the uncapped batch frame rate while the player stayed at the same position. All four targeted tests passed in a temporary 60 fps simulation run.
- **Follow-up:** Review mouse input and the dialogue card in the Unity Game view.

### Prepare harbor ambience and letter narration

- **Status:** Ready for this commit
- **Recorded at:** 2026-11-12T14:35:21+01:00
- **Work by:** Codex
- **Requested or approved by:** Project user requested waves and birds, distinct harbor voices with quieter worker asides, and approved an original voice for the letter walkthrough. Project user authorized the commit and push.
- **Git author:** anthonymerhy
- **Git committer:** anthonymerhy
- **Git author date:** 2026-11-12T14:35:21+01:00
- **Purpose:** Make the transition into Byblos audible and narrate the first minigame.
- **Changes:** `StoryAudio.cs` adds wave and bird loops and separate clear and muffled voice playback. `HarborStory.cs` starts the ambience when the student begins opening his eyes and plays the worker cues. `LetterScreen.cs` starts and stops narration with its guide and facts pages. `tools/audio/harbor-cues.json` defines the twelve cues, and the cue sheet and source register document them.
- **Decisions:** Keep subtitles and use a local-clip workflow. The intended ElevenLabs cast is Sawyer for narration and Kaelen, Callum, and Wyatt for the three workers. Keep the wave and bird loops independent from voice playback.
- **Verification:** The isolated Unity Play Mode run passed the classroom audio and letter-flow tests. The harbor cue sheet parses as JSON and the generator passes Node's syntax check.
- **Follow-up:** Waves and birds generated successfully. Corrected their WAV headers to preserve stereo playback at the requested 16 and 21 seconds, and updated the generator to recognize that PCM layout. ElevenLabs rejected the first Voice Library request on the free API plan. With the project user’s approval, generated ten temporary speech clips locally with macOS voices (Eddy, Rocko, Daniel, Grandpa). Verified the WAV files and Unity metadata, and launched Harbor2D at its title screen. The temporary speech stays local under Apple’s system-voice usage terms. This commit includes the two ElevenLabs ambience WAVs, with attribution in the cue sheet. Generate shareable speech when suitable ElevenLabs access is available, then review the mix in Unity.

### Add ElevenLabs classroom audio to the 2D story

- **Status:** Ready for this commit
- **Recorded at:** 2026-11-12T14:09:02+02:00
- **Work by:** alyaafifi (Programmer B) with Claude Code (Claude Opus 5.5)
- **Requested or approved by:** alyaafifi asked for classroom audio from ElevenLabs: the teacher reading the script in a boring, monotone voice, a ticking clock, faint traffic outside, and the student's yawn before he falls asleep. alyaafifi authorized this commit and the push to the new `classroom-audio` branch.
- **Git author:** alyaafifi
- **Git committer:** alyaafifi
- **Git author date:** 2026-11-12T14:09:02+02:00
- **Purpose:** Make the boredom of the classroom audible, so falling asleep and waking in Byblos lands in the `Harbor2D` story.
- **Changes:**
  - `unity/Assets/Scripts/Audio/StoryAudio.cs` is a new component with four channels (voice, effects, clock loop, traffic loop), each with its own low-pass filter.
    - `StartClassroomAmbience()` starts both loops at a random point.
    - `PlayTeacher(cue)` replaces the current line.
    - `FallAsleep(seconds)` plays the yawn, then lowers the volume and sweeps the low-pass filter from 22 kHz to 400 Hz on the voice and loops, so the room sounds muffled.
    - `StopAll()` silences everything.
    - The mix is teacher 1.0, yawn 0.9, clock 0.35 and traffic 0.2.
    - Clips load from `Resources/Audio/Classroom/`. A missing clip is skipped with one log message, so the story still runs silently.
  - `unity/Assets/Scripts/UI/HarborStory.cs` (Programmer A's file) gets a few added calls and no changes to existing behaviour or text. It adds the `StoryAudio` component when enabled. The title and menu stop all audio. The "History class" card starts the ambience. The two teacher cards play `teacher-1` and `teacher-2`. "Your eyes close" calls `FallAsleep(2.9f)`, matching the existing 1.1 s + 1 s + 0.8 s eyelids and blackout. The one-line methods it touches became block bodies.
  - `unity/Assets/Resources/Audio/Classroom/` holds `teacher-1.wav` (10.4 s) and `teacher-2.wav` (9.8 s), 24 kHz mono, and `clock.wav` (10 s), `traffic.wav` (15 s) and `yawn.wav` (3 s), 48 kHz mono. They are stored in Git LFS.
  - `tools/audio/classroom-cues.json` holds the exact spoken text, which matches `HarborStory.cs`, and the effect prompts, durations, loudness targets and output formats. The teacher voice is Alice (`Xb7hH8MSUJpSbSDYk0k2`, British, middle-aged educator) with stability 0.95, style 0, speed 0.85 and no speaker boost, for a flat, slow delivery.
  - `tools/audio/generate-elevenlabs.mjs` is a dependency-free Node script with `--list-voices`, generation from a cue file, `--only` and `--force`. It skips existing clips to save credits, wraps PCM in WAV, normalizes effects, and reads the key only from `ELEVENLABS_API_KEY`.
  - `AUDIO_CUES.md` is the cue sheet: what plays when, voice and mix settings, regeneration steps, and the license note. `SOURCES.md` now registers the ElevenLabs audio.
  - Tests: `Tests/EditMode/ClassroomAudioClipTests.cs` checks that every cue has a loadable clip of the requested length. `Tests/PlayMode/StoryAudioTests.cs` checks that the ambience and teacher play, that a new line replaces the old one, that falling asleep ends in silence, and that `StopAll()` works.
  - `unity/ProjectSettings/PackageManagerSettings.asset` is a project settings file Unity created; it was untracked.
- **Decisions:**
  - Generated once and committed, so the game never calls ElevenLabs and ships no key.
  - WAV instead of MP3, so the loops have no encoder gap at the loop point.
  - The sound effects come back at 48 kHz even when 24 kHz is requested. The first files had a 24 kHz header and would have played at half speed and an octave too low. The headers were corrected locally and the clock (peak 0.04) was normalized. The generator now requests 48 kHz for effects and normalizes them, with no extra credits spent.
  - The audio sits in its own component, so Programmer A's story script only gains one-line cue calls.
  - Programmer A's two new commits on `main` (`efd41ce` and `829b345`) were merged in before committing. They don't touch the classroom or the sleep timing.
- **Verification:**
  - Checked the generated files: durations, peaks, and the clock's tick spacing, which confirmed 48 kHz.
  - Batch-mode compile on Windows 11 with Unity 6000.6.8f1 had no errors or warnings.
  - Edit-mode tests passed 24/24 and play-mode tests passed 5/5.
  - The tests ran before Programmer A's two latest commits were merged. Those commits change other parts of `HarborStory.cs`, so they don't overlap; I didn't recompile after the merge because Unity was open in the editor.
  - Gaps: alyaafifi hasn't yet listened in the Game view for mix, voice and timing.
- **Technical skills needed to continue this work:**
  - The ElevenLabs API: text to speech with voice IDs, models and voice settings; sound generation with duration, prompt influence and loop; and output formats and sample rates.
  - Digital audio basics: PCM, WAV headers, sample rates, peak and RMS levels, normalization, and loop points.
  - Unity audio: `AudioSource` (loop, `PlayOneShot`, volume, time), `AudioLowPassFilter`, `Resources.Load<AudioClip>`, and import settings.
  - C# coroutines and fades with `Time.unscaledDeltaTime`, plus component lifecycle (`Awake`, `OnDisable`, lazy setup).
  - Node.js scripting with `fetch`, Buffers and environment variables, and handling secrets safely.
  - Unity Test Framework edit-mode and play-mode tests.
- **Follow-up:**
  - Listen in Unity: `Harbor2D` ▸ Play ▸ Begin ▸ Start story. Tune the volumes in `StoryAudio.cs`, or regenerate a line with `--only <cue> --force`.
  - Record the ElevenLabs plan and attribution terms in `AUDIO_CUES.md`.
  - The API key used for generation was exposed in a terminal session. Delete it in ElevenLabs and create a new one for future runs.
  - If Programmer A changes the teacher's text in `HarborStory.cs`, update `tools/audio/classroom-cues.json` and regenerate that line.
  - Merge `classroom-audio` into `main` after review.

### Add translation instructions and a project source register

- **Status:** Ready for this commit
- **Recorded at:** 2026-11-12T13:06:46+01:00
- **Work by:** Codex
- **Requested or approved by:** Project user requested an instruction popup, alphabet facts, and a structured source register for the repository. The project user authorized the commit and push.
- **Git author:** anthonymerhy
- **Git committer:** anthonymerhy
- **Git author date:** 2026-11-12T13:06:46+01:00
- **Purpose:** Teach players how to read the letter and use the reference tools, share alphabet facts, and give contributors one place to find project references.
- **Changes:** `LetterScreen.cs` and `Harbor.uss` add a four-step guide highlighting the parchment, alphabet key, word references, and English tile bank. The guide decodes GBL into Byblos and demonstrates the first English match. It ends with three alphabet facts before play. The reference panel can reopen the guide and facts. `SOURCES.md` records alphabet, letter, harbor, craft, cargo, art, and setup sources with their uses and limits. The README and letter notes link to the register.
- **Decisions:** Disable puzzle interaction while a popup is open and focus its action button. Use a worked example from the first line to distinguish identifying letters from translating a word.
- **Verification:** An isolated Unity Play Mode smoke test verified guide navigation, highlights, glossary expansion, facts before play, completing the puzzle with keyboard input, reopening the facts, and proceeding to the harbor. Checked source coverage against the existing historical documents and verified repository links.
- **Follow-up:** Check popup layout with the mouse in the Unity Game view.

### Restore the helping-hand storyboard frame

- **Status:** Ready for this commit
- **Recorded at:** 2026-11-12T13:06:46+01:00
- **Work by:** Codex
- **Requested or approved by:** Project user requested the reaching-hand shot between the workers leaning over the student and standing upright, then approved an ImageGen reconstruction to replace the blurry preview. The project user authorized the commit and push.
- **Git author:** anthonymerhy
- **Git committer:** anthonymerhy
- **Git author date:** 2026-11-12T13:06:46+01:00
- **Purpose:** Show how the student gets to his feet before the standing crew shot.
- **Changes:** `HarborStory.cs` inserts a **Take his hand** beat between the young worker’s question and the dockworker’s reply. `helping-hand.jpg` is a 1672 × 940 reconstruction of the shot from page 7 of the supplied storyboard.
- **Decisions:** Use the sharp wake-up shot as the base and the original storyboard preview as a pose reference. Keep the established crew, viewpoint, and harbor lighting.
- **Verification:** Visually checked the reconstructed image and confirmed its dimensions. A Unity Play Mode smoke test imported the replacement and advanced from the young worker’s question to the helping-hand texture and then to the standing crew texture. Checked the working diff.
- **Follow-up:** Review the shot alongside the surrounding frames in the Unity Game view.

### Add the Phoenician letter translation minigame

- **Status:** Ready for this commit
- **Recorded at:** 2026-11-12T12:17:49+01:00
- **Work by:** Codex
- **Requested or approved by:** Project user requested a drag-and-drop English translation with a Phoenician alphabet reference, approved using a sourced draft, and limited implementation to the letter minigame. The project user authorized the commit and push.
- **Git author:** anthonymerhy
- **Git committer:** anthonymerhy
- **Git author date:** 2026-11-12T12:17:49+01:00
- **Purpose:** Make decoding the bottle's letter the first minigame in the illustrated story.
- **Changes:** `HarborStory.cs` opens `LetterScreen.cs` after unsealing the bottle. The new screen displays right-to-left Phoenician, an alphabet key and cargo glossary, and English tiles matched to all eight lines. It supports drag-and-drop and tile-then-line selection. Added illustrated bottle and letter frames with modern sweatshirt cuffs, the licensed Phoenician font, and `LETTER_TRANSLATION.md` with sources.
- **Decisions:** Require the complete translation before revealing the harbor. Use the agreed cloth and cedar order in the letter. Cargo integration is a separate change, so the current cargo interface continues to use its existing cloth and wine order.
- **Verification:** Unity compiled the scripts. A Play Mode smoke test in an isolated project copy verified the artwork and font imports, rejected a wrong match, completed all eight lines with keyboard events, and opened the harbor.
- **Follow-up:** Review the reconstructed wording with a Phoenician specialist, try mouse dragging and check the visual layout in the Unity Game view, and connect the cedar order to cargo when requested.

### Refine the classroom and wake-up transition

- **Status:** Ready for this commit
- **Recorded at:** 2026-11-12T11:44:46+01:00
- **Work by:** Codex
- **Requested or approved by:** Project user requested matching teacher shots and slower sleep and wake beats, and approved fading blurred frames into the sharp originals. The project user authorized the commit and push.
- **Git author:** anthonymerhy
- **Git committer:** anthonymerhy
- **Git author date:** 2026-11-12T11:44:46+01:00
- **Purpose:** Keep the teacher composition consistent and show the student's vision coming into focus in Byblos.
- **Changes:** `HarborStory.cs` uses the second teacher shot for both dialogue beats, extends the sleep and wake sequence from 3.3 to 5.4 seconds, and fades a downsampled copy of each wake-up shot over the original. The wake-up phase lasts 2.5 seconds after the blackout.
- **Decisions:** Use the existing artwork at every step. Generate the blurred copies at runtime and release them when each shot ends or the scene is disabled. Preserve all dialogue and button text.
- **Verification:** Unity recompiled and reloaded the project assembly after the blur implementation. Checked the dialogue and button strings against the previous version. Checked the final timing values and working diff.
- **Follow-up:** Play through the transition in the Unity Game view to judge the timing and strength of the blur.

### Add the illustrated 2D harbor story prototype

- **Status:** Ready for this commit
- **Recorded at:** 2026-11-12T11:14:20+01:00
- **Work by:** Codex
- **Requested or approved by:** Project user requested a first 2D implementation from the designer’s storyboard and authorized the commit and push.
- **Git author:** anthonymerhy
- **Git committer:** anthonymerhy
- **Git author date:** 2026-11-12T11:14:20+01:00
- **Purpose:** Play the storyboard opening and the existing trade loop from an illustrated harbor in Unity.
- **Changes:** `Assets/Scenes/Harbor2D.unity` adds a separate playable scene. `HarborStory.cs` implements title, classroom, blink, wake-up, bottle and order, then offers purple dye on the left, cedar carpentry on the right, and loading and trade routes at the ship. The scene reuses `DyeScreen`, `CargoScreen`, and one session-local trade state. Added setup and play instructions to `README.md` and scene styles to `Harbor.uss`. The frames in `Assets/Resources/Harbor2D` come from the supplied storyboard PDF and JPG, including the occupied classroom, teacher cutout and menu panel. The bottle and pointer icons are from the supplied icons PDF.
- **Decisions:** Keep students visible in all classroom shots and hold the two closing-eyelid frames for 950 and 850 ms before a 650 ms blackout. The teacher rambles about Phoenician history before the student dreams of life in Byblos. The harbor workers wonder who the newcomer is, then ask him to pick a trade. Use temporary dialogue and button-based plank fitting. The ship provides the order and route descriptions from the existing cargo data. Keep the existing build target while the 2D prototype is reviewed. Add a scene-local EventSystem and Input System UI module for mouse input.
- **Verification:** Unity compiled the revised scene and imported the supplied crew frame. In Play mode, clicked through the title and menu and confirmed that seated students remain visible behind the teacher during her lecture. Checked the revised asset references, station assignments, and working diff.
- **Follow-up:** Play through the slower eyelid transition and revised harbor dialogue, then continue to a successful shipment. Replace annotated storyboard close-ups and confirm dialogue before presentation. Confirm the default build scene and any remaining settings icons separately.

### Build the Unity purple-dye minigame

- **Status:** Ready for this commit
- **Recorded at:** 2026-11-12T11:14:04+01:00
- **Work by:** Codex
- **Requested or approved by:** Project user approved implementing the select, dip and lift interaction and treating the swatch as a sample that unlocks a prepared cloth batch. Project user authorized the commit and push.
- **Git author:** anthonymerhy
- **Git committer:** anthonymerhy
- **Git author date:** 2026-11-12T11:14:04+01:00
- **Purpose:** Replace the Unity dye stall's mock result with a playable Sprint 2 interaction.
- **Changes:** `DyeScreen.cs` and `Harbor.uss` provide the UI Toolkit screen and swatch reveal. `HarborGame.cs` opens the screen at the dye stall, pauses movement, and sends the completed result to the shared trade state. Updated the Unity instructions and extended the existing Harbor play-mode test for cancellation and repeat completion.
- **Decisions:** Reuse the existing harbor UI document and four-bundle trade-state setting. Return to the harbor after showing the finished swatch. Closing before the swatch is lifted does not unlock cargo.
- **Verification:** Unity 6000.6.8f1 compiled on Apple Silicon macOS. Passed 23 EditMode and 3 PlayMode tests, including early exit, replay, and shipment in the harbor loop. Checked the working diff for whitespace.
- **Follow-up:** Play through dye and cargo interactively on the Mac. Check keyboard and mouse focus, the swatch reveal, and movement after closing the screen.

### Port the harbor and cargo loop to Unity

- **Status:** Ready for this commit
- **Recorded at:** 2026-11-11T16:14:02+02:00
- **Work by:** alyaafifi (Programmer B) with Claude Code (Claude Opus 5.5)
- **Requested or approved by:** alyaafifi decided to move the prototype from Babylon.js to Unity, asked for `UNITY_MIGRATION.md` so Programmer A is up to date, and authorized the commit and push after the project compiled and its tests passed.
- **Git author:** alyaafifi
- **Git committer:** alyaafifi
- **Git author date:** 2026-11-11T16:14:02+02:00
- **Purpose:** Switch the game engine to Unity, keep everything Sprint 1 and Sprint 2 delivered, and give Programmer A a clear path to set up and continue in Unity.
- **Changes:**
  - `unity/` is a new Unity 6.6 (6000.6.8f1) project. Its packages are glTFast 6.21.0, Input System 1.20.1, Test Framework 1.8.0, uGUI, and the IDE integrations. The project uses the Input System only (`activeInputHandler: 1`), and analytics and performance reporting are off.
  - `Assets/Scripts/Trade/` (`TradeCatalog.cs`, `Shipment.cs`, `TradeState.cs`) is a line-by-line C# port of the goods, destinations, hold positions, sample order, `Check()` rules, dockworker messages, and the dye-to-cargo contract. `TradeState.Shared` resets when play starts.
  - `Assets/Scripts/Landing/` holds `LandingNaming.cs`, the unchanged Blender convention (`COL_`, `NOCOL_`/`water`, `SPAWN`, `cargo`/`dye`/`scribe`), and `Station.cs`, a footprint component with a cached bounds and a reach of 1.5 m.
  - `Assets/Scripts/Player/FirstPersonWalker.cs` is first-person movement on a `CharacterController`, using the prototype's values: 1.7 m body, 1.6 m eye, 0.35 m step, 40° slope limit, 2.2 and 5 m/s, wading limit at −0.5 m, and respawn below −10 m. You look around with the cursor captured, or by dragging. `SetMovementEnabled()` pauses movement and frees the cursor.
  - `Assets/Scripts/UI/CargoScreen.cs` and `Assets/UI/Harbor.uss` rebuild the cargo screen in UI Toolkit: the letter with the flagged line, goods cards, the stern and amidships hold diagram, dockworker feedback, the sent summary, and the evidence note. Its public actions double as test hooks. `HarborTheme.tss` imports the default runtime theme.
  - `Assets/Scripts/HarborGame.cs` runs the HUD, station prompts, E and R keys, and station actions. The dye mock runs in the editor, in development builds, or with `mockDye` in the URL.
  - `Assets/Editor/HarborSceneBuilder.cs` (**Tools ▸ Phoenician Journey ▸ Rebuild Harbor Scene**) generates `Assets/Scenes/Harbor.unity` from `Assets/Art/harbor-landing.glb`, a Git LFS copy of the Sprint 1 browser export. It adds mesh colliders by name, hides `COL_` meshes, adds stations, places the player at `SPAWN` facing the cargo station, and sets up lighting and UI. It also sets the build scene list and baked collision meshes.
  - `Assets/Editor/BuildScript.cs` adds **Build Windows** (Mono, `Builds/Windows/APhoenicianJourney.exe`) and **Build Web** (Gzip with decompression fallback).
  - `Assets/Tests/` has 23 edit-mode tests (the 12 ported trade tests plus dockworker wording and naming) and 3 play-mode tests: grounded at spawn, stations found, and the full loop.
  - `unity/.gitignore` excludes `Library`, `Temp`, `Logs`, `UserSettings`, `Builds`, and IDE files. The root `.gitattributes` adds Unity Smart Merge for `.unity`, `.prefab`, and `.asset` files, and Git LFS for new binary art, audio, and fonts. Files committed earlier are unchanged.
  - `UNITY_MIGRATION.md` covers status, machine setup (Unity version, Git LFS, Smart Merge), layout, the Blender-to-Unity workflow, the dye minigame contract in C#, file ownership, run, test and build steps, a mapping from each prototype file to its Unity replacement, technical choices, and open items. `TECHNICAL_DECISIONS.md` and `README.md` now describe Unity as the current stack, with the Babylon.js prototype being retired.
- **Decisions:**
  - Unity 6.6 instead of 6.3 LTS, because 6.6 was already downloaded and the code uses nothing that differs between them. All teammates must use 6000.6.8f1.
  - A Windows build instead of a web build, because this machine had too little disk space for Web Build Support (5.6 GB). The web build stays available in the build script.
  - The harbor scene is generated, not hand-edited, so a new Blender export only needs a rebuild and nobody merges scene files.
  - The built-in render pipeline and the Mono backend keep the setup small.
  - Removed Unity's default extras: Analytics, In-App Purchasing, Version Control, Multiplayer Center, XR legacy input, 2D Sprite/Tilemap, AI Navigation, and Timeline, along with the purchasing leftover `Assets/Resources/BillingMode.json`.
  - The Babylon.js code stays in this commit, so the old build still runs until Programmer A has moved over.
- **Verification:**
  - Batch-mode compile on Windows 11 with Unity 6000.6.8f1 had no errors or warnings, after fixing two Unity 6.6 deprecations.
  - Rebuilding the scene reported 7 solid meshes, 0 hidden colliders, 1 mesh without collision, and 3 stations, with the spawn at (0.00, 2.40, −17.00) facing 351°.
  - Edit-mode tests passed 23/23 and play-mode tests passed 3/3, both before and after removing the default packages. One test failed at first because NUnit's `Has.Count` doesn't work on arrays; I fixed it.
  - The Windows build succeeded at 95.4 MB, after retrying an internal build-system error caused by a leftover backend process. The built `.exe` ran for 15 seconds with no errors in its player log.
  - Gaps: I didn't play by hand with keyboard and mouse, so the look sensitivity, walking feel and cargo-screen layout are only checked by code and the log. The web build and macOS weren't tested.
- **Technical skills needed to continue this work:**
  - Unity: the editor, Unity Hub version management, scenes and GameObjects, components and `MonoBehaviour` lifecycle, the Inspector, prefabs, packages and `manifest.json`, assembly definitions, Player settings, and building for Windows and Web.
  - C#: classes and enums, nullable value types, events, LINQ, collections, and `readonly` and `const`.
  - Unity physics and movement: `CharacterController` (step offset, slope limit, `Move`), `MeshCollider`, bounds, and frame-rate-independent movement with `Time.deltaTime`.
  - Unity Input System: `Keyboard.current` and `Mouse.current`, cursor lock, and active input handling.
  - UI Toolkit: `UIDocument`, `PanelSettings`, theme style sheets, building VisualElements in code, USS styling (flexbox, with no CSS grid), focus, and `SetEnabled`.
  - glTF and Blender: glTFast import, node naming, metres and Y-up, and re-exporting `.glb`.
  - Editor scripting: `MenuItem`, `EditorSceneManager`, `AssetDatabase`, `PrefabUtility`, `BuildPipeline`, and batch-mode `-executeMethod`.
  - Testing: the Unity Test Framework (NUnit, edit-mode and play-mode, `UnityTest` coroutines) and command-line `-runTests` with XML results.
  - Git for Unity: `.meta` files, `.gitignore`, Git LFS, Unity Smart Merge, and file ownership to avoid scene conflicts.
- **Follow-up:**
  - Programmer A sets up Unity 6000.6.8f1, Git LFS, and Smart Merge (see `UNITY_MIGRATION.md`), opens `unity/`, and builds the dye minigame against `TradeState.Shared.CompleteDyeTask()`.
  - Play-test by hand in the editor and tune the look sensitivity.
  - Confirm the presentation device's operating system.
  - Remove the Babylon.js code and Docker setup in a later commit, once both programmers work in Unity.
  - Confirm the cloth batch size, routes, and stowage from `CARGO_RESEARCH.md`.
  - Disk space on this machine is low, at about 1.7 GB free.

### Add the Sprint 2 shipping order and cargo loop

- **Status:** Ready for this commit
- **Recorded at:** 2026-11-11T13:31:35+02:00
- **Work by:** alyaafifi (Programmer B, Sprint 2 shipping order and cargo track) with Claude Code (Claude Opus 5.5)
- **Requested or approved by:** alyaafifi requested the Programmer B part of `SPRINT_2.md` and this handoff entry, and authorized the commit and push.
- **Git author:** alyaafifi
- **Git committer:** alyaafifi
- **Git author date:** 2026-11-11T13:31:35+02:00
- **Purpose:** Deliver the Programmer B track of Sprint 2. This covers sourced routes and stowage for purple cloth and wine, a sample order with two goods and two destinations, and a cargo screen. On that screen the player sets the quantity and destination for each good and assigns its place in the hold, and the dockworker points to the letter line to fix.
- **Changes:**
  - `CARGO_RESEARCH.md` is the product table for review with Programmer A. For each good it gives the proposed route and destination, the stowage position, sources and dates, and whether the evidence establishes the fact, provides a regional comparison, or is reconstructed. It also explains the hold layout and records limits and open questions.
    - Purple cloth goes to Kition (Cyprus) and is stowed in the dry locker at the stern. Sources: RINAP 1 Tiglath-pileser III 32 (Byblos tribute with multicoloured garments and purple wool), Livius on Kition (Tyrian resettlement in the second half of the 9th c. BCE), and Mazarrón 2 (esparto pannier and filler).
    - Wine goes to Egypt (Nile Delta) and is stowed in the jar bay amidships. Sources: the Ashkelon wrecks, *AJA* 2002 (wine "destined for either Egypt or Carthage"), with WHOI and OXREP, plus Mazarrón 2 (filler and esparto rope).
  - `src/trade/catalog.ts` defines the goods, destinations with route text, and the two hold positions.
  - `src/trade/shipment.ts` holds the sample order, with quantity, destination, and stowage on each line. `checkShipment()` returns the first problem on each line, in letter order: availability, then quantity, destination, and stowage. It marks whether a value is missing or wrong.
  - `src/trade/tradeState.ts` is the shared trade state and the dye-to-cargo contract. `completeDyeTask()` unlocks a prepared batch of 4 cloth bundles exactly once. An unfinished attempt leaves the cloth unavailable, and repeating a completed attempt doesn't duplicate cargo. Six wine jars are staged. `markShipmentSent()` records the shipment once.
  - `src/trade/cargoScreen.ts` is the 2D cargo dialog. It shows the letter, a card per good (stock, quantity stepper, destination choice, stowage status), and a ship diagram with stern, dry locker, jar bay and bow. You click a good, then a hold position, to place it. The dockworker message highlights the letter line to fix. A sent screen shows the routes and an evidence note. The dialog uses buttons, ARIA roles and labels, keyboard focus, and Esc to close.
  - `src/landing/stations.ts` finds station footprints by mesh name (`cargo`, `dye`, `scribe`) in both the Blender export and the placeholders, and finds the closest station within 1.5 m of the player's feet. `Landing` now exposes `stations`.
  - `src/main.ts` adds an E-key prompt and actions for stations. The cargo station opens the cargo screen. The dye stall gives a mock dye result in development builds or with `?mockDye`, until Programmer A's minigame replaces that entry. Station keys are ignored while the screen is open, and `tradeState` is exposed in development.
  - `src/player/walkController.ts` adds `setEnabled()` to pause walking and mouse look and release pointer lock while the screen is open. Pointer lock failures are now ignored.
  - `index.html`, `src/style.css`, and `src/ui/hud.ts` add the prompt element, the cargo screen styles, and E in the controls help.
  - `tests/trade.test.mjs` and `package.json` (`npm test`, using Node's built-in test runner on the type-stripped trade modules) add 12 tests for the order rules and the dye contract.
  - `README.md` documents the trade loop, station naming, the mock, and the tests.
- **Decisions:**
  - Stowage and destination are specified in the plain-language letter, so each wrong choice traces back to one line. The dockworker reports one problem at a time and names the line without giving the answer.
  - Proposed kickoff contract: one completed swatch unlocks a prepared batch. This avoids repeating the dye task for each bundle. Programmer A still needs to confirm it.
  - The destination is "Egypt (Nile Delta)" and not a named harbour, because no source here names the Delta port.
  - The trade logic stays free of DOM and Babylon.js so it can be tested without a browser or build step.
  - Clicking a good always selects it and never toggles it off. An earlier version auto-selected the flagged good, so the player's next click deselected it and the hold click did nothing.
- **Verification:**
  - `npm run typecheck` and `npm run build` passed. Vite still shows the existing bundle size warning. `npm test` passed 12 of 12 tests.
  - In the Claude desktop browser pane, against the dev server with Programmer A's `harbor-landing.glb`, I walked from the spawn to the cargo footprint and saw the "Press E to load the ship" prompt.
    - With no dye result, sending the shipment flagged line 1 with the dye stall message.
    - At the dye stall, the mock unlocked 4 bundles. Pressing E again did not add more.
    - Wrong quantity, missing or wrong destination, and missing or wrong stowage each flagged the correct line. The wine stepper stopped at 6.
    - The correct shipment showed the sent screen. Reopening the screen showed the sent state, and Esc closed it.
    - W did not move the player while the screen was open, and walking resumed after closing.
    - Fixed a horizontal overflow at about 680 px wide caused by panel padding.
  - Gaps: tested with local Node 22.19 and the running dev server, not the presentation container. Not tested with a screen reader or on a touch device. The full text of the Ashkelon article was not available, only its abstract.
- **Technical skills needed to continue this work:**
  - Historical research method: telling primary sources (Assyrian royal inscriptions in RINAP/ORACC, excavation reports, museum records) from secondary summaries; dating sources; labelling claims as established, regional comparison, or reconstruction; and citing them accessibly.
  - TypeScript with strict typing: union types, `Record` maps, readonly data, and erasable-only syntax so Node can strip the types for tests.
  - Building UI with the DOM API without a framework: creating elements, event handling, re-rendering while keeping focus, and dialog accessibility (ARIA roles, `aria-pressed` and `aria-checked`, focus management, Esc to close).
  - CSS layout: Grid and Flexbox, `box-sizing`, responsive breakpoints, and custom properties.
  - Babylon.js: reading mesh names and world bounding boxes from a glTF `AssetContainer`, render-loop observers, and pausing camera input with `attachControl` and `detachControl`.
  - Game state design: a small observable store, idempotent state changes, and an explicit contract between minigames.
  - Testing: `node:test` and `node:assert`, testing pure functions, and browser checks driven by scripted key events.
  - Git and the handoff workflow, plus coordinating interface contracts with another programmer.
- **Follow-up:**
  - Review `CARGO_RESEARCH.md` with Programmer A, and confirm both routes, both stowage positions, and the batch size of 4.
  - Programmer A replaces the `dye` entry in `stationActions` in `src/main.ts` with the minigame launcher and calls `tradeState.completeDyeTask()` on success.
  - Read the full Ashkelon article before modelling the 3D hold.
  - Later sprints: letter delivery timing, the Phoenician sign exercise, a packing grid, and touch controls.

### Document the Sprint 2 trade loop and harbor art brief

- **Status:** Ready for this commit
- **Recorded at:** 2026-11-11T12:13:30+01:00
- **Work by:** Codex
- **Requested or approved by:** Project user requested the sourced art brief, the Sprint 2 plan, and the commit and push.
- **Git author:** anthonymerhy
- **Git committer:** anthonymerhy
- **Git author date:** 2026-11-11T12:13:30+01:00
- **Purpose:** Let both programmers start the trade loop in parallel while the 3D designer extends the bay.
- **Changes:** `SPRINT_2.md` assigns the purple-dye minigame to Programmer A and route and stowage research and cargo interactions to Programmer B. It links to `HARBOR_ART_BRIEF.md`, which documents the Byblos evidence, landscape build order, recommended visual style, asset references, and Blender-to-browser handoff.
- **Decisions:** Use one sample order with two goods and two destination choices. Give each product a route entry and a designated place aboard with a simple click target. The art brief recommends a sandy working landing and grounded low-poly art, and identifies documented features, regional comparisons, and design choices.
- **Verification:** Checked both documents' local links, reviewed the sprint plan against the game vision and technical decisions, and checked the staged scope and whitespace. This commit contains documentation.
- **Follow-up:** Complete the joint Sprint 1 walk-through, agree on the dye-to-cargo handoff, and review the route and stowage evidence before finalizing the sample order.

### Add the Sprint 1 harbor blockout and browser asset

- **Status:** Ready for this commit
- **Recorded at:** 2026-11-11T11:38:14+01:00
- **Work by:** Codex
- **Requested or approved by:** Project user, acting as Programmer A, approved the starter scene and asked to record, commit, and push the combined preview.
- **Git author:** anthonymerhy
- **Git committer:** anthonymerhy
- **Git author date:** 2026-11-11T11:38:14+01:00
- **Purpose:** Give both programmers an editable Blender landing and make it load by default in the existing Babylon.js walk-through.
- **Changes:** `art/sprint-1/harbor-landing.blend` is the editable scene and `art/sprint-1/harbor-landing.glb` is its direct export. The blockout contains the shore and ramp, sandstone shoulder, water, boat, three station proxies, a 1.7 m scale reference, and a spawn reference. `public/assets/harbor-landing.glb` is the browser-ready copy served at the loader's default URL.
- **Decisions:** The Blender scene uses metres and opens in perspective with its waterline at Z = 0. The browser copy renames the spawn reference to `SPAWN` and rotates the export 90° around glTF Y so the camera faces the landing and sea along Babylon +Z. The browser starts at (0, 2.4, -17) in metres. The source and direct export retain their original orientation.
- **Verification:** Reopened the scene in Blender, reimported the direct GLB, and checked its scale and waterline in Babylon.js. The local browser loaded the browser-ready GLB and reported the expected `SPAWN` and 2.4 m ground height. `npm run build` passed with the existing chunk-size warning, and the production output contains a byte-for-byte copy of the browser asset.
- **Follow-up:** Both programmers still need to walk the route together and confirm ramp, collision, and station spacing. After Blender edits, regenerate the browser copy with the same orientation and spawn convention. The direct export alone uses different axes and a different spawn name.

### Add the Babylon.js landing walk-through and glTF import

- **Status:** Ready for this commit
- **Recorded at:** 2026-11-11T12:28:44+02:00
- **Work by:** alyaafifi (Programmer B, Sprint 1 Babylon.js track) with Claude Code (Claude Opus 5.5)
- **Requested or approved by:** alyaafifi requested the Programmer B part of `SPRINT_1.md` and this handoff entry, and authorized the commit and push.
- **Git author:** alyaafifi
- **Git committer:** alyaafifi
- **Git author date:** 2026-11-11T12:30:18+02:00
- **Purpose:** Deliver the Programmer B track of Sprint 1, a browser scene that both programmers can walk and that loads the Blender `.glb` in place of placeholder primitives.
- **Changes:**
  - `src/landing/config.ts` holds the shared landing settings to confirm at kickoff: the default asset path (`public/assets/harbor-landing.glb`), the spawn at Babylon `(0, 5, -36)` looking toward +Z (the sea), a 1.7 m body, 1.6 m eye height, walking at 2.2 m/s and running at 5 m/s, gravity, a 0.35 m step height, a 40° slope limit, a wading limit at Y = −0.5 m, and respawn below Y = −10 m. It also defines the mesh naming convention.
  - `src/landing/placeholderLanding.ts` builds the primitive stand-in for the landing. A height-profiled ground mesh forms the upper approach (Y = 5), a raised landward slope of about 12.5°, a flat dry cargo area (Y = 1), and a sandy ramp of about 8.5° into the water. The scene also has a translucent water plane at Y = 0, a boat proxy, a 1.7 m human reference, and footprints for the dye stall, scribe's table, and cargo station. The route between the footprints is wider than 3 m.
  - `src/landing/gltfLanding.ts` fetches a `.glb` with `cache: "no-store"` and checks the binary glTF header, because the Vite dev server answers missing files with `index.html`. It loads the asset into an `AssetContainer`, applies the naming convention, and reads an optional `SPAWN` node. Disposing the container removes the landing cleanly when you swap.
  - `src/landing/landing.ts` defines the shared `Landing` interface, the naming-convention roles, and the world-bounds calculation.
  - `src/player/walkController.ts` handles first-person walking. A `UniversalCamera` keeps only its mouse input, using pointer lock on click or dragging. An invisible body mesh moves with `moveWithCollisions`. Its ellipsoid starts at step height above the feet, so it collides only with walls and obstacles. A downward ray sets the feet height every frame, which handles stepping, snapping to slopes, blocking steep climbs and deep water, falling under gravity, and landing. Movement uses metres per second and is independent of frame rate.
  - `src/ui/hud.ts` is a debug overlay showing the loaded landing, its size and height range, the spawn source, the feet position in Babylon and Blender coordinates, the ground height, speed, FPS, and the controls.
  - `src/main.ts` sets up the scene. It is right-handed and Y-up, has sky and sun lights, and registers the glTF loaders on demand. On startup it loads the export and falls back to the placeholders if no export exists. It adds the keys R (respawn), L (reload export), and P (placeholders), drag-and-drop for `.glb` files, and the URL parameters `?asset=` and `?placeholder`. A 1.7 m scale marker sits beside the spawn. A `ResizeObserver` keeps the canvas size in sync. During development, the scene is available as `window.scene` for console inspection.
  - `index.html` and `src/style.css` make the canvas fill the viewport and add the HUD element.
  - `public/assets/.gitkeep` creates the folder for the export.
  - `README.md` documents the controls, how to swap assets, the axis mapping, and the naming convention.
- **Decisions:**
  - Use `scene.useRightHandedSystem = true` so glTF coordinates load 1:1 (the loader's `__root__` has an identity transform). As a result, Blender `(x, y, z)` maps to Babylon `(x, z, −y)`, and the waterline at Blender Z = 0 maps to Babylon Y = 0.
  - The walk uses a custom ray-plus-ellipsoid controller instead of `FreeCamera` gravity. Built-in camera gravity slides down slopes, uses per-frame speeds, and does not settle until the camera moves.
  - Colliders are named in Blender (`COL_`, `NOCOL_`, `water`, `SPAWN`), so Programmer A can control collision without code changes.
  - Programmer A should confirm the asset path, spawn, and approach direction. These are the agreed kickoff items, and the values in `config.ts` are proposals.
- **Verification:**
  - `npm run build` (typecheck and Vite build) passed. `npm audit` reported 0 vulnerabilities. Vite still shows the existing warning that the bundle is larger than 500 kB.
  - The walk-through was tested in the Claude desktop browser pane against the Vite dev server, by sending key events and reading the HUD and scene state.
  - On the placeholders, walking from the spawn down the slope, across the cargo area, and down the ramp followed the ground at 5 m/s. The player stopped at the wading limit (ground Y = −0.50). Strafing into the dye stall stopped at x = −5.20, which is the box edge plus the 0.3 m radius.
  - Dragging the mouse turned the camera in the expected direction.
  - A generated test `.glb` (ground at Y = 2, a `COL_wall` box, a `water_plane`, and a `SPAWN` node at (0, 2, −10)) loaded with an identity `__root__`. The spawn landed exactly at (0, 2, −10). The invisible wall blocked the player at z = −0.55, and the water did not collide.
  - P and L swapped landings without leaving stale meshes. A missing export fell back to the placeholders with a status message.
  - The test `.glb` was deleted and is not part of this commit.
  - Gaps: tested on Windows 11 with local Node.js 22.19 instead of the pinned Node 24 or Docker, because Docker is not installed on this machine. Pointer lock is blocked inside the embedded browser pane, so click-to-lock still needs a manual check in Chrome. A real Blender export has not been tested yet.
- **Technical skills needed to continue this work:**
  - TypeScript (strict mode, ES modules, classes, async/await) and the Vite dev server and `public/` asset serving.
  - Babylon.js 9: `Scene`, `Engine`, `UniversalCamera` input management, `AbstractMesh.moveWithCollisions` and ellipsoid colliders, `Scene.pickWithRay` with predicates, `AssetContainer` and `LoadAssetContainerAsync`, dynamic loader registration (`@babylonjs/loaders/dynamic`), `StandardMaterial`, and vertex data and colors.
  - 3D math: vectors, handedness (left-handed vs. right-handed), the axis conversion from Blender Z-up to glTF Y-up, surface normals and slope angles, and frame-rate-independent movement using delta time.
  - The glTF 2.0 / `.glb` format: the binary header, node and mesh naming, and how the Blender glTF exporter converts axes and units.
  - Browser APIs: Pointer Lock, keyboard events (`KeyboardEvent.code`), drag-and-drop `File` handling, `fetch` cache control, and `ResizeObserver`.
  - Blender collaboration: metric scale, empties for markers, and naming collider meshes for export.
  - Git, the handoff workflow, and Docker Compose for the shared environment.
- **Follow-up:**
  - Confirm the asset path, spawn, and approach direction with Programmer A, and ask them to add a `SPAWN` empty and any `COL_` barriers.
  - Swap in the first real export and run the midpoint walk-through. Adjust `walkSpeed`, `stepHeight`, and `maxWalkableSlopeDegrees` after that walk.
  - Check click-to-lock mouse look in desktop Chrome. Touch controls for the presentation device are not built yet.

### Plan parallel work for the harbor landing blockout

- **Status:** Ready for this commit
- **Recorded at:** 2026-11-11T11:11:32+01:00
- **Work by:** Codex
- **Requested or approved by:** Project user requested the two-programmer Sprint 1 plan, handoff update, commit, and push.
- **Git author:** anthonymerhy
- **Git committer:** anthonymerhy
- **Git author date:** 2026-11-11T11:11:32+01:00
- **Purpose:** Let both programmers start the harbor landing blockout in the same half-day.
- **Changes:** `SPRINT_1.md` defines parallel Blender and Babylon.js work, a shared scale and asset handoff, and browser acceptance checks. This commit contains planning documentation.
- **Decisions:** Use one short section of shore as the first integration target. The browser track starts with primitives while the Blender track prepares the first export. Both tracks meet at a midpoint walk-through so slope and spacing can be adjusted early.
- **Verification:** Reviewed the plan against the approved Blender-to-Babylon.js handoff and the landing blockout scope. Checked the staged diff for scope and whitespace. The browser checks are Sprint 1 deliverables.
- **Follow-up:** Assign the two tracks and agree on the asset path, spawn position, and approach direction at kickoff. Extend the bay after the landing passes the joint browser check.

### Set up the Babylon.js Docker environment

- **Status:** Ready for this commit
- **Recorded at:** 2026-11-11T10:55:12+01:00
- **Work by:** Codex
- **Requested or approved by:** Project user requested Docker and explicitly approved both the development and presentation containers.
- **Git author:** anthonymerhy
- **Git committer:** anthonymerhy
- **Git author date:** 2026-11-11T10:58:47+01:00
- **Purpose:** Give both programmers a reproducible environment for the two-half-day browser prototype and a way to verify the compiled presentation build.
- **Changes:** `package.json`, `package-lock.json`, `tsconfig.json`, `index.html`, and `src/` define a TypeScript and Vite starter that renders a placeholder box with Babylon.js. `.nvmrc` and the Docker build use Node.js 24.22.2. `Dockerfile` installs locked dependencies with `npm ci`, runs Vite for development, and serves the compiled output in a separate unprivileged Nginx image. `compose.yaml` exposes development on localhost port 5173 and presentation on localhost port 8080. Compose Watch syncs edits and rebuilds on package file changes. `.dockerignore` excludes Git data, local dependencies, Blender source and backups, and local environment files. `README.md` and `TECHNICAL_DECISIONS.md` document both run modes.
- **Decisions:** Keep the two modes in one Dockerfile with separate targets. Keep development dependencies in the build and development stages and copy only the static Vite output into the presentation stage. Pin npm package versions and preserve the lockfile so both programmers install the same dependencies.
- **Verification:** `npm run build` and the Docker build passed. `npm audit` reported zero known dependency vulnerabilities. Chrome rendered the placeholder box from the compiled build. Both containers served the project on their localhost ports, and a temporary source edit reached the development server through Compose Watch. Verified on the local Apple Silicon Mac. Before committing, reran the build, checked the Compose configuration, and verified both HTTP endpoints. Vite reports a bundle size warning, and the build succeeds.
- **Follow-up:** The harbor import, gameplay, and minigames are still to be built. The second programmer still needs to run the setup on their machine after it is available on GitHub.

### Document the pre-commit handoff workflow

- **Status:** Ready for this commit
- **Recorded at:** 2026-11-11T10:55:12+01:00
- **Work by:** Codex
- **Requested by:** Project user, to make handoffs readable by humans and other AI assistants and mandatory before each commit.
- **Git author:** anthonymerhy
- **Git committer:** anthonymerhy
- **Git author date:** 2026-11-11T10:58:46+01:00
- **Changes:** `HANDOFF.md` records the rules, entry template, and pending project work. `AGENTS.md` directs coding assistants to the handoff before work and reinforces the existing authorization requirements.
- **Decisions:** Use one Markdown log with an entry in the same commit as the work it describes. Record the AI contributor separately from Git authorship. Use the commit subject and author timestamp to find the entry in history.
- **Verification:** Checked the rules and template for attribution, time zone, technical detail, verification results, and how to handle pending work.
- **Follow-up:** Use this workflow for the Docker environment commit and subsequent work.
