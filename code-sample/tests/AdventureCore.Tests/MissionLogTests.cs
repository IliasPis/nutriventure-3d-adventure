using System.Collections.Generic;
using AdventureCore.Missions;
using NUnit.Framework;

namespace AdventureCore.Tests
{
    public class MissionLogTests
    {
        private static readonly MissionMap Map = new MissionMap(
            new Mission("village", steps: 1),
            new Mission("rope", steps: 3, "village"),
            new Mission("camp", steps: 1, "village"),
            new Mission("summit", steps: 1, "rope", "camp"));

        private readonly List<string> _opened = new List<string>();
        private MissionLog _log = null!;

        [SetUp]
        public void Start_a_new_game()
        {
            _opened.Clear();
            _log = new MissionLog(Map);
            _log.Opened += mission => _opened.Add(mission.Id);
        }

        [Test]
        public void A_mission_opens_when_everything_that_it_requires_is_completed()
        {
            _log.FinishStep("village");
            Assert.That(_opened, Is.EqualTo(new[] { "rope", "camp" }));

            _log.FinishStep("camp");
            Assert.That(_log.StateOf("summit"), Is.EqualTo(MissionState.Locked));

            FinishSteps("rope", 3);
            Assert.That(_log.StateOf("summit"), Is.EqualTo(MissionState.Open));
            Assert.That(_opened, Is.EqualTo(new[] { "rope", "camp", "summit" }));
        }

        [Test]
        public void A_mission_with_several_steps_stays_open_until_the_last_one()
        {
            _log.FinishStep("village");

            FinishSteps("rope", 2);
            Assert.That(_log.StateOf("rope"), Is.EqualTo(MissionState.Open));

            _log.FinishStep("rope");
            Assert.That(_log.StateOf("rope"), Is.EqualTo(MissionState.Completed));
        }

        [Test]
        public void Locked_and_completed_missions_accept_no_steps()
        {
            Assert.That(_log.FinishStep("summit"), Is.False);
            Assert.That(_log.FinishStep("village"), Is.True);
            Assert.That(_log.FinishStep("village"), Is.False);
            Assert.That(_log.FinishedSteps("village"), Is.EqualTo(1));
        }

        [Test]
        public void A_saved_game_continues_where_it_stopped()
        {
            _log.FinishStep("village");
            FinishSteps("rope", 2);

            MissionLog restored = MissionLog.Restore(Map, _log.Save());

            Assert.That(restored.StateOf("camp"), Is.EqualTo(MissionState.Open));
            Assert.That(restored.FinishedSteps("rope"), Is.EqualTo(2));
        }

        [Test]
        public void A_game_that_was_saved_by_an_older_version_still_works()
        {
            var saved = new Dictionary<string, int> { ["village"] = 1, ["rope"] = 5, ["removed"] = 1 };

            MissionLog restored = MissionLog.Restore(Map, saved);

            Assert.That(restored.StateOf("rope"), Is.EqualTo(MissionState.Completed));
            Assert.That(restored.Save().Keys, Is.EquivalentTo(new[] { "village", "rope" }));
        }

        private void FinishSteps(string id, int steps)
        {
            for (int step = 0; step < steps; step++)
            {
                Assert.That(_log.FinishStep(id), Is.True);
            }
        }
    }
}
