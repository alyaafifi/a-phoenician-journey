using System.Collections;
using NUnit.Framework;
using PhoenicianJourney.Audio;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace PhoenicianJourney.Tests
{
    /// <summary>The classroom audio starts, plays the teacher, and fades to silence when the student falls asleep.</summary>
    public sealed class StoryAudioTests
    {
        private GameObject host;
        private StoryAudio storyAudio;

        [SetUp]
        public void CreateAudio()
        {
            host = new GameObject("StoryAudio test", typeof(AudioListener));
            storyAudio = host.AddComponent<StoryAudio>();
        }

        [TearDown]
        public void DestroyAudio() => Object.Destroy(host);

        [UnityTest]
        public IEnumerator ClassroomPlaysThenFadesToSilence()
        {
            storyAudio.StartClassroomAmbience();
            storyAudio.PlayTeacher("teacher-1");
            yield return null;
            Assert.That(storyAudio.AmbiencePlaying, Is.True, "clock and traffic should loop in the classroom");
            Assert.That(storyAudio.CurrentVoice, Is.EqualTo("teacher-1"));

            storyAudio.PlayTeacher("teacher-2");
            Assert.That(storyAudio.CurrentVoice, Is.EqualTo("teacher-2"), "a new line replaces the previous one");

            storyAudio.FallAsleep(0.3f);
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.That(storyAudio.AmbiencePlaying, Is.False, "the room should be silent after falling asleep");
            Assert.That(storyAudio.CurrentVoice, Is.Null);
        }

        [UnityTest]
        public IEnumerator StopAllSilencesEverything()
        {
            storyAudio.StartClassroomAmbience();
            storyAudio.PlayTeacher("teacher-1");
            yield return null;
            storyAudio.StopAll();
            Assert.That(storyAudio.AmbiencePlaying, Is.False);
            Assert.That(storyAudio.CurrentVoice, Is.Null);
        }

        [Test]
        public void EveryCarpentryLineAndActionSoundLoads()
        {
            foreach (var cue in new[] { "carpentry-call", "carpentry-greeting", "carpentry-measure", "carpentry-select", "carpentry-saw", "carpentry-ready", "carpentry-marking", "carpentry-marked", "carpentry-lift", "carpentry-insert", "carpentry-carve", "carpentry-fit", "carpentry-drill", "carpentry-peg", "carpentry-hammer", "carpentry-praise", "carpentry-complete" })
                Assert.That(storyAudio.PlayDialogue(cue), Is.GreaterThan(0f), cue);
            foreach (var cue in new[] { "cord-pull", "saw-stroke", "awl-scratch", "tenon-knock", "chisel-strike", "plank-fit", "plank-gap", "peg-insert", "mallet-peg", "cargo-thud", "cargo-knock", "rope-tie", "coins", "sail-waves", "harbor-bell" })
            {
                storyAudio.PlayEffect(cue);
                Assert.That(storyAudio.LastEffect, Is.EqualTo(cue), "missing effect " + cue);
            }
        }
        [UnityTest]
        public IEnumerator TheDyerSpeaksAndTheBathSoundsFollowTheCloak()
        {
            var dye = new UI.DyeScreen(new VisualElement(), storyAudio);
            dye.Open(_ => { });
            yield return null;
            Assert.That(storyAudio.CurrentVoice, Is.EqualTo("dye-intro"));
            dye.Advance();
            Assert.That(storyAudio.CurrentVoice, Is.EqualTo("dye-ready"));
            dye.BeginDip();
            yield return null;
            Assert.That(storyAudio.LastEffect, Is.EqualTo("dye-dip"));
            Assert.That(storyAudio.EffectLoop, Is.EqualTo("dye-soak"), "the bath sloshes while the cloak is under");
            dye.LiftCloak();
            Assert.That(storyAudio.EffectLoop, Is.Null);
            Assert.That(storyAudio.LastEffect, Is.EqualTo("dye-lift"));
            Assert.That(storyAudio.CurrentVoice, Is.EqualTo("dye-too-soon"));
            dye.Advance();
            Assert.That(storyAudio.CurrentVoice, Is.EqualTo("dye-too-soon"), "a retry does not repeat the instructions");
            foreach (var cue in new[] { "dye-perfect", "dye-light", "dye-dark", "dye-too-long" })
                Assert.That(storyAudio.PlayDialogue(cue), Is.GreaterThan(0f), cue);
            storyAudio.PlayEffect("cloth-rustle");
            Assert.That(storyAudio.LastEffect, Is.EqualTo("cloth-rustle"));
        }
        [Test]
        public void TwoOrThreeStarsSparkleAndCheer()
        {
            VisualElement Row(int earned)
            {
                var row = new VisualElement();
                for (int i = 0; i < 3; i++)
                {
                    var star = new VisualElement();
                    star.EnableInClassList("is-earned", i < earned);
                    row.Add(star);
                }
                return row;
            }

            int Sparkles(VisualElement row) => row.Query(className: UI.StarCelebration.SparkleClass).ToList().Count;

            var one = Row(1);
            UI.StarCelebration.Play(one, 1, storyAudio);
            Assert.That(Sparkles(one), Is.Zero, "one star stays quiet");
            Assert.That(storyAudio.LastEffect, Is.Null);

            var two = Row(2);
            UI.StarCelebration.Play(two, 2, storyAudio);
            Assert.That(storyAudio.LastEffect, Is.EqualTo("stars-good"));
            var three = Row(3);
            UI.StarCelebration.Play(three, 3, storyAudio);
            Assert.That(storyAudio.LastEffect, Is.EqualTo("stars-great"));
            Assert.That(Sparkles(three), Is.GreaterThan(Sparkles(two)).And.GreaterThan(0), "three stars sparkle more");
        }
    }
}
