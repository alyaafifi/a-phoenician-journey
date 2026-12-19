# ElevenLabs handoff for Programmer B and Claude Code

## Assignment

Generate and audition seven English voice clips for A Phoenician Journey. Six belong to the ending and one to the shipwright’s chisel demonstration. Use Programmer B’s ElevenLabs account with their permission. Keep the existing opening, tutorial, ambient audio, thunder and desk slam. Read AGENTS.md, HANDOFF.md and AUDIO_CUES.md in the project first. Leave unrelated work intact. No commit or push without explicit approval.

**Start from the repository root.** The companion ZIP contains this guide and tools/audio/dialogue-cues.json. Extract it outside the checkout and copy the JSON into the matching folder if missing. Compare any existing copy first. The generator tools/audio/generate-elevenlabs.mjs already exists on main. The Sprint 5 playback code may still be local to Programmer A. You can generate and deliver the clips independently. For integration tests, use a checkout containing StoryAudio.PlayDialogue, HarborStory.Ending.cs and the shipwright-demo call in CarpentryScreen.Joints.cs. Coordinate with Programmer A if those are missing. Avoid duplicating the playback implementation.

## Cast and delivery

The JSON contains each voice ID, model, delivery settings, target directory and exact script. It requests eleven_multilingual_v2, 24 kHz mono PCM wrapped in WAV and 0.85 peak normalization. Alice, Brian, Chris and Callum use the existing project voice IDs. Charlie is the proposed new student voice. Confirm the account can use these voices and listen for a believable student. If a voice is unavailable, ask before changing the cast or using paid alternatives.

| Cue filename | Scene | Voice and direction | Exact line |
|---|---|---|---|
| homebound.wav | 63 | Brian, quiet narration | On the way home to Byblos… |
| storm-warning.wav | 64 | Chris, urgent over thunder | Hold on! |
| teacher-wake.wav | 69 | Alice, amused and alert | Good morning, sailor. Enjoy your trip? |
| teacher-question.wav | 70 | Alice, testing the student | Perhaps you can tell us where the purple cloth went. |
| student-answer.wav | 71 | Charlie, surprised but confident | Kition, on Cyprus. And the cedar went to Egypt. |
| teacher-reply.wav | 72 | Alice, impressed | Exactly. |
| shipwright-demo.wav | Carpentry step 6 | Callum, patient instruction | Take a little wood at a time. You can always cut deeper. |

Do not speak speaker names. Listen especially to Byblos and Kition. The teacher should sound like the opening teacher with more energy. Frames 65–68 and 73–75 have no spoken lines.

## Generate

Generation uses credits. Have the key owner enter a valid key into a private terminal prompt. Never paste it into chat, source files, the cue sheet, a command line or Git. Do not print the environment or share raw API errors. If the key is already injected as ELEVENLABS_API_KEY, run only the Node commands. Node 18+ is required. Confirm the JSON requests only these seven lines.

**Windows PowerShell** — run in the project folder. First listen to the new student voice, then approve the remaining generation at the prompt.

```powershell
$secret = Read-Host "ElevenLabs API key" -AsSecureString
try {
    $env:ELEVENLABS_API_KEY = [System.Net.NetworkCredential]::new("", $secret).Password
    node tools/audio/generate-elevenlabs.mjs tools/audio/dialogue-cues.json --only student-answer
    if ($LASTEXITCODE -ne 0) { throw "Student generation failed" }
    Invoke-Item unity/Assets/Resources/Audio/Dialogue/student-answer.wav
    if ((Read-Host "Generate the remaining lines? Type yes") -eq "yes") {
        node tools/audio/generate-elevenlabs.mjs tools/audio/dialogue-cues.json
        if ($LASTEXITCODE -ne 0) { throw "Check which clips remain" }
    }
} finally {
    Remove-Item Env:ELEVENLABS_API_KEY -ErrorAction SilentlyContinue
    $secret.Dispose()
}
```

**macOS zsh** — paste this whole block, then enter the key when prompted.

```zsh
(
  read -rs 'ELEVENLABS_API_KEY?ElevenLabs API key: ' || exit 1
  printf '\n'
  export ELEVENLABS_API_KEY
  node tools/audio/generate-elevenlabs.mjs tools/audio/dialogue-cues.json --only student-answer || exit 1
  afplay unity/Assets/Resources/Audio/Dialogue/student-answer.wav
  read -r 'answer?Generate the remaining lines? Type yes: '
  if [[ "$answer" = yes ]]; then
    node tools/audio/generate-elevenlabs.mjs tools/audio/dialogue-cues.json
  fi
)
```

Existing files are skipped. On interruption rerun the generator with the same sheet. If an individual take genuinely needs replacing, get approval for the extra credit use and use e.g. `--only teacher-wake --force` with the same command and temporary environment. Avoid a blanket force. For 401 check the credential locally. For a billing or voice restriction, stop and report the blocked cue. Do not upgrade the account. Check plan terms and attribution before release.

## Import and verify

1. Check for exactly seven nonempty WAVs under unity/Assets/Resources/Audio/Dialogue/. Listen to each. In Unity 6000.6.8f1 open unity/ and allow import. Keep the folder and clip .meta files. Leave the two effects in Audio/Ending untouched. The audio is bundled locally and needs no API key at runtime.
2. Open Assets/Scenes/Harbor2D.unity. In carpentry, reach Watch the shipwright. The four frames advance automatically every 1.2 seconds or longer if the clip needs more time. Exit mid-demo to verify speech stops. Check no double playback on retry.
3. After five deliveries select Head home. Skip the map animation if desired. Let the storm and classroom sequence play. Each voiced frame holds for at least the clip length plus 0.15 seconds. Check the warning is audible over the storm, the desk lands at the right moment and the classroom clock returns. If timing drifts, report the actual clip lengths and affected frames. Skip ending must stop speech immediately. Replay must restart cleanly.
4. Run the EndingTests, CarpentryTests, LetterHighlightTests and StoryAudioTests in Play Mode. Check Skip translation shows all eight English lines, then Enter harbor. Build again after importing WAVs. Previously built apps cannot pick them up automatically.
5. Deliver the Dialogue folder, its sibling Dialogue.meta, all clip .meta files and any approved cue changes. Verify git lfs status for the WAVs. Record the cast, actual test results and any pronunciation or credit issues in the handoff. If the game code has not arrived yet, mark playback unverified and send the clips back through the team’s agreed channel after authorization.
