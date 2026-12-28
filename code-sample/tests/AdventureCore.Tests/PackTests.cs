using System.Collections.Generic;
using AdventureCore.Supplies;
using NUnit.Framework;

namespace AdventureCore.Tests
{
    public class PackTests
    {
        private static readonly Supply Bottle = new Supply(water: 2, food: 0, fuel: 0);
        private static readonly Supply Bread = new Supply(water: 0, food: 3, fuel: 0);

        private readonly List<(Supply Before, Supply After)> _changes = new List<(Supply, Supply)>();
        private Pack _pack = null!;

        [SetUp]
        public void Open_an_empty_pack()
        {
            _changes.Clear();
            _pack = new Pack(goal: new Supply(water: 6, food: 3, fuel: 0), tolerance: 1);
            _pack.Changed += (before, after) => _changes.Add((before, after));
        }

        [Test]
        public void Supplies_are_added_and_compared_like_numbers()
        {
            Assert.That((2 * Bottle) + Bread, Is.EqualTo(new Supply(water: 4, food: 3, fuel: 0)));
            Assert.That(Bottle + Bread - Bread == Bottle, Is.True);
        }

        [Test]
        public void Every_amount_has_its_own_level()
        {
            _pack.Add("bottle", 2 * Bottle);
            _pack.Add("bread", 2 * Bread);

            Assert.That(_pack.Water, Is.EqualTo(Level.TooLittle));
            Assert.That(_pack.Food, Is.EqualTo(Level.TooMuch));
            Assert.That(_pack.Fuel, Is.EqualTo(Level.Right));
            Assert.That(_pack.IsReady, Is.False);
        }

        [TestCase(4, Level.TooLittle)]
        [TestCase(5, Level.Right)]
        [TestCase(7, Level.Right)]
        [TestCase(8, Level.TooMuch)]
        public void A_small_difference_still_counts_as_right(int water, Level level)
        {
            _pack.Add("canister", new Supply(water, food: 0, fuel: 0));

            Assert.That(_pack.Water, Is.EqualTo(level));
        }

        [Test]
        public void Every_change_is_announced_once_with_both_totals()
        {
            _pack.Add("bottle", Bottle);
            _pack.Add("bread", Bread);
            _pack.Remove("bottle");

            Assert.That(_changes, Is.EqualTo(new[]
            {
                (default(Supply), Bottle),
                (Bottle, Bottle + Bread),
                (Bottle + Bread, Bread),
            }));
        }

        [Test]
        public void Without_a_change_nothing_is_announced()
        {
            _pack.Add("map", default);

            Assert.That(_pack.Remove("compass"), Is.False);
            Assert.That(_changes, Is.Empty);
        }
    }
}
