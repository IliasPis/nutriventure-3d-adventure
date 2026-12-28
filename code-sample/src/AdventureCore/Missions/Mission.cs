using System;
using System.Collections.Generic;

namespace AdventureCore.Missions
{
    /// <summary>A task with a number of steps, which may need other missions to be completed first.</summary>
    public sealed class Mission
    {
        public Mission(string id, int steps, params string[] requires)
        {
            Id = id;
            Steps = steps > 0 ? steps : throw new ArgumentOutOfRangeException(nameof(steps));
            Requires = requires;
        }

        public string Id { get; }

        public int Steps { get; }

        public IReadOnlyList<string> Requires { get; }
    }
}
