# Audio cues

The game plays local audio files. The shared classroom and harbor ambience clips were generated ahead of time with [ElevenLabs](https://elevenlabs.io) and are tracked with Git LFS. Prompts and settings are in the cue files under `tools/audio/`.

## Classroom (Harbor2D story)

The teacher drones on in a flat, slow voice while a wall clock ticks and traffic passes faintly outside. When the student's eyes close, he yawns and the room muffles and fades to silence before the blackout.

| Cue | Type | Plays | Content |
| --- | --- | --- | --- |
| `clock` | Effect, looping | From the "History class" card until the student falls asleep | Old analog wall clock ticking, one tick per second |
| `traffic` | Effect, looping | Same as `clock`, quieter | Faint distant traffic through a closed window |
| `teacher-1` | Speech | Teacher card 1 | "Now, back to Byblos. They shipped cedar, traded cloth, and sailed as far as Cyprus. We'll get to Cyprus in a minute. First, the timber..." |
| `teacher-2` | Speech | Teacher card 2 | "So where were we? Right. Once the timber reached the harbor, someone still had to load the ship. Now, if you look at the diagram..." |
| `yawn` | Effect | "Your eyes close" | One long sleepy yawn from a teenage boy |

- **Teacher voice:** a middle-aged woman with a flat, tired delivery. The stability is high (0.95), the style is 0 and the speed is 0.85, so she sounds monotone and slow. The voice ID is in `tools/audio/classroom-cues.json`.
- **Mix (in `StoryAudio.cs`):** teacher 1.0, yawn 0.9, clock 0.35, traffic 0.2. The loops start at a random point. The fade to silence takes 2.9 s, with a low-pass filter sweeping down to 400 Hz so the room sounds muffled.
- **Files:** `unity/Assets/Resources/Audio/Classroom/<cue>.wav` (24 kHz mono). A missing file is skipped, so the story still runs silently.
- **Script text:** the spoken lines must match the dialogue in `HarborStory.cs`. If the text changes, update the cue file and regenerate that line.

## Harbor and letter tutorial (Harbor2D story)

Waves and birds start at the first opening-eye frame and continue through the
letter puzzle and harbor. **Skip to harbor** starts the same ambience.

| Cues | Playback |
| --- | --- |
| `waves`, `birds` | Separate looping tracks. Gentle wash against stone, with intermittent distant bird calls. |
| `young-worker`, `dockworker` | Liam (young worker) and Callum (dockworker) speak as the workers confer. Both lines are quieter and low-pass filtered. |
| `foreman-aside`, `foreman-address`, `foreman-offer` | Chris (harbor worker) starts quietly with the others, then speaks clearly when addressing the player and handing over the bottle. |
| `guide-1` through `guide-4`, `guide-facts` | Brian, a deep and unhurried narrator, reads the guide page and alphabet facts when they open. Navigating stops the old clip. |

The exact scripts, voice IDs, and effect prompts are in
[`tools/audio/harbor-cues.json`](tools/audio/harbor-cues.json).
Harbor files go in `unity/Assets/Resources/Audio/Harbor/`. The runtime loads
local files and lets the player proceed with subtitles if a clip is missing.
All five voices are ElevenLabs **premade** voices, which the free API plan can
use. The first cast (Kaelen, Wyatt, Sawyer and a library Callum) came from the
Voice Library, which the free plan rejects with `HTTP 402 paid_plan_required`.
All ten harbor speech clips are generated and shared in the repository.

ElevenLabs sound effects return **stereo** PCM. The generator writes a stereo WAV
header when the returned size matches two channels. The classroom effects were
first saved with a mono header; they are now 24 kHz stereo, which fixes the
traffic loop playing as hiss.

## Ending and shipwright dialogue (Harbor2D story)

Seven lines from [`tools/audio/dialogue-cues.json`](tools/audio/dialogue-cues.json),
generated on 19 December 2026 by Programmer B (alyaafifi) with
`eleven_multilingual_v2` at 24 kHz mono, peaks normalized to 0.85. Files are in
`unity/Assets/Resources/Audio/Dialogue/`.

| Cue | Plays | Voice | Length |
| --- | --- | --- | --- |
| `homebound` | Ending frame 63 | Brian (narrator) | 2.1 s |
| `storm-warning` | Ending frame 64, over the storm | Chris (harbor worker) | 0.7 s |
| `teacher-wake` | Ending frame 69 | Alice (teacher) | 2.3 s |
| `teacher-question` | Ending frame 70 | Alice | 3.3 s |
| `student-answer` | Ending frame 71 | Will (student) | 3.3 s |
| `teacher-reply` | Ending frame 72 | Alice | 0.9 s |
| `shipwright-demo` | Carpentry step 6, Watch the shipwright | Callum (dockworker) | 4.0 s |

The proposed student voice, Charlie, sounded too old in the test take, so the
user chose Will, a younger premade voice. Liam is already the young harbor
worker. All seven voices are premade.

## Loading and voyage (Harbor2D story)

Twelve lines from [`tools/audio/voyage-cues.json`](tools/audio/voyage-cues.json),
generated on 19 December 2026 on Programmer B's free plan, same format, also in
`Audio/Dialogue/`. `VoyageScreen` plays each foreman line once when its step
opens. Redrawing a step stays quiet, sailing cuts the line, and closing the
screen stops speech. A merchant speaks when the player opens their card on the
map. The on-screen text stays, so a missing clip only loses the voice.

| Cue | Plays | Voice | Length |
| --- | --- | --- | --- |
| `voyage-briefing-1` | Loading briefing frame 1 | Chris | 2.7 s |
| `voyage-briefing-2` | Loading briefing frame 2 | Chris | 3.6 s |
| `voyage-briefing-3` | Loading briefing frame 3 | Chris | 3.8 s |
| `voyage-load` | Loading starts, after the briefing | Chris | 4.3 s |
| `voyage-tie` | Tie-down starts | Chris | 3.8 s |
| `voyage-match` | Map opens for matching | Chris | 3.7 s |
| `voyage-route` | Route planning starts | Chris | 4.5 s |
| `voyage-route-ready` | Fifth stop chosen | Chris | 2.1 s |
| `voyage-results` | Results | Chris | 2.3 s |
| `voyage-head-home` | Head home | Chris | 1.1 s |
| `merchant-kition` | Kition merchant card | Matilda | 2.7 s |
| `merchant-egypt` | Egypt merchant card | George | 2.6 s |
| `merchant-carthage` | Carthage merchant card | Roger | 4.0 s |
| `merchant-caere` | Caere merchant card | Sarah | 4.1 s |
| `merchant-gadir` | Gadir merchant card | Lily | 4.1 s |

The merchants' lines match their requests in `VoyageOrder.cs`. If a request
changes, update the cue sheet and regenerate that line with `--only <id> --force`.

## Carpentry voice and action sounds (Harbor2D story)

`tools/audio/carpentry-cues.json` voices the shipwright (Callum, the same voice
and settings as `shipwright-demo`) into `Resources/Audio/Dialogue`. `CarpentryScreen`
plays each step's line once per visit when the step opens. The chisel
demonstration keeps its own timed line, and returning to a step after a failed
fit stays quiet.

| Cue | Step | Length |
|---|---|---|
| `carpentry-call` | Shipwright calls you over | 3.3 s |
| `carpentry-greeting` | Asks you to measure | 7.1 s |
| `carpentry-measure` | 1 Measure the hull | 2.6 s |
| `carpentry-select` | 2 Choose sound cedar | 4.2 s |
| `carpentry-saw` | 3 Saw the plank | 3.5 s |
| `carpentry-ready` | Two clean cuts | 6.2 s |
| `carpentry-marking` | 4 Transfer the marks | 2.9 s |
| `carpentry-marked` | Marks line up | 5.3 s |
| `carpentry-lift` | Mortises and tenons explained | 6.6 s |
| `carpentry-insert` | 5 Seat the tenons | 3.3 s |
| `carpentry-carve` | 6 Carve the mortises | 3.7 s |
| `carpentry-fit` | 6 Test the fit | 3.3 s |
| `carpentry-drill` | 7 Drill the joints | 4.2 s |
| `carpentry-peg` | 8 Seat the pegs | 2.0 s |
| `carpentry-hammer` | 8 Lock the joints | 2.4 s |
| `carpentry-praise` | Shipwright inspects the seam | 5.9 s |
| `carpentry-complete` | Result | 2.7 s |

`tools/audio/effects-cues.json` makes short action sounds into
`Resources/Audio/Effects`. `StoryAudio.PlayEffect` plays them as one-shots on the
effects channel, so they overlap like real strokes and never cut the voice.

| Cue | Plays when | Length |
|---|---|---|
| `cord-pull` | The measuring cord reaches the far mark | 1.0 s |
| `saw-stroke` | Each saw stroke | 0.8 s |
| `awl-scratch` | Each mark scratched | 1.4 s |
| `tenon-knock` | Each tenon seated | 0.8 s |
| `chisel-strike` | Each Widen or Deepen strike, and the demo's first blow | 0.8 s |
| `plank-fit` / `plank-gap` | Test fit succeeds / shows a gap | 1.0 s |
| `peg-insert` | Each peg pushed in | 0.6 s |
| `mallet-peg` | Each peg driven flush | 0.6 s |
| `cargo-thud` / `cargo-knock` | Cargo stowed in the right / wrong place | 0.8 / 1.4 s |
| `rope-tie` | A load tied down | 1.2 s |
| `coins` | A cargo matched to a merchant | 0.8 s |
| `sail-waves` | Set sail | 3.0 s |
| `harbor-bell` | The ship reaches each port | 3.0 s |

The bow drill keeps Programmer A's synthesized scrape from `CarpentryScreen.Drill.cs`.

## Purple dye stall (Harbor2D story)

`tools/audio/dye-cues.json` voices the dyer (Bill, a voice used nowhere else) into
`Resources/Audio/Dialogue`. The dyeing sounds are in `effects-cues.json`. `dye-soak`
loops on `StoryAudio`'s effect-loop channel.

| Cue | Plays when | Length |
|---|---|---|
| `dye-intro` | Stall opens | 7.5 s |
| `dye-ready` | First attempt starts (once per visit) | 10.2 s |
| `dye-perfect` | Result: three stars | 4.6 s |
| `dye-light` | Result: light purple | 5.0 s |
| `dye-dark` | Result: dark purple | 4.8 s |
| `dye-too-soon` | Result: lifted too soon | 5.3 s |
| `dye-too-long` | Result: left in too long | 4.6 s |
| `cloth-rustle` | The cloak is grabbed | 0.8 s |
| `dye-dip` | The cloak enters the bath | 1.0 s |
| `dye-soak` | Loops while the cloak is under, stops on lift or leaving | 4.0 s |
| `dye-lift` | The cloak is lifted out | 3.0 s |

## Star celebration (Harbor2D story)

When the dye, carpentry or voyage result shows two or three stars, `StarCelebration`
bursts gold sparkles around the star row, pulses the earned stars and plays a cheer
from `effects-cues.json` at 70% volume, under the result voice line.

| Cue | Plays when | Length |
|---|---|---|
| `stars-good` | Two stars | 1.6 s |
| `stars-great` | Three stars | 5.0 s |

## Generate or regenerate

1. One teammate with an ElevenLabs account creates an API key with Text to Speech, Sound Effects and Voices (read) permissions.
2. Set the key in a terminal session only. Never put it in a file in the repo, in `HANDOFF.md`, or in chat:

   ```
   $env:ELEVENLABS_API_KEY = "..."          # PowerShell
   export ELEVENLABS_API_KEY="..."          # macOS or Linux
   ```

3. List the voices and put the chosen `voiceId` in the cue file:

   ```
   node tools/audio/generate-elevenlabs.mjs --list-voices
   ```

4. Generate the clips. Existing files are skipped. Use `--only teacher-1,yawn` to pick specific cues, and `--force` to replace them:

   ```
   node tools/audio/generate-elevenlabs.mjs tools/audio/classroom-cues.json
   node tools/audio/generate-elevenlabs.mjs tools/audio/harbor-cues.json
   ```

5. Open Unity, play `Harbor2D` from the title, and listen. Adjust the mix in `StoryAudio.cs` if needed.

## License

The ElevenLabs plan that generated the clips sets the terms of use. The free plan requires attribution and limits commercial use. Record the plan here when the clips are generated, and credit ElevenLabs in the game or presentation if the plan requires it.

Harbor wave and bird effects generated with elevenlabs.io on the free plan for
the non-commercial prototype. The seven ending and shipwright lines were also
generated on Programmer B's free plan, so the credits or the presentation must
credit ElevenLabs, for example "Voices generated with ElevenLabs (elevenlabs.io)". See [ElevenLabs billing and usage terms](https://elevenlabs.io/docs/overview/administration/billing).
See [Apple’s macOS license agreements](https://www.apple.com/legal/sla/) for the
terms on system voices used in local previews.

## Homeward storm and return to class

The ten seconds at sea span pages 63–65. `Audio/Ending/squall.wav` starts on page 63. The 11.05-second mono mix includes the old squall from commit 3f62355, the harbor waves and synthesized rain. Quieter slowed thunder rolls underneath the buildup. The strongest thunder arrives near the lightning on page 65. The sound trails off over the raised book on page 66 before `desk.wav` plays on page 67. The spoken warning still starts on page 64. Skip stops the effects. `Audio/Effects/thunder-strike.wav` (5.0 s, from `effects-cues.json`) plays at full volume on page 65 on top of the mix, so the lightning strike is clearly heard. The desk slam on page 67 cuts its tail.
