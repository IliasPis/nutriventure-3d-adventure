using System;

namespace AdventureCore.Supplies
{
    /// <summary>
    /// An amount of water, food and fuel. As a value with its own operators it can be added and compared like a
    /// number, and two parts of the program can never change the same amount by accident.
    /// </summary>
    public readonly struct Supply : IEquatable<Supply>
    {
        public Supply(int water, int food, int fuel)
        {
            Water = water;
            Food = food;
            Fuel = fuel;
        }

        public int Water { get; }

        public int Food { get; }

        public int Fuel { get; }

        public static Supply operator +(Supply left, Supply right)
        {
            return new Supply(left.Water + right.Water, left.Food + right.Food, left.Fuel + right.Fuel);
        }

        public static Supply operator -(Supply left, Supply right)
        {
            return new Supply(left.Water - right.Water, left.Food - right.Food, left.Fuel - right.Fuel);
        }

        public static Supply operator *(int count, Supply supply)
        {
            return new Supply(count * supply.Water, count * supply.Food, count * supply.Fuel);
        }

        public static bool operator ==(Supply left, Supply right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(Supply left, Supply right)
        {
            return !left.Equals(right);
        }

        public bool Equals(Supply other)
        {
            return Water == other.Water && Food == other.Food && Fuel == other.Fuel;
        }

        public override bool Equals(object? obj)
        {
            return obj is Supply other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Water, Food, Fuel);
        }

        public override string ToString()
        {
            return $"water {Water}, food {Food}, fuel {Fuel}";
        }
    }
}
