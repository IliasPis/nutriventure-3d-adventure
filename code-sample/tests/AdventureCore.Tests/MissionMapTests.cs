using System;
using System.Linq;
using AdventureCore.Missions;
using NUnit.Framework;

namespace AdventureCore.Tests
{
    public class MissionMapTests
    {
        [Test]
        public void Every_mission_comes_after_the_ones_that_it_requires()
        {
            var map = new MissionMap(
                new Mission("summit", 1, "camp", "rope"),
                new Mission("rope", 1, "village"),
                new Mission("camp", 1, "village"),
                new Mission("village", 1));

            Assert.That(map.Order.Select(mission => mission.Id), Is.EqualTo(new[] { "village", "camp", "rope", "summit" }));
        }

        [Test]
        public void Missions_that_wait_for_each_other_are_refused_and_named()
        {
            ArgumentException? error = Assert.Throws<ArgumentException>(Create(
                new Mission("harbour", 1, "key"),
                new Mission("key", 1, "tower"),
                new Mission("tower", 1, "bridge"),
                new Mission("bridge", 1, "key")));

            Assert.That(error!.Message, Does.EndWith("key > tower > bridge > key"));
        }

        [Test]
        public void An_unknown_requirement_is_refused_and_named()
        {
            ArgumentException? error = Assert.Throws<ArgumentException>(Create(new Mission("harbour", 1, "boat")));

            Assert.That(error!.Message, Is.EqualTo("harbour requires the unknown mission boat."));
        }

        private static Action Create(params Mission[] missions)
        {
            return () => _ = new MissionMap(missions);
        }
    }
}
