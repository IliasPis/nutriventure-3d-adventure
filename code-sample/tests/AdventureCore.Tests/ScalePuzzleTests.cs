using System;
using System.Collections.Generic;
using System.Linq;
using AdventureCore.Puzzles;
using NUnit.Framework;

namespace AdventureCore.Tests
{
    public class ScalePuzzleTests
    {
        [Test]
        public void All_solutions_are_counted()
        {
            // 5 + 4, 5 + 3 + 1 and 4 + 3 + 2, but not 3 + 3 + 3, because there is only one weight of three.
            var puzzle = new ScalePuzzle(goal: 9, 5, 4, 3, 2, 1);

            Assert.That(puzzle.CountSolutions(), Is.EqualTo(3));
        }

        [Test]
        public void A_puzzle_without_a_solution_is_recognised()
        {
            var puzzle = new ScalePuzzle(goal: 7, 2, 4, 6);

            Assert.That(puzzle.CountSolutions(), Is.Zero);
            Assert.That(puzzle.FindSolution(), Is.Empty);
        }

        [Test]
        public void The_result_equals_that_of_trying_every_combination()
        {
            var random = new Random(5);

            for (int number = 0; number < 300; number++)
            {
                int[] weights = Enumerable.Range(0, 12).Select(_ => random.Next(1, 30)).ToArray();
                int goal = random.Next(1, 120);
                var puzzle = new ScalePuzzle(goal, weights);

                Assert.That(puzzle.CountSolutions(), Is.EqualTo(TryEverything(goal, weights)));
                AssertThatHintFits(goal, weights, puzzle.FindSolution(), exists: puzzle.CountSolutions() > 0);
            }
        }

        [Test]
        public void Forty_weights_are_no_problem()
        {
            int[] weights = Enumerable.Range(1, 40).ToArray();
            var puzzle = new ScalePuzzle(goal: 410, weights);

            Assert.That(puzzle.CountSolutions(), Is.GreaterThan(1_000_000_000));
            AssertThatHintFits(410, weights, puzzle.FindSolution(), exists: true);
        }

        [Test]
        public void A_weight_of_zero_is_refused()
        {
            Assert.That(() => new ScalePuzzle(goal: 5, 5, 0), Throws.ArgumentException);
        }

        private static void AssertThatHintFits(int goal, int[] weights, IReadOnlyList<int> hint, bool exists)
        {
            Assert.That(hint.Sum(), Is.EqualTo(exists ? goal : 0));

            var available = new List<int>(weights);
            Assert.That(hint.All(available.Remove), Is.True, "The hint uses a weight that does not exist");
        }

        private static int TryEverything(int goal, int[] weights)
        {
            return Enumerable.Range(0, 1 << weights.Length)
                .Count(selection => weights.Where((_, index) => (selection & (1 << index)) != 0).Sum() == goal);
        }
    }
}
