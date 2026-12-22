using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

namespace PhoenicianJourney.UI
{
    public sealed partial class HarborStory
    {
        // Page numbers correspond to SCREENS SEQUENCE F. The lightning and book
        // landing share one beat, then the clock brings the student back to class.
        private static readonly (int Page, float Seconds, string Caption, string Cue)[] EndingFrames =
        {
            (63, 5.6f, "On the way home to Byblos…", "homebound"),
            (64, 2.9f, "Hold on!", "storm-warning"),
            (65, 1.5f, null, null),
            (66, 1.05f, null, null),
            (67, 0.55f, null, null),
            (68, 1.8f, null, null), // Hold the POW long enough to read after the quick slam.
            (69, 3.75f, "Teacher: Good morning, sailor. Enjoy your trip?", "teacher-wake"),
            (70, 4.6f, "Teacher: Perhaps you can tell us where the purple cloth went.", "teacher-question"),
            (71, 4.6f, "You: Kition, on Cyprus. And the cedar went to Egypt.", "student-answer"),
            (72, 2.4f, "Teacher: Exactly.", "teacher-reply"),
            (73, 1.8f, null, null),
            (74, 1.4f, null, null)
        };

        private void BeginEnding()
        {
            if (transition != null) return;
            storyAudio.StopAll();
            SetFrame(null);
            var skip = new Button(SkipEnding) { name = "ending-skip", text = "Skip ending" };
            skip.AddToClassList("ending-skip");
            controls.Add(skip);
            var caption = new Label { name = "ending-caption", pickingMode = PickingMode.Ignore };
            caption.AddToClassList("ending-caption");
            controls.Add(caption);
            skip.RegisterCallback<KeyDownEvent>(evt =>
            {
                if (evt.keyCode != KeyCode.Escape) return;
                evt.StopPropagation();
                SkipEnding();
            });
            skip.Focus();
            transition = StartCoroutine(PlayEnding(caption));
        }

        private IEnumerator PlayEnding(Label caption)
        {
            endingMotion = EndingMotion.Attach(controls);
            float started = Time.unscaledTime;
            foreach (var beat in EndingFrames)
            {
                frame.style.backgroundImage = Artwork("Ending/p" + beat.Page);
                caption.text = beat.Caption;
                caption.style.display = beat.Caption == null ? DisplayStyle.None : DisplayStyle.Flex;
                switch (beat.Page)
                {
                    case 63: storyAudio.PlayEndingEffect("squall"); break;
                    // A loud crack on top of the storm mix, timed to the lightning strike.
                    case 65: storyAudio.PlayEffect("thunder-strike", 1f); break;
                    case 67: storyAudio.PlayEndingEffect("desk"); break;
                    case 69: storyAudio.StartClassroomAmbience(); break;
                    case 74: storyAudio.StopAll(); break;
                }
                float spoken = beat.Cue == null ? 0f : storyAudio.PlayDialogue(beat.Cue);
                float duration = Mathf.Max(beat.Seconds, spoken + .5f);
                if (endingMotion == null)
                {
                    yield return new WaitForSecondsRealtime(duration);
                    continue;
                }
                endingMotion.SetShot(beat.Page, frame.style.backgroundImage.value.texture, duration);
                float shotStart = Time.unscaledTime;
                while (Time.unscaledTime - shotStart < duration)
                {
                    endingMotion.Render(Time.unscaledTime - shotStart, Time.unscaledTime - started);
                    yield return null;
                }
            }
            transition = null;
            ShowEndCard();
        }

        private void SkipEnding()
        {
            if (transition == null) return;
            StopCoroutine(transition);
            transition = null;
            ShowEndCard();
        }

        private void ReleaseEndingMotion()
        {
            endingMotion?.Dispose();
            endingMotion = null;
        }

        private void ShowEndCard()
        {
            storyAudio.StopAll();
            ReleaseEndingMotion();
            SetFrame("Ending/p75");
            var actions = new VisualElement { name = "ending-actions" };
            actions.AddToClassList("story-actions");
            actions.AddToClassList("ending-actions");
            actions.Add(new Button(BeginEnding) { name = "ending-replay", text = "Replay ending" });
            actions.Add(new Button(ShowHarbor) { name = "ending-harbor", text = "Revisit harbor" });
            actions.Add(new Button(StartStoryRun) { name = "ending-restart", text = "New story" });
            controls.Add(actions);
            actions.Q<Button>().Focus();
        }
    }
}
