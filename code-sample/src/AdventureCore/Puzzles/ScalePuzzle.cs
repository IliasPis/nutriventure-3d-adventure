using System;
using System.Collections.Generic;
using System.Linq;

namespace AdventureCore.Puzzles
{
    /// <summary>
    /// A puzzle with weights: some of them together have to be exactly as heavy as the goal. A designer can check here
    /// that a puzzle has a solution, and how many, before a player looks for one that does not exist.
    /// </summary>
    public sealed class ScalePuzzle
    {
        private readonly int[] _weights;
        private readonly int _goal;

        public ScalePuzzle(int goal, params int[] weights)
        {
            if (goal < 1 || weights.Any(weight => weight < 1))
            {
                throw new ArgumentException("The goal and all the weights have to be positive.");
            }

            _goal = goal;
            _weights = weights;
        }

        /// <summary>
        /// Counts the solutions without trying every combination. Forty weights have a trillion combinations, but the
        /// table only needs one row for each weight and one column for each sum up to the goal.
        /// </summary>
        public long CountSolutions()
        {
            long[] ways = new long[_goal + 1];
            ways[0] = 1;

            foreach (int weight in _weights)
            {
                // From the largest sum down, so no weight is used twice.
                for (int sum = _goal; sum >= weight; sum--)
                {
                    ways[sum] = checked(ways[sum] + ways[sum - weight]);
                }
            }

            return ways[_goal];
        }

        /// <summary>Finds one solution, for example as a hint. It is empty when there is none.</summary>
        public IReadOnlyList<int> FindSolution()
        {
            // The number of the weight with which a sum was reached for the first time.
            int?[] reachedWith = new int?[_goal + 1];

            for (int number = 0; number < _weights.Length; number++)
            {
                for (int sum = _goal; sum >= _weights[number]; sum--)
                {
                    int rest = sum - _weights[number];

                    if (reachedWith[sum] is null && (rest == 0 || reachedWith[rest] is not null))
                    {
                        reachedWith[sum] = number;
                    }
                }
            }

            var solution = new List<int>();

            for (int sum = _goal; sum > 0 && reachedWith[sum] is int number; sum -= _weights[number])
            {
                solution.Add(_weights[number]);
            }

            return solution;
        }
    }
}
