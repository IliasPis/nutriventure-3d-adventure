using System;
using System.Collections.Generic;
using System.Linq;

namespace AdventureCore.Supplies
{
    /// <summary>
    /// What the player packs for a journey, compared with a goal. Every change is announced once, with the total
    /// before and after it, so an indicator can move smoothly from one value to the other.
    /// </summary>
    public sealed class Pack
    {
        private readonly List<(string Name, Supply Supply)> _items = new List<(string, Supply)>();
        private readonly Supply _goal;
        private readonly int _tolerance;

        /// <param name="goal">The best amounts for the journey.</param>
        /// <param name="tolerance">A difference of this size still counts as right.</param>
        public Pack(Supply goal, int tolerance)
        {
            _goal = goal;
            _tolerance = tolerance;
        }

        public event Action<Supply, Supply>? Changed;

        public Supply Total => _items.Aggregate(default(Supply), (sum, item) => sum + item.Supply);

        public bool IsReady => Water == Level.Right && Food == Level.Right && Fuel == Level.Right;

        public Level Water => Compare(Total.Water, _goal.Water);

        public Level Food => Compare(Total.Food, _goal.Food);

        public Level Fuel => Compare(Total.Fuel, _goal.Fuel);

        public void Add(string name, Supply supply)
        {
            Change(() => _items.Add((name, supply)));
        }

        /// <returns>False when the pack does not contain such an item.</returns>
        public bool Remove(string name)
        {
            int index = _items.FindIndex(item => item.Name == name);

            if (index < 0)
            {
                return false;
            }

            Change(() => _items.RemoveAt(index));
            return true;
        }

        private void Change(Action change)
        {
            Supply before = Total;
            change();
            Supply after = Total;

            if (after != before)
            {
                Changed?.Invoke(before, after);
            }
        }

        private Level Compare(int amount, int goal)
        {
            if (Math.Abs(amount - goal) <= _tolerance)
            {
                return Level.Right;
            }

            return amount < goal ? Level.TooLittle : Level.TooMuch;
        }
    }
}
